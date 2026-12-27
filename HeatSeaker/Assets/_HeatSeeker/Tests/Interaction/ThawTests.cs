using HeatSeeker.Interaction;
using NUnit.Framework;

namespace HeatSeeker.Tests.Interaction
{
    public sealed class ThawTests
    {
        private Thaw _thaw;

        [SetUp]
        public void SetUp() => _thaw = new Thaw(6f);

        [Test]
        public void 最初は溶けていない()
        {
            Assert.That(_thaw.IsDone, Is.False);
            Assert.That(_thaw.Progress, Is.EqualTo(0.0));
        }

        [Test]
        public void 途中でやめても溶けた分は残る()
        {
            _thaw.Heat(2f);
            _thaw.Heat(1f);

            Assert.That(_thaw.Progress, Is.EqualTo(0.5));
        }

        [Test]
        public void 決めた秒数だけ当てると溶けきる()
        {
            _thaw.Heat(6f);

            Assert.That(_thaw.IsDone, Is.True);
        }

        [Test]
        public void 当てすぎても1を超えない()
        {
            _thaw.Heat(10f);

            Assert.That(_thaw.Progress, Is.EqualTo(1.0));
        }
    }
}
