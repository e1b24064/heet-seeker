using HeatSeeker.Conversations;
using NUnit.Framework;

namespace HeatSeeker.Tests.Conversations
{
    public sealed class LetterBeatTests
    {
        [Test]
        public void 文字だけを数えて_2文字に1回鳴らす()
        {
            var beat = new LetterBeat();
            beat.Begin("Ab, cd");

            Assert.That(beat.MoveTo(1), Is.True);
            Assert.That(beat.MoveTo(2), Is.False);
            Assert.That(beat.MoveTo(4), Is.False);
            Assert.That(beat.MoveTo(5), Is.True);
            Assert.That(beat.MoveTo(6), Is.False);
        }

        [Test]
        public void 文字が増えていない間は_鳴らさない()
        {
            var beat = new LetterBeat();
            beat.Begin("Hello");

            Assert.That(beat.MoveTo(1), Is.True);
            Assert.That(beat.MoveTo(1), Is.False);
        }

        [Test]
        public void 次のセリフは_最初の文字から鳴らす()
        {
            var beat = new LetterBeat();
            beat.Begin("Hey");
            beat.MoveTo(3);
            beat.Begin("No");

            Assert.That(beat.MoveTo(1), Is.True);
        }
    }
}
