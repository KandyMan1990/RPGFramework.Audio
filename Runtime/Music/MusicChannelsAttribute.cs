using System;
using System.Diagnostics;

namespace RPGFramework.Audio.Music
{
    /// <summary>
    /// Marks the <c>AudioMixerGroup[]</c> field on a game's asset holding the groups it passes to
    /// <see cref="IMusicPlayer.SetStemMixerGroups" />, so a player build can check the two widest songs fit them together,
    /// as a crossfade sounds two at once.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    [Conditional("UNITY_EDITOR")]
    public sealed class MusicChannelsAttribute : Attribute
    {
    }
}
