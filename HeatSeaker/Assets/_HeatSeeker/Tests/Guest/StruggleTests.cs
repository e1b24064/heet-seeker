using HeatSeeker.Guest;
using NUnit.Framework;

namespace HeatSeeker.Tests.Guest
{
    public sealed class StruggleTests
    {
        private const float Step = 0.01f;

        private static Struggle Create() => new Struggle(requiredSeconds: 2f, pushSeconds: 0.25f, slipRate: 0.4f, approachSeconds: 1.2f);

        // 1秒にclicksPerSecond回押し続けて、剥がれるまでの秒数
        private static float SecondsToFree(int clicksPerSecond)
        {
            Struggle struggle = Create();
            int stepsPerClick = 100 / clicksPerSecond;
            for (int step = 0; step < 2000; step++)
            {
                if (step % stepsPerClick == 0) struggle.Push();
                struggle.Tick(Step);
                if (struggle.IsFree) return (step + 1) * Step;
            }
            return float.PositiveInfinity;
        }

        [Test]
        public void もがかなければ剥がれない()
        {
            Struggle struggle = Create();
            for (int i = 0; i < 1000; i++) struggle.Tick(Step);
            Assert.That(struggle.Progress, Is.EqualTo(0f));
        }

        [Test]
        public void 押し続ければ剥がれる()
        {
            Assert.That(SecondsToFree(4), Is.EqualTo(2f).Within(0.1f));
        }

        [Test]
        public void 速く連打しても早くは剥がれない()
        {
            Assert.That(SecondsToFree(20), Is.EqualTo(SecondsToFree(4)).Within(0.1f));
        }

        [Test]
        public void ゆっくりだと時間がかかる()
        {
            Assert.That(SecondsToFree(2), Is.GreaterThan(SecondsToFree(4) * 1.5f));
        }

        [Test]
        public void 手を止めると口が迫り払うと離れる()
        {
            Struggle struggle = Create();
            for (int i = 0; i < 120; i++) struggle.Tick(Step);
            Assert.That(struggle.Threat, Is.EqualTo(1f).Within(0.02f));

            struggle.Push();
            for (int i = 0; i < 25; i++) struggle.Tick(Step);
            Assert.That(struggle.Threat, Is.LessThan(0.85f));
        }

        [Test]
        public void 手を止めると押し戻される()
        {
            Struggle struggle = Create();
            struggle.Push();
            for (int i = 0; i < 25; i++) struggle.Tick(Step);
            float before = struggle.Progress;

            for (int i = 0; i < 25; i++) struggle.Tick(Step);
            Assert.That(struggle.Progress, Is.LessThan(before));
        }
    }
}
