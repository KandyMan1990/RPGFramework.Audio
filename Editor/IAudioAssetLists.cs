using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Audio.Editor
{
    /// <summary>
    /// The songs and sounds a music or SFX asset provider lists, for another package's tooling that shows them beside the
    /// rest of a game's data: the list itself, a new asset for it, a preview of one, the provider's tools, and the bundles
    /// a bundled provider reads them from. Each member taking a provider takes a <see cref="Music.MusicAssetProvider" />
    /// or a <see cref="Sfx.SfxAssetProvider" />.
    /// </summary>
    public interface IAudioAssetLists
    {
        /// <summary>
        /// Whether the project reads the provider's kind of asset from bundles: it has built them, with the provider's
        /// Build bundles. A project playing them from the provider itself has none to keep current.
        /// </summary>
        bool HasBundles(ScriptableObject provider);

        /// <summary>
        /// What stops the provider's bundles being built — a looping song or sound that cannot loop, two assets named
        /// alike; empty when nothing does.
        /// </summary>
        string[] BundleProblems(ScriptableObject provider);

        /// <summary>
        /// Whether the bundles hold every asset the provider lists, and no other. An asset edited since they were built
        /// is not seen.
        /// </summary>
        bool AreBundlesCurrent(ScriptableObject provider);

        /// <summary>
        /// Builds a bundle for each asset the provider lists, for a platform — the editor's active one, or a player
        /// build's — and removes those of assets it no longer lists. Unity builds again only the bundles whose assets
        /// changed, unless asked to rebuild them all.
        /// </summary>
        void BuildBundles(ScriptableObject provider, BuildTarget platform, bool rebuild);

        /// <summary>The provider's array of songs or sounds, a field of its serialized object.</summary>
        string ListPath(ScriptableObject provider);

        /// <summary>What a new asset in the provider's list can be, by name: a Music Asset; an SFX Asset or an SFX Collection.</summary>
        string[] AssetKinds(ScriptableObject provider);

        /// <summary>Makes an empty song or sound of a kind, not yet listed.</summary>
        /// <param name="provider">The provider it is for.</param>
        /// <param name="kind">Its place in <see cref="AssetKinds" />.</param>
        /// <param name="path">Where, from <c>Assets</c>, with <c>.asset</c>; no asset has it.</param>
        ScriptableObject CreateAsset(ScriptableObject provider, int kind, string path);

        /// <summary>
        /// Plays a song, or a sound or a collection's first, every stem heard, in the editor, stopping what this preview
        /// played before. A song plays round its loop until <see cref="Stop" />.
        /// </summary>
        void Play(ScriptableObject asset);

        /// <summary>Stops what <see cref="Play" /> started.</summary>
        void Stop();

        /// <summary>The provider's own tools, as its inspector shows them: its generators and Build bundles.</summary>
        VisualElement CreateTools(ScriptableObject provider);
    }
}
