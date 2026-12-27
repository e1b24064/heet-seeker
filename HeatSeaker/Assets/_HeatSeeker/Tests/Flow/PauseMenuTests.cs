using HeatSeeker.Flow;
using NUnit.Framework;

namespace HeatSeeker.Tests.Flow
{
    public sealed class PauseMenuTests
    {
        private PauseMenu _menu;

        [SetUp]
        public void SetUp() => _menu = new PauseMenu();

        [Test]
        public void Escで開いて閉じる()
        {
            _menu.Toggle(canOpen: true);
            Assert.That(_menu.Page == PausePage.Main, Is.True);

            _menu.Toggle(canOpen: true);
            Assert.That(_menu.IsOpen, Is.False);
        }

        [Test]
        public void 遊んでいない時は開かない()
        {
            _menu.Toggle(canOpen: false);
            Assert.That(_menu.IsOpen, Is.False);
        }

        [Test]
        public void 設定でEscを押すと最初の画面に戻る()
        {
            _menu.Toggle(canOpen: true);
            _menu.OpenSettings();
            _menu.Toggle(canOpen: true);

            Assert.That(_menu.Page == PausePage.Main, Is.True);
        }

        [Test]
        public void タイトルに戻る確認をやめると最初の画面に戻る()
        {
            _menu.Toggle(canOpen: true);
            _menu.AskReturnToTitle();
            _menu.Back();

            Assert.That(_menu.Page == PausePage.Main, Is.True);
        }
    }
}
