using HeatSeeker.Core;
using NUnit.Framework;

namespace HeatSeeker.Tests.Core
{
    public sealed class FloorDistanceTests
    {
        [Test]
        public void 同じ階なら高さを無視する()
        {
            Assert.That(FloorDistance.Measure(3f, 0f), Is.EqualTo(3f));
        }

        [Test]
        public void 階段の途中でも高さを無視する()
        {
            Assert.That(FloorDistance.Measure(1f, 1.5f), Is.EqualTo(1f));
            Assert.That(FloorDistance.Measure(1f, -1.5f), Is.EqualTo(1f));
        }

        // 一番遠くまで感じるのが、12m先の暖炉
        [Test]
        public void 真上と真下の階には何も届かない()
        {
            Assert.That(FloorDistance.Measure(0f, 3.2f), Is.GreaterThan(11.9f));
            Assert.That(FloorDistance.Measure(0f, -3.2f), Is.GreaterThan(11.9f));
        }
    }
}
