namespace HeatSeeker.Flow
{
    /// <summary>今ゲームがどの段階か。</summary>
    public enum GamePhase
    {
        Title,
        Intro,
        Playing,

        /// <summary>体温がなくなって死んだ。</summary>
        Frozen,

        /// <summary>除雪車で脱出した。</summary>
        Escaped,
    }
}
