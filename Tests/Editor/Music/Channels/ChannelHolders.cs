using RPGFramework.Audio.Music;
using UnityEngine;
using UnityEngine.Audio;

namespace RPGFramework.Audio.Tests.Music.Channels
{
    internal sealed class ChannelsOnAnAsset : ScriptableObject
    {
        [MusicChannels]
        public AudioMixerGroup[] Groups;
    }

    internal sealed class ChannelsOnAComponent : MonoBehaviour
    {
        [MusicChannels]
        public AudioMixerGroup[] Groups;
    }
}
