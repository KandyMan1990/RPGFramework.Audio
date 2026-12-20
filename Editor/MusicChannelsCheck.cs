using System;
using System.Collections.Generic;
using System.Reflection;
using RPGFramework.Audio.Music;
using UnityEngine;
using UnityEngine.Audio;

namespace RPGFramework.Audio.Editor
{
    /// <summary>
    /// Whether the songs fit the music channels. At most two sound at once, as a crossfade first cuts a song still fading
    /// out, so the two widest must fit together; the player throws in the editor where they do not, and a player has no
    /// such check.
    /// </summary>
    internal static class MusicChannelsCheck
    {
        private const string ADVICE = "Add music channels to the mixer and to the groups passed to SetStemMixerGroups";

        /// <returns>Why <paramref name="songs" /> do not fit <paramref name="channels" />, or null where they do.</returns>
        /// <param name="channels">How many groups the field holds.</param>
        /// <param name="where">The field and the asset holding it, as the message names them.</param>
        /// <param name="songs">Every song the project's providers list.</param>
        internal static string FindShortage(int channels, string where, SongStems[] songs)
        {
            SongStems widest = null;
            SongStems second = null;

            for (int i = 0; i < songs.Length; i++)
            {
                SongStems song = songs[i];

                if (widest == null || song.Stems > widest.Stems)
                {
                    second = widest;
                    widest = song;
                }
                else if (second == null || song.Stems > second.Stems)
                {
                    second = song;
                }
            }

            if (widest == null)
            {
                return null;
            }

            if (second == null)
            {
                return widest.Stems <= channels ? null : $"[{widest.Name}] has {widest.Stems} stems and {where} has {channels} music channels. {ADVICE}";
            }

            int needed = widest.Stems + second.Stems;

            return needed <= channels ? null : $"Crossfading from [{widest.Name}] ({widest.Stems} stems) to [{second.Name}] ({second.Stems} stems) needs {needed} music channels, and {where} has {channels}. {ADVICE}";
        }

        /// <returns>
        /// Of <paramref name="fields" />, those marked <see cref="MusicChannelsAttribute" /> that can be read: an
        /// <c>AudioMixerGroup[]</c> on an asset. A line for each marked field that cannot is added to
        /// <paramref name="problems" />, as a component's would mean opening every scene.
        /// </returns>
        internal static FieldInfo[] FindReadable(FieldInfo[] fields, List<string> problems)
        {
            List<FieldInfo> readable = new List<FieldInfo>(fields.Length);

            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                Type      owner = field.DeclaringType;
                string    name  = $"{owner?.FullName}.{field.Name}";

                if (field.FieldType != typeof(AudioMixerGroup[]))
                {
                    problems.Add($"{name} is marked [{nameof(MusicChannelsAttribute)}] but is not an {nameof(AudioMixerGroup)}[]");
                }
                else if (owner == null || !typeof(ScriptableObject).IsAssignableFrom(owner))
                {
                    problems.Add($"{name} is marked [{nameof(MusicChannelsAttribute)}] but is not on an asset, so a build cannot read it. Keep the music channels on an asset, such as the global installer");
                }
                else
                {
                    readable.Add(field);
                }
            }

            return readable.ToArray();
        }
    }
}
