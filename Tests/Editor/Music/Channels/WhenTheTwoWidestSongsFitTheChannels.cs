using NUnit.Framework;
using RPGFramework.Audio.Editor;

namespace RPGFramework.Audio.Tests.Music.Channels
{
    internal sealed class WhenTheTwoWidestSongsFitTheChannels
    {
        private string m_Shortage;

        [SetUp]
        public void SetUp()
        {
            SongStems[] songs = { new SongStems("Town", 4), new SongStems("Battle", 3), new SongStems("Fanfare", 2) };

            m_Shortage = MusicChannelsCheck.FindShortage(7, "m_MusicMixerGroups", songs);
        }

        [Test]
        public void ThenNothingIsReported()
        {
            Assert.IsNull(m_Shortage);
        }
    }
}
