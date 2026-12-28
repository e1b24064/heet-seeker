using HeatSeeker.Flow;
using NUnit.Framework;

namespace HeatSeeker.Tests.Flow
{
    public sealed class GameFlowTests
    {
        [Test]
        public void タイトルから導入を通って始まる()
        {
            var flow = new GameFlow(GamePhase.Title);
            flow.Advance();
            Assert.That(flow.Phase == GamePhase.Intro, Is.True);
            flow.Advance();
            Assert.That(flow.Phase == GamePhase.Playing, Is.True);
        }

        [Test]
        public void 遊んでいる間はキーを押しても進まない()
        {
            var flow = new GameFlow(GamePhase.Playing);
            flow.Advance();
            Assert.That(flow.Phase == GamePhase.Playing, Is.True);
        }

        [Test]
        public void 凍死したら導入を飛ばして遊び直す()
        {
            var flow = new GameFlow(GamePhase.Playing);
            flow.Freeze();
            Assert.That(flow.Phase == GamePhase.Frozen, Is.True);
            flow.Advance();
            Assert.That(flow.Phase == GamePhase.Playing, Is.True);
        }

        [Test]
        public void 脱出したらタイトルに戻る()
        {
            var flow = new GameFlow(GamePhase.Playing);
            flow.Escape(60f);
            Assert.That(flow.Phase == GamePhase.Escaped, Is.True);
            flow.Advance();
            Assert.That(flow.Phase == GamePhase.Title, Is.True);
        }

        [Test]
        public void 脱出した時だけ_かかった時間が残る()
        {
            var flow = new GameFlow(GamePhase.Playing);
            Assert.That(flow.ClearSeconds == null, Is.True);
            flow.Escape(90f);
            Assert.That(flow.ClearSeconds == 90f, Is.True);
        }

        [Test]
        public void 遊んでいる途中でタイトルに戻れる()
        {
            var flow = new GameFlow(GamePhase.Playing);
            flow.Quit();
            Assert.That(flow.Phase == GamePhase.Title, Is.True);
        }

        [Test]
        public void 凍死した後にやめても何も起きない()
        {
            var flow = new GameFlow(GamePhase.Playing);
            flow.Freeze();
            flow.Quit();
            Assert.That(flow.Phase == GamePhase.Frozen, Is.True);
        }

        [Test]
        public void 脱出した後に凍死はしない()
        {
            var flow = new GameFlow(GamePhase.Playing);
            flow.Escape(60f);
            flow.Freeze();
            Assert.That(flow.Phase == GamePhase.Escaped, Is.True);
        }
    }
}
