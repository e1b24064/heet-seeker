namespace HeatSeeker.Mansion
{
    /// <summary>間取りに出てくる場所の種類。1つの館に、それぞれ1つずつある。</summary>
    public enum RoomKind
    {
        /// <summary>どこでもない場所。打ち付けた扉の向こう側</summary>
        None,
        Corridor,
        EntranceHall,
        DiningRoom,
        Kitchen,
        DrawingRoom,
        StorageRoom,
        Garage,
        Study,
        TrophyRoom,
        MasterBedroom,
        Bathroom,
        GuestRoom,
        /// <summary>外に面した壁が、全部窓の部屋</summary>
        SunRoom,
        SmokingRoom,
        Library,
        DressingRoom,
        /// <summary>玄関側の階段</summary>
        FrontStairs,
        /// <summary>奥の階段</summary>
        BackStairs,
    }
}
