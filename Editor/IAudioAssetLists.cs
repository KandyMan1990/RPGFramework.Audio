using UnityEngine;

namespace RPGFramework.Audio.Editor
{
    /// <summary>
    /// The songs and sounds a music or SFX asset provider lists, for another package's tooling that shows them beside the
    /// rest of a game's data: the bundles a bundled provider reads them from. Each member takes a
    /// <see cref="Music.MusicAssetProvider" /> or a <see cref="Sfx.SfxAssetProvider" />.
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
        /// Builds a bundle for each asset the provider lists, for the editor's active platform, and removes those of
        /// assets it no longer lists.
        /// </summary>
        void BuildBundles(ScriptableObject provider);
    }
}
