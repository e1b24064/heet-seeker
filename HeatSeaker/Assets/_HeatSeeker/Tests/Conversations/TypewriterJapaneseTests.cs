using HeatSeeker.Conversations;
using NUnit.Framework;

namespace HeatSeeker.Tests.Conversations
{
    public sealed class TypewriterJapaneseTests
    {
        [Test]
        public void 日本語は英語よりゆっくり出る()
        {
            Assert.That(CountAfter("あいうえおかきくけこ", 0.2f) < CountAfter("abcdefghij", 0.2f), Is.True);
        }

        [Test]
        public void 句点の後は少し待つ()
        {
            Assert.That(CountAfter("寒い。眠い", 0.3f), Is.EqualTo(3));
        }

        private static int CountAfter(string text, float seconds)
        {
            var typewriter = new Typewriter();
            typewriter.Begin(text);
            typewriter.Tick(seconds);
            return typewriter.Count;
        }
    }
}
