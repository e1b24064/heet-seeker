using HeatSeeker.Player;
using NUnit.Framework;

namespace HeatSeeker.Tests.Player
{
    public sealed class HeatLossTests
    {
        private HeatLoss _loss;

        [SetUp]
        public void SetUp() => _loss = new HeatLoss(lossSeconds: 4f, recoverySeconds: 2f);

        [Test]
        public void 強く吸われるほど速く失う()
        {
            var weak = new HeatLoss(4f, 2f);
            _loss.Tick(1f, 1f);
            weak.Tick(0.5f, 1f);

            Assert.That(_loss.Amount, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(weak.Amount, Is.EqualTo(0.125f).Within(0.001f));
        }

        [Test]
        public void 剥がした後も少し残ってから元に戻る()
        {
            _loss.Tick(1f, 4f);
            _loss.Tick(0f, 1f);
            Assert.That(_loss.Amount, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(_loss.Flow, Is.EqualTo(0f));

            _loss.Tick(0f, 1f);
            Assert.That(_loss.Amount, Is.EqualTo(0f));
        }

        [Test]
        public void 冷えるほど心臓は遅く弱くなる()
        {
            Assert.That(HeartRate.SecondsAt(20f), Is.GreaterThan(HeartRate.SecondsAt(80f)));
            Assert.That(HeartRate.VolumeAt(20f), Is.LessThan(HeartRate.VolumeAt(80f)));
        }
    }
}
