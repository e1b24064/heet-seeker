using HeatSeeker.Temperature;
using NUnit.Framework;

namespace HeatSeeker.Tests.Temperature
{
    public sealed class HandWarmerTests
    {
        private const float Frame = 1f / 60f;

        private HandWarmer _warmer;

        [SetUp]
        public void SetUp() => _warmer = new HandWarmer(percentPerSecond: 4f, seconds: 15f);

        private float WarmFor(float seconds)
        {
            float total = 0f;
            for (int i = 0; i < seconds * 60f; i++) total += _warmer.Tick(Frame);
            return total;
        }

        [Test]
        public void 使うまでは何も戻らない()
        {
            Assert.That(WarmFor(5f), Is.EqualTo(0f));
        }

        [Test]
        public void 一秒で4パーセント戻る()
        {
            _warmer.Use();
            Assert.That(WarmFor(1f), Is.EqualTo(4f).Within(0.01f));
        }

        [Test]
        public void 十五秒で冷め_合わせて60パーセント戻る()
        {
            _warmer.Use();
            Assert.That(WarmFor(30f), Is.EqualTo(60f).Within(0.01f));
            Assert.That(_warmer.IsWarm, Is.False);
        }

        [Test]
        public void 続けて2つ使っても無駄にならない()
        {
            _warmer.Use();
            float total = WarmFor(5f);
            _warmer.Use();
            Assert.That(total + WarmFor(60f), Is.EqualTo(120f).Within(0.05f));
        }
    }
}
