using NUnit.Framework;
using RPGFramework.Audio.Editor;

namespace RPGFramework.Audio.Tests.Music.Channels
{
    internal sealed class WhenOneSongOutnumbersTheChannels
    {
        private string m_Shortage;

        [SetUp]
        public void SetUp()
        {
            m_Shortage = MusicChannelsCheck.FindShortage(4, "m_MusicMixerGroups", new[] { new SongStems("Battle", 6) });
        }

        [Test]
        public void ThenTheSongAndTheCountsAreNamed()
        {
            StringAssert.Contains("[Battle] has 6 stems and m_MusicMixerGroups has 4 music channels", m_Shortage);
        }
    }
}
