using HeatSeeker.Fire;
using NUnit.Framework;

namespace HeatSeeker.Tests.Fire
{
    public sealed class HearthFireTests
    {
        private static HearthFire Create() =>
            new HearthFire(burnSeconds: 60f, safeRadiusAtStart: 2.5f, safeRadiusAtEnd: 1.2f);

        [Test]
        public void 薪をくべるまでは燃えていない()
        {
            HearthFire fire = Create();
            Assert.That(fire.IsBurning, Is.False);
            Assert.That(fire.SafeRadius, Is.EqualTo(0f));
        }

        [Test]
        public void 薪をくべると1分燃えて消える()
        {
            HearthFire fire = Create();
            fire.AddWood();

            fire.Tick(59f);
            Assert.That(fire.IsBurning, Is.True);

            fire.Tick(1.1f);
            Assert.That(fire.IsBurning, Is.False);
        }

        [Test]
        public void 弱まるほど安全な範囲が狭くなり消えるとなくなる()
        {
            HearthFire fire = Create();
            fire.AddWood();
            Assert.That(fire.SafeRadius, Is.EqualTo(2.5f).Within(0.01f));

            fire.Tick(30f);
            Assert.That(fire.SafeRadius, Is.EqualTo(1.85f).Within(0.01f));

            fire.Tick(30f);
            Assert.That(fire.SafeRadius, Is.EqualTo(0f));
        }

        [Test]
        public void 途中で薪を足すと元の強さに戻る()
        {
            HearthFire fire = Create();
            fire.AddWood();
            fire.Tick(50f);
            fire.AddWood();

            Assert.That(fire.Ratio, Is.EqualTo(1f));
        }
    }
}
