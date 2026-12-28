using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>1つの階の窓と、割れた窓から冷気が吹き込む範囲。</summary>
    public sealed class FloorWindows
    {
        public IReadOnlyList<PlacedWindow> Windows { get; }

        /// <summary>早く冷える部屋。この階になければNone。</summary>
        public RoomKind ColdRoom { get; }

        /// <summary>早く冷える廊下の範囲。この階になければnull。</summary>
        public RectInt? ColdCorridor { get; }

        public FloorWindows(IReadOnlyList<PlacedWindow> windows, RoomKind coldRoom, RectInt? coldCorridor)
        {
            Windows = windows;
            ColdRoom = coldRoom;
            ColdCorridor = coldCorridor;
        }
    }
}
