using System;
using System.Collections.Generic;
using System.Reflection;
using RPGFramework.Audio.Music;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEngine;

namespace RPGFramework.Audio.Editor
{
    /// <summary>
    /// Refuses a player build whose two widest songs do not fit the music channels together, read from each asset holding
    /// a field marked <see cref="MusicChannelsAttribute" />. A project with songs and no marked field is warned that its
    /// channels go unchecked.
    /// </summary>
    internal sealed class MusicChannelsBuildCheck : IPreprocessBuildWithReport
    {
        int IOrderedCallback.callbackOrder => 0;

        void IPreprocessBuildWithReport.OnPreprocessBuild(BuildReport report)
        {
            SongStems[] songs = ProvidedSongs();

            if (songs.Length == 0)
            {
                return;
            }

            List<string> problems = new List<string>();
            FieldInfo[]  fields   = MusicChannelsCheck.FindReadable(MarkedFields(), problems);
            int          read     = 0;

            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                string[]  guids = AssetDatabase.FindAssets($"t:{field.DeclaringType.Name}");

                for (int j = 0; j < guids.Length; j++)
                {
                    string             path  = AssetDatabase.GUIDToAssetPath(guids[j]);
                    ScriptableObject   asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                    SerializedProperty array = asset != null && field.DeclaringType.IsInstanceOfType(asset) ? new SerializedObject(asset).FindProperty(field.Name) : null;

                    if (array == null || !array.isArray)
                    {
                        continue;
                    }

                    string shortage = MusicChannelsCheck.FindShortage(array.arraySize, $"{field.Name} on {path}", songs);

                    read++;

                    if (shortage != null)
                    {
                        problems.Add(shortage);
                    }
                }
            }

            if (problems.Count > 0)
            {
                throw new BuildFailedException($"The music channels cannot sound every song ({problems.Count}):\n  {string.Join("\n  ", problems)}");
            }

            if (read == 0)
            {
                Debug.LogWarning($"No asset holds a field marked [{nameof(MusicChannelsAttribute)}], so the build cannot check the songs fit the music channels. Mark the field holding the groups passed to SetStemMixerGroups");
            }
        }

        private static SongStems[] ProvidedSongs()
        {
            string[]        guids = AssetDatabase.FindAssets($"t:{nameof(MusicAssetProvider)}");
            List<SongStems> songs = new List<SongStems>();

            for (int i = 0; i < guids.Length; i++)
            {
                MusicAssetProvider provider = AssetDatabase.LoadAssetAtPath<MusicAssetProvider>(AssetDatabase.GUIDToAssetPath(guids[i]));
                SerializedProperty listed   = new SerializedObject(provider).FindProperty("m_MusicAssets");

                for (int j = 0; j < listed.arraySize; j++)
                {
                    MusicAsset song = listed.GetArrayElementAtIndex(j).objectReferenceValue as MusicAsset;

                    if (song != null)
                    {
                        songs.Add(new SongStems(song.name, ((IAudioAsset)song).Tracks.Count));
                    }
                }
            }

            return songs.ToArray();
        }

        // From the assemblies a player compiles, so a test's types are left out.
        private static FieldInfo[] MarkedFields()
        {
            HashSet<string>                    players    = new HashSet<string>(StringComparer.Ordinal);
            UnityEditor.Compilation.Assembly[] assemblies = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies);
            TypeCache.FieldInfoCollection      marked     = TypeCache.GetFieldsWithAttribute<MusicChannelsAttribute>();
            List<FieldInfo>                    fields     = new List<FieldInfo>(marked.Count);

            for (int i = 0; i < assemblies.Length; i++)
            {
                players.Add(assemblies[i].name);
            }

            for (int i = 0; i < marked.Count; i++)
            {
                FieldInfo field = marked[i];

                if (field.DeclaringType != null && players.Contains(field.DeclaringType.Assembly.GetName().Name))
                {
                    fields.Add(field);
                }
            }

            return fields.ToArray();
        }
    }
}
