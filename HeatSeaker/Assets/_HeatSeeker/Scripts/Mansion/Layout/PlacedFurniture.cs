using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>置く場所が決まった家具。</summary>
    public readonly struct PlacedFurniture
    {
        public readonly FurnitureKind Kind;
        public readonly RoomKind Room;
        /// <summary>上から見た範囲（m）。yが奥行きになる</summary>
        public readonly Rect Area;
        /// <summary>前を向ける角度（度）。0で奥、90で右を向く</summary>
        public readonly float Angle;

        public PlacedFurniture(FurnitureKind kind, RoomKind room, Rect area, float angle)
        {
            Kind = kind;
            Room = room;
            Area = area;
            Angle = angle;
        }
    }
}
