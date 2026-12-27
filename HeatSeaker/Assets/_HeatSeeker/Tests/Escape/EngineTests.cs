using HeatSeeker.Escape;
using HeatSeeker.Items;
using NUnit.Framework;

namespace HeatSeeker.Tests.Escape
{
    public sealed class EngineTests
    {
        private Engine _engine;

        [SetUp]
        public void SetUp() => _engine = new Engine(new[] { ItemKind.Battery, ItemKind.DriveBelt }, 10f);

        [Test]
        public void 部品が足りない間は時間が経っても始まらない()
        {
            _engine.Install(ItemKind.Battery);
            _engine.Tick(100f);

            Assert.That(_engine.Phase == EnginePhase.Broken, Is.True);
        }

        [Test]
        public void 同じ部品は2度要らない()
        {
            _engine.Install(ItemKind.Battery);
            _engine.Install(ItemKind.Battery);

            Assert.That(_engine.Needs(ItemKind.Battery), Is.False);
            Assert.That(_engine.Phase == EnginePhase.Broken, Is.True);
        }

        [Test]
        public void 部品ではない物は要らない()
        {
            Assert.That(_engine.Needs(ItemKind.Firewood), Is.False);
        }

        [Test]
        public void 揃うと暖機が始まり時間が経つと乗れる()
        {
            InstallAll();
            Assert.That(_engine.Phase == EnginePhase.Warming, Is.True);

            _engine.Tick(10f);
            Assert.That(_engine.Phase == EnginePhase.Ready, Is.True);
        }

        [Test]
        public void 暖機が終わるまでは出発できない()
        {
            InstallAll();
            _engine.Depart();
            Assert.That(_engine.Phase == EnginePhase.Warming, Is.True);

            _engine.Tick(10f);
            _engine.Depart();
            Assert.That(_engine.Phase == EnginePhase.Departed, Is.True);
        }

        private void InstallAll()
        {
            _engine.Install(ItemKind.Battery);
            _engine.Install(ItemKind.DriveBelt);
        }
    }
}
