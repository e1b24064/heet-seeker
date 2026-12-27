using HeatSeeker.Temperature;
using NUnit.Framework;

namespace HeatSeeker.Tests.Temperature
{
    public sealed class BodyTemperatureTests
    {
        private const float Frame = 1f / 60f;

        private static BodyTemperature Create() => new BodyTemperature(lossPerMinute: 5f, lossPerMinuteWithLighter: 4f);

        private static float MinutesUntilFrozen(bool isLighterLit)
        {
            BodyTemperature temperature = Create();
            int frames = 0;
            while (!temperature.IsFrozen)
            {
                temperature.Tick(isLighterLit, Frame);
                frames++;
            }
            return frames / 60f / 60f;
        }

        [Test]
        public void 火なしだと約20分で凍死する()
        {
            Assert.That(MinutesUntilFrozen(isLighterLit: false), Is.EqualTo(20f).Within(0.05f));
        }

        [Test]
        public void ライターを点け続けると約25分で凍死する()
        {
            Assert.That(MinutesUntilFrozen(isLighterLit: true), Is.EqualTo(25f).Within(0.05f));
        }

        [Test]
        public void 暖めても100パーセントを超えない()
        {
            BodyTemperature temperature = Create();
            temperature.Change(-10f);
            temperature.Change(50f);

            Assert.That(temperature.Percent, Is.EqualTo(100f));
        }

        [Test]
        public void 凍死の通知は1回だけ()
        {
            BodyTemperature temperature = Create();
            int count = 0;
            temperature.Frozen += () => count++;

            temperature.Change(-150f);
            temperature.Change(-10f);
            temperature.Tick(false, Frame);

            Assert.That(count, Is.EqualTo(1));
            Assert.That(temperature.Percent, Is.EqualTo(0f));
        }

        [Test]
        public void 凍死した後は暖めても戻らない()
        {
            BodyTemperature temperature = Create();
            temperature.Change(-100f);
            temperature.Change(50f);

            Assert.That(temperature.IsFrozen, Is.True);
            Assert.That(temperature.Percent, Is.EqualTo(0f));
        }
    }
}
