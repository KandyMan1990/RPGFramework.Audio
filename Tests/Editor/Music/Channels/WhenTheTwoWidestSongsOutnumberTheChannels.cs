using NUnit.Framework;
using RPGFramework.Audio.Editor;

namespace RPGFramework.Audio.Tests.Music.Channels
{
    internal sealed class WhenTheTwoWidestSongsOutnumberTheChannels
    {
        private string m_Shortage;

        [SetUp]
        public void SetUp()
        {
            SongStems[] songs = { new SongStems("Town", 4), new SongStems("Fanfare", 3), new SongStems("Battle", 5) };

            m_Shortage = MusicChannelsCheck.FindShortage(8, "m_MusicMixerGroups", songs);
        }

        [Test]
        public void ThenBothSongsAreNamed()
        {
            StringAssert.Contains("[Battle] (5 stems)", m_Shortage);
            StringAssert.Contains("[Town] (4 stems)", m_Shortage);
        }

        [Test]
        public void ThenTheCountsAreNamed()
        {
            StringAssert.Contains("needs 9 music channels, and m_MusicMixerGroups has 8", m_Shortage);
        }
    }
}
