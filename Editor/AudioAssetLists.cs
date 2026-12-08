using System;
using System.IO;
using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Audio.Editor
{
    /// <summary>The songs and sounds a music or SFX asset provider lists, and their bundles.</summary>
    public sealed class AudioAssetLists : IAudioAssetLists
    {
        private const string MUSIC_ASSETS = "m_MusicAssets";
        private const string SFX_ASSETS   = "m_SfxAssets";

        bool IAudioAssetLists.HasBundles(ScriptableObject provider)
        {
            string output = AudioBundleBuilder.Output(FolderOf(provider));

            return Directory.Exists(output);
        }

        string[] IAudioAssetLists.BundleProblems(ScriptableObject provider)
        {
            return AudioBundleBuilder.FindProblems(Listed(provider)).ToArray();
        }

        bool IAudioAssetLists.AreBundlesCurrent(ScriptableObject provider)
        {
            return AudioBundleBuilder.HoldsExactly(Listed(provider), FolderOf(provider));
        }

        void IAudioAssetLists.BuildBundles(ScriptableObject provider)
        {
            AudioBundleBuilder.Build(Listed(provider), FolderOf(provider));
        }

        private static ScriptableObject[] Listed(ScriptableObject provider)
        {
            SerializedObject serialized = new SerializedObject(provider);
            string           array      = IsMusic(provider) ? MUSIC_ASSETS : SFX_ASSETS;

            return AudioBundleBuilder.ListedAssets(serialized, array);
        }

        private static string FolderOf(ScriptableObject provider)
        {
            return IsMusic(provider) ? BundledMusicAssetProvider.FOLDER : BundledSfxAssetProvider.FOLDER;
        }

        private static bool IsMusic(ScriptableObject provider)
        {
            if (provider as MusicAssetProvider != null)
            {
                return true;
            }

            if (provider as SfxAssetProvider != null)
            {
                return false;
            }

            throw new ArgumentException($"{nameof(AudioAssetLists)} takes a {nameof(MusicAssetProvider)} or an {nameof(SfxAssetProvider)}, not [{provider}]");
        }
    }
}
