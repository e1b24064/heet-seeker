using HeatSeeker.Items;

namespace HeatSeeker.Mansion
{
    /// <summary>どの部屋に何を置くか。部屋の中のどこに置くかは、家具を並べた後に決める。</summary>
    public readonly struct PlannedItem
    {
        public readonly ItemKind Kind;
        public readonly RoomKind Room;

        public PlannedItem(ItemKind kind, RoomKind room)
        {
            Kind = kind;
            Room = room;
        }
    }
}
