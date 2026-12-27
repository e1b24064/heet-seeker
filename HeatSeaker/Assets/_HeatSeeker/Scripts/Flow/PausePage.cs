namespace HeatSeeker.Flow
{
    /// <summary>ポーズ中に、どの画面を開いているか。</summary>
    public enum PausePage
    {
        /// <summary>ポーズしていない。</summary>
        Closed,
        Main,
        Settings,

        /// <summary>タイトルに戻ってよいかの確認。</summary>
        ConfirmTitle,
    }
}
