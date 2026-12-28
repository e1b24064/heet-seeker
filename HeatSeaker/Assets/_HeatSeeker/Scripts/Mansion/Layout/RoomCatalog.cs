using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>部屋の大きさと、館全体の寸法。大きさはマスで数える。</summary>
    public static class RoomCatalog
    {
        /// <summary>1マスの幅（m）。廊下の幅でもあり、Guestとはすれ違えない。</summary>
        public const float CellSize = 1.5f;

        /// <summary>1階の床から2階の床までの高さ（m）。</summary>
        public const float FloorHeight = 3.2f;

        // x：廊下に沿う長さ、y：廊下からの奥行き
        private static readonly Dictionary<RoomKind, Vector2Int> Sizes = new Dictionary<RoomKind, Vector2Int>
        {
            { RoomKind.EntranceHall, new Vector2Int(5, 5) },
            { RoomKind.DiningRoom, new Vector2Int(6, 4) },
            { RoomKind.Kitchen, new Vector2Int(4, 3) },
            { RoomKind.DrawingRoom, new Vector2Int(5, 4) },
            { RoomKind.StorageRoom, new Vector2Int(3, 2) },
            { RoomKind.Garage, new Vector2Int(5, 5) },
            { RoomKind.Study, new Vector2Int(4, 4) },
            { RoomKind.TrophyRoom, new Vector2Int(5, 4) },
            { RoomKind.MasterBedroom, new Vector2Int(4, 4) },
            { RoomKind.Bathroom, new Vector2Int(2, 3) },
            { RoomKind.GuestRoom, new Vector2Int(3, 3) },
            { RoomKind.SunRoom, new Vector2Int(5, 3) },
            { RoomKind.SmokingRoom, new Vector2Int(4, 4) },
            { RoomKind.Library, new Vector2Int(5, 4) },
            { RoomKind.DressingRoom, new Vector2Int(3, 3) },
            // 両端の1マスは踊り場。これより短いと、急すぎてGuestが上れない
            { RoomKind.FrontStairs, new Vector2Int(5, 1) },
            { RoomKind.BackStairs, new Vector2Int(5, 1) },
        };

        /// <summary>廊下に沿う長さ。</summary>
        public static int LengthOf(RoomKind kind) => Sizes[kind].x;

        /// <summary>廊下からの奥行き。</summary>
        public static int DepthOf(RoomKind kind) => Sizes[kind].y;

        public static bool IsStairs(RoomKind kind) => kind == RoomKind.FrontStairs || kind == RoomKind.BackStairs;

        public static bool HasFireplace(RoomKind kind) =>
            kind == RoomKind.DiningRoom || kind == RoomKind.DrawingRoom || kind == RoomKind.Study;
    }
}
