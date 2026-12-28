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

        [Test]
        public void タイトルではEscを押しても閉じない()
        {
            _menu.OpenTitle();
            _menu.Toggle(canOpen: false);

            Assert.That(_menu.Page == PausePage.Title, Is.True);
        }

        [Test]
        public void タイトルから開いた設定はタイトルに戻る()
        {
            _menu.OpenTitle();
            _menu.OpenSettings();
            _menu.Back();

            Assert.That(_menu.Page == PausePage.Title, Is.True);
        }

        [Test]
        public void メモを閉じると一覧に戻りもう一度で最初の画面に戻る()
        {
            _menu.Toggle(canOpen: true);
            _menu.OpenNotes();
            _menu.OpenNote(2);
            _menu.Back();
            Assert.That(_menu.Page == PausePage.Notes, Is.True);

            _menu.Back();
            Assert.That(_menu.Page == PausePage.Main, Is.True);
        }

        [Test]
        public void タイトルを出た後のポーズはポーズの画面に戻る()
        {
            _menu.OpenTitle();
            _menu.Close();
            _menu.Toggle(canOpen: true);
            _menu.OpenNotes();
            _menu.Back();

            Assert.That(_menu.Page == PausePage.Main, Is.True);
        }
    }
}
