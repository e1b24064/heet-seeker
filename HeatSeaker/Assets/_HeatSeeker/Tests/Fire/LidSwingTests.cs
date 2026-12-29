using HeatSeeker.Fire;
using NUnit.Framework;

namespace HeatSeeker.Tests.Fire
{
    public sealed class LidSwingTests
    {
        [Test]
        public void 閉じた所と開ききった所で_ぴったり止まる()
        {
            Assert.That(LidSwing.At(0f), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(LidSwing.At(1f), Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void 開く途中で_少しだけ行き過ぎる()
        {
            float most = 0f;
            for (int i = 0; i <= 100; i++)
            {
                float swing = LidSwing.At(i / 100f);
                Assert.That(swing, Is.GreaterThan(-0.0001f));
                if (swing > most) most = swing;
            }
            Assert.That(most, Is.GreaterThan(1.05f));
            Assert.That(most, Is.LessThan(1.2f));
        }
    }
}
