using HeatSeeker.Audio;
using NUnit.Framework;

namespace HeatSeeker.Tests.Audio
{
    public sealed class StepCounterTests
    {
        private StepCounter _steps;

        [SetUp]
        public void SetUp() => _steps = new StepCounter();

        [Test]
        public void 歩いた距離を歩幅で割った回数だけ鳴る()
        {
            // 10m歩く
            Assert.That(CountSteps(frames: 200, distance: 0.05f, stride: 1f), Is.EqualTo(10));
        }

        [Test]
        public void 止まっている間は鳴らない()
        {
            Assert.That(CountSteps(frames: 500, distance: 0f, stride: 1f), Is.EqualTo(0));
        }

        [Test]
        public void 遠くへ置き直された時は鳴らない()
        {
            Assert.That(_steps.Move(20f, 1f), Is.False);
        }

        private int CountSteps(int frames, float distance, float stride)
        {
            int count = 0;
            for (int i = 0; i < frames; i++)
                if (_steps.Move(distance, stride)) count++;
            return count;
        }
    }
}
