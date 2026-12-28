namespace HeatSeeker.Mansion
{
    /// <summary>館全体の窓。早く冷える部屋と廊下が、どちらも1つずつある。</summary>
    public sealed class WindowPlan
    {
        public FloorWindows Ground { get; }
        public FloorWindows Upper { get; }

        /// <summary>早く冷える部屋。</summary>
        public RoomKind ColdRoom => Ground.ColdRoom != RoomKind.None ? Ground.ColdRoom : Upper.ColdRoom;

        public WindowPlan(FloorWindows ground, FloorWindows upper)
        {
            Ground = ground;
            Upper = upper;
        }
    }
}
