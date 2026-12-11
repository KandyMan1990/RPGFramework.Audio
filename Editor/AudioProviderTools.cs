using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Audio.Editor
{
    /// <summary>A provider's own tools, as its inspector and the Game Data window show them: its generators and Build bundles.</summary>
    internal static class AudioProviderTools
    {
        internal const string MUSIC_ASSETS = "m_MusicAssets";
        internal const string SFX_ASSETS   = "m_SfxAssets";

        internal static VisualElement Create(SerializedObject provider)
        {
            return provider.targetObject as MusicAssetProvider != null ? Music(provider) : Sounds(provider);
        }

        private static VisualElement Music(SerializedObject provider)
        {
            VisualElement tools = new VisualElement();

            tools.Add(new Button(() => new AudioAssetProviderHelper<MusicAsset>().OpenModal("Music", "Generate Music Asset Enum's", "MusicEnum.cs", MUSIC_ASSETS, provider))
            {
                text = "Generate enum for Music Asset Provider"
            });
            tools.Add(new Button(() => AudioBundleBuilder.Build(AudioBundleBuilder.ListedAssets(provider, MUSIC_ASSETS), BundledMusicAssetProvider.FOLDER, EditorUserBuildSettings.activeBuildTarget))
            {
                text    = "Build bundles",
                tooltip = $"Builds a bundle per song in StreamingAssets/{BundledMusicAssetProvider.FOLDER}, which {nameof(BundledMusicAssetProvider)} reads, for the editor's active platform"
            });

            return tools;
        }

        private static VisualElement Sounds(SerializedObject provider)
        {
            VisualElement tools = new VisualElement();

            tools.Add(new Button(() => new AudioAssetProviderHelper<SfxPlayable>().OpenModal("Sfx", "Generate Sfx Asset Enum's", "SfxEnum.cs", SFX_ASSETS, provider))
            {
                text = "Generate enum for Sfx Asset Provider"
            });
            tools.Add(new Button(() => new SfxEventGeneratorEditor().OpenModal(provider, "SfxEvents", true))
            {
                text = "Generate single class for all Sfx event data"
            });
            tools.Add(new Button(() => new SfxEventGeneratorEditor().OpenModal(provider, "IndividualSfxEvents", false))
            {
                text = "Generate class per Sfx for its Sfx event data"
            });
            tools.Add(new Button(() => AudioBundleBuilder.Build(AudioBundleBuilder.ListedAssets(provider, SFX_ASSETS), BundledSfxAssetProvider.FOLDER, EditorUserBuildSettings.activeBuildTarget))
            {
                text    = "Build bundles",
                tooltip = $"Builds a bundle per sound in StreamingAssets/{BundledSfxAssetProvider.FOLDER}, which {nameof(BundledSfxAssetProvider)} reads, for the editor's active platform"
            });

            return tools;
        }
    }
}
