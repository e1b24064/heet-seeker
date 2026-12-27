namespace HeatSeeker.Mansion
{
    /// <summary>まっすぐ続く1枚の壁。</summary>
    public readonly struct WallRun
    {
        public readonly GridEdge First;
        /// <summary>何マス続くか</summary>
        public readonly int Length;

        public WallRun(GridEdge first, int length)
        {
            First = first;
            Length = length;
        }
    }
}
