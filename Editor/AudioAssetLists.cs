using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Audio.Editor.Preview;
using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Audio.Editor
{
    /// <summary>The songs and sounds a music or SFX asset provider lists, a new one, a preview, and their bundles.</summary>
    [NoAutoStaticsCleanup]
    public sealed class AudioAssetLists : IAudioAssetLists
    {
        private const string MUSIC_ASSET    = "Music Asset";
        private const string SFX_ASSET      = "SFX Asset";
        private const string SFX_COLLECTION = "SFX Collection";

        private static readonly string[] m_MusicKinds = { MUSIC_ASSET };
        private static readonly string[] m_SfxKinds   = { SFX_ASSET, SFX_COLLECTION };

        // One preview for every list and picker, so a second Play stops the first.
        private static AudioStemPreview m_Preview;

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

        void IAudioAssetLists.BuildBundles(ScriptableObject provider, BuildTarget platform, bool rebuild)
        {
            BuildAssetBundleOptions options = rebuild ? AudioBundleBuilder.OPTIONS | BuildAssetBundleOptions.ForceRebuildAssetBundle : AudioBundleBuilder.OPTIONS;

            AudioBundleBuilder.Build(Listed(provider), FolderOf(provider), platform, options);
        }

        string IAudioAssetLists.ListPath(ScriptableObject provider) => IsMusic(provider) ? AudioProviderTools.MUSIC_ASSETS : AudioProviderTools.SFX_ASSETS;

        string[] IAudioAssetLists.AssetKinds(ScriptableObject provider) => IsMusic(provider) ? m_MusicKinds : m_SfxKinds;

        ScriptableObject IAudioAssetLists.CreateAsset(ScriptableObject provider, int kind, string path)
        {
            ScriptableObject asset = IsMusic(provider)       ? ScriptableObject.CreateInstance<MusicAsset>()
                                     : kind == 0             ? ScriptableObject.CreateInstance<SfxAsset>()
                                                             : ScriptableObject.CreateInstance<SfxCollection>();

            AssetDatabase.CreateAsset(asset, path);

            return asset;
        }

        void IAudioAssetLists.Play(ScriptableObject asset)
        {
            IReadOnlyList<IStem> tracks;
            double               loopStart = 0.0;
            double               loopEnd   = 0.0;

            if (asset as MusicAsset != null)
            {
                IMusicAsset music = (MusicAsset)asset;

                tracks = music.Tracks;

                if (music.Loop)
                {
                    loopStart = music.LoopStartTime;
                    loopEnd   = music.LoopEndTime;
                }
            }
            else
            {
                ISfxAsset sound = FirstRecording(asset as SfxPlayable);

                if (sound == null)
                {
                    return;
                }

                tracks = sound.Tracks;

                if (sound.Loop)
                {
                    double rate = sound.SampleRate;

                    loopStart = sound.LoopStart / rate;
                    loopEnd   = sound.LoopEnd / rate;
                }
            }

            if (tracks == null || tracks.Count == 0 || !HasClips(tracks))
            {
                Debug.LogWarning($"{nameof(AudioAssetLists)}::Play [{asset.name}] has a stem with no clip, so it cannot be previewed");

                return;
            }

            bool[] active = new bool[tracks.Count];

            for (int i = 0; i < active.Length; i++)
            {
                active[i] = true;
            }

            m_Preview ??= new AudioStemPreview();
            m_Preview.Play(tracks, active, 0.0, loopStart, loopEnd);
        }

        void IAudioAssetLists.Stop() => m_Preview?.Stop();

        VisualElement IAudioAssetLists.CreateTools(ScriptableObject provider) => AudioProviderTools.Create(new SerializedObject(provider));

        private static ISfxAsset FirstRecording(SfxPlayable playable)
        {
            if (playable == null)
            {
                return null;
            }

            IReadOnlyList<ISfxAsset> recordings = playable.Recordings;

            return recordings.Count > 0 ? recordings[0] : null;
        }

        private static bool HasClips(IReadOnlyList<IStem> tracks)
        {
            for (int i = 0; i < tracks.Count; i++)
            {
                if (tracks[i].Clip == null)
                {
                    return false;
                }
            }

            return true;
        }

        private static ScriptableObject[] Listed(ScriptableObject provider)
        {
            SerializedObject serialized = new SerializedObject(provider);
            string           array      = IsMusic(provider) ? AudioProviderTools.MUSIC_ASSETS : AudioProviderTools.SFX_ASSETS;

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
