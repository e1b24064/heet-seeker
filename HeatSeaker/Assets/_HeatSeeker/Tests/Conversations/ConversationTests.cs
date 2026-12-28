using HeatSeeker.Conversations;
using NUnit.Framework;

namespace HeatSeeker.Tests.Conversations
{
    public sealed class ConversationTests
    {
        private int _reached;
        private int _started;
        private bool _isFinished;

        [Test]
        public void 途中で押すと残りが全部出て_もう一度押すと次へ進む()
        {
            Conversation conversation = Create(0f, 0f);
            conversation.Tick(0.01f);
            Assert.That(conversation.IsWaiting, Is.False);

            conversation.Press();
            Assert.That(conversation.Index, Is.EqualTo(0));
            Assert.That(conversation.IsWaiting, Is.True);

            conversation.Press();
            Assert.That(conversation.Index, Is.EqualTo(1));
        }

        [Test]
        public void 間が空いている時は_押しても進まない()
        {
            Conversation conversation = Create(1f, 0f);
            Assert.That(_reached, Is.EqualTo(1));
            Assert.That(_started, Is.EqualTo(0));

            conversation.Press();
            conversation.Press();
            conversation.Tick(0.5f);
            Assert.That(conversation.Index, Is.EqualTo(0));
            Assert.That(conversation.VisibleCount, Is.EqualTo(0));

            conversation.Tick(0.6f);
            Assert.That(_started, Is.EqualTo(1));
        }

        [Test]
        public void 最後まで読むと終わり_その後は押しても何も起きない()
        {
            Conversation conversation = Create(0f, 0f);
            for (int i = 0; i < 4; i++) conversation.Press();
            Assert.That(_isFinished, Is.True);

            conversation.Press();
            Assert.That(_reached, Is.EqualTo(2));
        }

        [Test]
        public void 句点の後は_普通の文字より長く待つ()
        {
            var typewriter = new Typewriter();
            typewriter.Begin(". a");
            typewriter.Tick(0.01f);
            typewriter.Tick(0.2f);
            Assert.That(typewriter.Count, Is.EqualTo(1));

            typewriter.Begin("aaa");
            typewriter.Tick(0.01f);
            typewriter.Tick(0.2f);
            Assert.That(typewriter.IsComplete, Is.True);
        }

        [Test]
        public void 長押しは_離すと戻り_押し続けるといっぱいになる()
        {
            var gauge = new HoldGauge(1f);
            gauge.Tick(true, 0.6f);
            gauge.Tick(false, 0.5f);
            Assert.That(gauge.Ratio, Is.EqualTo(0f));

            gauge.Tick(true, 0.6f);
            gauge.Tick(true, 0.6f);
            Assert.That(gauge.IsFull, Is.True);
        }

        private Conversation Create(float firstPause, float secondPause)
        {
            _reached = _started = 0;
            _isFinished = false;
            var conversation = new Conversation(new[] { "Hello there", "Bye" }, new[] { firstPause, secondPause });
            conversation.Reached += _ => _reached++;
            conversation.Started += _ => _started++;
            conversation.Finished += () => _isFinished = true;
            conversation.Begin();
            return conversation;
        }
    }
}
