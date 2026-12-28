using System;
using System.Linq;
using HeatSeeker.Audio;
using NUnit.Framework;

namespace HeatSeeker.Tests.Audio
{
    public sealed class LimiterTests
    {
        private const int SampleRate = 48000;

        private Limiter _limiter;

        [SetUp]
        public void SetUp() => _limiter = new Limiter(ceiling: 0.9f, releaseSeconds: 0.1f, lookAheadSeconds: 0.005f);

        [Test]
        public void 小さい音は遅れるだけで変えない()
        {
            float[] heard = Process(Enumerable.Repeat(0.5f, SampleRate).ToArray());

            Assert.That(heard.First(), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(heard.Last(), Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void 急に大きくなっても上限を超えない()
        {
            // 静かな所から、一瞬だけ3倍の音が来る
            float[] samples = Enumerable.Range(0, SampleRate).Select(i => i % 5000 == 4321 ? 3f : 0.3f).ToArray();

            Assert.That(Process(samples).Max(), Is.LessThan(0.9001f));
        }

        [Test]
        public void 下げる時に音が急に折れ曲がらない()
        {
            // 低い音が、途中で上限の2倍になる
            float[] samples = Enumerable.Range(0, SampleRate)
                .Select(i => (i < 20000 ? 0.4f : 1.8f) * (float)Math.Sin(2.0 * Math.PI * 100.0 * i / SampleRate)).ToArray();
            float[] heard = Process(samples);

            // 頭が平らに切れていれば、同じ値が続く
            int flat = 0;
            for (int i = 21000; i < heard.Length; i++)
                if (Math.Abs(heard[i]) > 0.5f && Math.Abs(heard[i] - heard[i - 1]) < 0.0000001f) flat++;
            Assert.That(flat, Is.LessThan(5f));
        }

        [Test]
        public void 大きい音が過ぎると元の大きさに戻る()
        {
            Process(Enumerable.Repeat(3f, SampleRate).ToArray());
            float[] heard = Process(Enumerable.Repeat(0.5f, SampleRate).ToArray());

            Assert.That(heard.Last(), Is.EqualTo(0.5f).Within(0.001f));
        }

        // ゲームと同じように、少しずつ区切って渡す
        private float[] Process(float[] mono)
        {
            const int BlockFrames = 1024;
            var heard = new float[mono.Length];
            for (int start = 0; start < mono.Length; start += BlockFrames)
            {
                int frames = Math.Min(BlockFrames, mono.Length - start);
                var block = new float[frames * 2];
                for (int i = 0; i < frames; i++) block[i * 2] = block[i * 2 + 1] = mono[start + i];
                _limiter.Process(block, channels: 2, sampleRate: SampleRate);
                for (int i = 0; i < frames; i++) heard[start + i] = block[i * 2];
            }
            return heard;
        }
    }
}
