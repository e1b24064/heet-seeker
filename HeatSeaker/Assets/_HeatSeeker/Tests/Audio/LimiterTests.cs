using System.Linq;
using HeatSeeker.Audio;
using NUnit.Framework;

namespace HeatSeeker.Tests.Audio
{
    public sealed class LimiterTests
    {
        private Limiter _limiter;

        [SetUp]
        public void SetUp() => _limiter = new Limiter(ceiling: 0.95f, releaseSeconds: 0.1f);

        [Test]
        public void 小さい音は変えない()
        {
            Assert.That(Process(0.5f).Max(), Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void 重なって大きくなっても上限を超えない()
        {
            Assert.That(Process(3f).Max(), Is.LessThan(0.9501f));
        }

        [Test]
        public void 大きい音の後はしばらく小さく保ってから元に戻る()
        {
            Process(3f);
            Assert.That(Process(0.5f).Last(), Is.LessThan(0.5f));

            for (int i = 0; i < 10; i++) Process(0.5f);
            Assert.That(Process(0.5f).Last(), Is.EqualTo(0.5f).Within(0.0001f));
        }

        private float[] Process(float level)
        {
            float[] samples = Enumerable.Repeat(level, 2048).ToArray();
            _limiter.Process(samples, channels: 2, sampleRate: 48000);
            return samples;
        }
    }
}
