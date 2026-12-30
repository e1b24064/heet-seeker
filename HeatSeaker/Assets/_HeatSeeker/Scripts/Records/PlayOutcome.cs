namespace HeatSeeker.Records
{
    /// <summary>1回の遊びが、どう終わったか。</summary>
    public enum PlayOutcome
    {
        Escaped,

        /// <summary>寒さで体温がなくなった。</summary>
        FrozeToDeath,

        /// <summary>Guestに体温を吸い尽くされた。</summary>
        Drained,

        /// <summary>途中でタイトルに戻ったか、ゲームを閉じた。</summary>
        Quit,
    }
}
