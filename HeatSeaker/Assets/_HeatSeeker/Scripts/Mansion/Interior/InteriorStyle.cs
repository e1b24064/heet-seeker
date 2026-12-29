namespace HeatSeeker.Mansion
{
    /// <summary>部屋ごとの、壁と床の種類。</summary>
    public static class InteriorStyle
    {
        public static InteriorSurface WallOf(RoomKind room)
        {
            switch (room)
            {
                case RoomKind.Kitchen:
                case RoomKind.Bathroom:
                case RoomKind.StorageRoom:
                    return InteriorSurface.TiledWall;
                case RoomKind.DrawingRoom:
                case RoomKind.MasterBedroom:
                case RoomKind.GuestRoom:
                case RoomKind.DressingRoom:
                case RoomKind.SunRoom:
                    return InteriorSurface.RoseWall;
                default:
                    return InteriorSurface.GreenWall;
            }
        }

        public static InteriorSurface FloorOf(RoomKind room) =>
            room == RoomKind.Kitchen || room == RoomKind.Bathroom ? InteriorSurface.TiledFloor : InteriorSurface.WoodFloor;
    }
}
