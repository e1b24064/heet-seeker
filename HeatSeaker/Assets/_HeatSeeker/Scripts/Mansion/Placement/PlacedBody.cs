using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>倒れている場所が決まった遺体。</summary>
    public sealed class PlacedBody
    {
        public RoomKind Room { get; }

        public bool IsUpper { get; }

        /// <summary>上から見た範囲（m）。yが奥行きになる</summary>
        public Rect Area { get; }

        /// <summary>足を向ける角度（度）。0で奥、90で右を向く</summary>
        public float Angle { get; }

        public PlacedBody(RoomKind room, bool isUpper, Rect area, float angle)
        {
            Room = room;
            IsUpper = isUpper;
            Area = area;
            Angle = angle;
        }
    }
}
