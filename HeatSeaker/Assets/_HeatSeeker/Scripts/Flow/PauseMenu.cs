using System;

namespace HeatSeeker.Flow
{
    /// <summary>ポーズ画面の行き来の決まり。見た目のことは知らないので、シーンがなくてもテストできる。</summary>
    public sealed class PauseMenu
    {
        public PausePage Page { get; private set; } = PausePage.Closed;

        public bool IsOpen => Page != PausePage.Closed;

        /// <summary>開いている画面が変わった時に呼ばれる。</summary>
        public event Action<PausePage> Changed;

        /// <summary>Escを押した。閉じていれば開き、奥の画面からは1つ戻る。</summary>
        /// <param name="canOpen">今ポーズしてよいか。開いている時は関係ない</param>
        public void Toggle(bool canOpen)
        {
            if (IsOpen) Back();
            else if (canOpen) Open(PausePage.Main);
        }

        /// <summary>1つ前の画面に戻る。最初の画面からは、ゲームに戻る。</summary>
        public void Back() => Open(Page == PausePage.Main ? PausePage.Closed : PausePage.Main);

        public void OpenSettings() => Open(PausePage.Settings);

        public void AskReturnToTitle() => Open(PausePage.ConfirmTitle);

        public void Close() => Open(PausePage.Closed);

        private void Open(PausePage page)
        {
            Page = page;
            Changed?.Invoke(page);
        }
    }
}
