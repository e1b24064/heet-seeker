using System;

namespace HeatSeeker.Flow
{
    /// <summary>
    /// タイトルとポーズの画面の行き来の決まり。設定はどちらからも、メモはタイトルからだけ開ける。
    /// 見た目のことは知らないので、シーンがなくてもテストできる。
    /// </summary>
    public sealed class PauseMenu
    {
        public PausePage Page { get; private set; } = PausePage.Closed;

        public bool IsOpen => Page != PausePage.Closed;

        /// <summary>タイトルから開いた画面か。falseなら、遊んでいる途中。</summary>
        public bool IsAtTitle { get; private set; }

        /// <summary>開いているメモの番号。0から数える。</summary>
        public int NoteNumber { get; private set; }

        private PausePage FirstPage => IsAtTitle ? PausePage.Title : PausePage.Main;

        /// <summary>開いている画面が変わった時に呼ばれる。</summary>
        public event Action<PausePage> Changed;

        /// <summary>タイトルの最初の画面を開く。</summary>
        public void OpenTitle()
        {
            IsAtTitle = true;
            Open(PausePage.Title);
        }

        /// <summary>Escを押した。閉じていれば開き、奥の画面からは1つ戻る。</summary>
        /// <param name="canOpen">今ポーズしてよいか。開いている時は関係ない</param>
        public void Toggle(bool canOpen)
        {
            if (IsOpen)
            {
                Back();
            }
            else if (canOpen)
            {
                IsAtTitle = false;
                Open(PausePage.Main);
            }
        }

        /// <summary>1つ前の画面に戻る。ポーズの最初の画面からはゲームに戻り、タイトルでは何もしない。</summary>
        public void Back()
        {
            switch (Page)
            {
                case PausePage.Title: break;
                case PausePage.Main: Open(PausePage.Closed); break;
                case PausePage.Note: Open(PausePage.Notes); break;
                default: Open(FirstPage); break;
            }
        }

        public void OpenSettings() => Open(PausePage.Settings);

        public void OpenNotes() => Open(PausePage.Notes);

        /// <param name="number">開くメモの番号。0から数える</param>
        public void OpenNote(int number)
        {
            NoteNumber = number;
            Open(PausePage.Note);
        }

        public void AskReturnToTitle() => Open(PausePage.ConfirmTitle);

        public void Close() => Open(PausePage.Closed);

        private void Open(PausePage page)
        {
            Page = page;
            Changed?.Invoke(page);
        }
    }
}
