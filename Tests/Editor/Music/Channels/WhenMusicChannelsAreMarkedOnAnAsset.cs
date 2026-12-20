using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using RPGFramework.Audio.Editor;

namespace RPGFramework.Audio.Tests.Music.Channels
{
    internal sealed class WhenMusicChannelsAreMarkedOnAnAsset
    {
        private FieldInfo[]  m_Readable;
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            FieldInfo[] fields = { typeof(ChannelsOnAnAsset).GetField(nameof(ChannelsOnAnAsset.Groups)) };

            m_Problems = new List<string>();
            m_Readable = MusicChannelsCheck.FindReadable(fields, m_Problems);
        }

        [Test]
        public void ThenItIsRead()
        {
            Assert.AreEqual(1, m_Readable.Length);
        }

        [Test]
        public void ThenNothingIsReported()
        {
            CollectionAssert.IsEmpty(m_Problems);
        }
    }
}
