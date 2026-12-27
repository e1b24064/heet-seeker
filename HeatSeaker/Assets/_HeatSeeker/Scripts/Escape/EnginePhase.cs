namespace HeatSeeker.Escape
{
    /// <summary>除雪車が、脱出までのどの段階か。</summary>
    public enum EnginePhase
    {
        /// <summary>部品が足りない。</summary>
        Broken,

        /// <summary>部品が揃い、暖機している。</summary>
        Warming,

        /// <summary>暖機が終わり、乗れる。</summary>
        Ready,

        /// <summary>乗って出発した。</summary>
        Departed,
    }
}
