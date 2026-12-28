using HeatSeeker.Ending;
using NUnit.Framework;

namespace HeatSeeker.Tests.Ending
{
    public sealed class PoundingTests
    {
        private static readonly float[] Bangs = { 1f, 1.5f, 2f };

        [Test]
        public void 叩く時刻に_手が窓に届く()
        {
            Assert.That(Pounding.ReachAt(1f, Bangs, 0, true), Is.EqualTo(1f).Within(0.001f));
            Assert.That(Pounding.ReachAt(1.25f, Bangs, 0, true), Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void 両手なら_代わる代わる叩く()
        {
            Assert.That(Pounding.ReachAt(1.5f, Bangs, 0, true), Is.EqualTo(0f).Within(0.001f));
            Assert.That(Pounding.ReachAt(1.5f, Bangs, 1, true), Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void 同じ一発を_2回数えない()
        {
            Assert.That(Pounding.CountBetween(0.9f, 1f, Bangs), Is.EqualTo(1));
            Assert.That(Pounding.CountBetween(1f, 1.1f, Bangs), Is.EqualTo(0));
        }
    }
}
