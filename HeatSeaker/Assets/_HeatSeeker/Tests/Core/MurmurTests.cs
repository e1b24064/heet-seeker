using HeatSeeker.Core;
using NUnit.Framework;

namespace HeatSeeker.Tests.Core
{
    public sealed class MurmurTests
    {
        private const string Key = "test.murmur";
        private int _count;

        [SetUp]
        public void SetUp()
        {
            Murmur.Forget();
            _count = 0;
        }

        [Test]
        public void 初めての時だけ言う()
        {
            Listen(() =>
            {
                Murmur.SayOnce(Key);
                Murmur.SayOnce(Key);
            });
            Assert.That(_count, Is.EqualTo(1));
        }

        [Test]
        public void 忘れると_もう一度言う()
        {
            Listen(() =>
            {
                Murmur.SayOnce(Key);
                Murmur.Forget();
                Murmur.SayOnce(Key);
            });
            Assert.That(_count, Is.EqualTo(2));
        }

        [Test]
        public void 知っていることは言わない()
        {
            Listen(() =>
            {
                Murmur.Learn(Key);
                Murmur.SayOnce(Key);
            });
            Assert.That(_count, Is.EqualTo(0));
        }

        private void Listen(System.Action act)
        {
            System.Action<string> count = key => _count++;
            Murmur.Said += count;
            act();
            Murmur.Said -= count;
        }
    }
}
