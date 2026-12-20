using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using RPGFramework.Audio.Editor;

namespace RPGFramework.Audio.Tests.Music.Channels
{
    internal sealed class WhenMusicChannelsAreMarkedOnAComponent
    {
        private FieldInfo[]  m_Readable;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            FieldInfo[] fields = { typeof(ChannelsOnAComponent).GetField(nameof(ChannelsOnAComponent.Groups)) };

            m_Problems = new List<string>();
            m_Readable = MusicChannelsCheck.FindReadable(fields, m_Problems);
        }

        [Test]
        public void ThenItIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
            StringAssert.Contains(nameof(ChannelsOnAComponent), m_Problems[0]);
        }

        [Test]
        public void ThenItIsNotRead()
        {
            CollectionAssert.IsEmpty(m_Readable);
        }
    }
}
