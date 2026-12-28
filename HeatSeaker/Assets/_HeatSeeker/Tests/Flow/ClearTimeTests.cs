using HeatSeeker.Flow;
using NUnit.Framework;

namespace HeatSeeker.Tests.Flow
{
    public sealed class ClearTimeTests
    {
        [Test]
        public void 分と秒は_いつも2桁で出す()
        {
            Assert.That(ClearTime.Format(65.9f), Is.EqualTo("01:05"));
            Assert.That(ClearTime.Format(23f * 60f + 41f), Is.EqualTo("23:41"));
        }

        [Test]
        public void 一時間を超えたら_時間も出す()
        {
            Assert.That(ClearTime.Format(3600f + 125f), Is.EqualTo("1:02:05"));
        }
    }
}
