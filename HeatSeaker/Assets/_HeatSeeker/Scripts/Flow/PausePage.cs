namespace HeatSeeker.Flow
{
    /// <summary>タイトルやポーズ中に、どの画面を開いているか。</summary>
    public enum PausePage
    {
        /// <summary>何も開いていない。</summary>
        Closed,

        /// <summary>タイトルの最初の画面。</summary>
        Title,

        /// <summary>ポーズの最初の画面。</summary>
        Main,
        Settings,

        /// <summary>タイトルに戻ってよいかの確認。</summary>
        ConfirmTitle,

        /// <summary>見つけたメモの一覧。</summary>
        Notes,

        /// <summary>メモ1枚。</summary>
        Note,
    }
}
