using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>家具の大きさと、どの部屋に何を置くか。</summary>
    public static class FurnitureCatalog
    {
        // x：幅、y：奥行き（m）。前から見た時の大きさ
        private static readonly Dictionary<FurnitureKind, Vector2> Sizes = new Dictionary<FurnitureKind, Vector2>
        {
            { FurnitureKind.CoatStand, new Vector2(0.5f, 0.5f) },
            { FurnitureKind.ConsoleTable, new Vector2(1.2f, 0.4f) },
            { FurnitureKind.GrandfatherClock, new Vector2(0.55f, 0.4f) },
            // 椅子も含む
            { FurnitureKind.DiningTable, new Vector2(4.2f, 1.9f) },
            { FurnitureKind.Sideboard, new Vector2(1.6f, 0.5f) },
            { FurnitureKind.Cabinet, new Vector2(1.2f, 0.45f) },
            { FurnitureKind.Counter, new Vector2(2.2f, 0.65f) },
            { FurnitureKind.KitchenIsland, new Vector2(1.5f, 0.75f) },
            { FurnitureKind.Refrigerator, new Vector2(0.8f, 0.75f) },
            { FurnitureKind.Sofa, new Vector2(2f, 0.9f) },
            { FurnitureKind.Armchair, new Vector2(0.9f, 0.9f) },
            { FurnitureKind.Piano, new Vector2(1.5f, 0.65f) },
            { FurnitureKind.Shelf, new Vector2(1.2f, 0.4f) },
            { FurnitureKind.Crate, new Vector2(0.8f, 0.7f) },
            { FurnitureKind.Bookshelf, new Vector2(1.2f, 0.35f) },
            { FurnitureKind.Desk, new Vector2(1.6f, 0.8f) },
            { FurnitureKind.StuffedBear, new Vector2(0.9f, 0.9f) },
            { FurnitureKind.GlassCase, new Vector2(1.3f, 0.7f) },
            { FurnitureKind.DoubleBed, new Vector2(1.8f, 2.1f) },
            { FurnitureKind.SingleBed, new Vector2(1.1f, 2.1f) },
            { FurnitureKind.Wardrobe, new Vector2(1.4f, 0.6f) },
            { FurnitureKind.Dresser, new Vector2(1.1f, 0.5f) },
            { FurnitureKind.Bathtub, new Vector2(1.6f, 0.75f) },
            { FurnitureKind.Washstand, new Vector2(0.9f, 0.5f) },
            { FurnitureKind.Workbench, new Vector2(1.8f, 0.6f) },
        };

        // 周りをぐるっと回れるように、部屋の中ほどへ置く物。大きい物から並べる
        private static readonly Dictionary<RoomKind, FurnitureKind[]> Islands = new Dictionary<RoomKind, FurnitureKind[]>
        {
            { RoomKind.EntranceHall, new[] { FurnitureKind.GlassCase } },
            { RoomKind.DiningRoom, new[] { FurnitureKind.DiningTable } },
            { RoomKind.Kitchen, new[] { FurnitureKind.KitchenIsland } },
            { RoomKind.DrawingRoom, new[] { FurnitureKind.Sofa, FurnitureKind.Armchair } },
            { RoomKind.Study, new[] { FurnitureKind.Desk } },
            { RoomKind.TrophyRoom, new[] { FurnitureKind.GlassCase, FurnitureKind.StuffedBear, FurnitureKind.StuffedBear } },
            { RoomKind.SunRoom, new[] { FurnitureKind.Armchair, FurnitureKind.Armchair } },
            { RoomKind.SmokingRoom, new[] { FurnitureKind.Armchair, FurnitureKind.Armchair } },
            // 棚の間を縫って逃げられる
            { RoomKind.Library, new[] { FurnitureKind.Bookshelf, FurnitureKind.Bookshelf, FurnitureKind.Bookshelf } },
        };

        // 壁につけて置く物。無くてはならない物から並べる
        private static readonly Dictionary<RoomKind, FurnitureKind[]> WallPieces = new Dictionary<RoomKind, FurnitureKind[]>
        {
            { RoomKind.EntranceHall, new[] { FurnitureKind.GrandfatherClock, FurnitureKind.ConsoleTable, FurnitureKind.CoatStand } },
            { RoomKind.DiningRoom, new[] { FurnitureKind.Sideboard, FurnitureKind.Cabinet } },
            { RoomKind.Kitchen, new[] { FurnitureKind.Counter, FurnitureKind.Refrigerator, FurnitureKind.Shelf } },
            { RoomKind.DrawingRoom, new[] { FurnitureKind.Piano, FurnitureKind.Cabinet, FurnitureKind.CoatStand } },
            { RoomKind.StorageRoom, new[] { FurnitureKind.Shelf, FurnitureKind.Crate } },
            { RoomKind.Garage, new[] { FurnitureKind.Workbench, FurnitureKind.Shelf } },
            { RoomKind.Study, new[] { FurnitureKind.Bookshelf, FurnitureKind.Bookshelf, FurnitureKind.Bookshelf } },
            { RoomKind.TrophyRoom, new[] { FurnitureKind.Cabinet, FurnitureKind.ConsoleTable } },
            { RoomKind.MasterBedroom, new[] { FurnitureKind.DoubleBed, FurnitureKind.Wardrobe, FurnitureKind.Dresser, FurnitureKind.CoatStand } },
            { RoomKind.Bathroom, new[] { FurnitureKind.Bathtub, FurnitureKind.Washstand } },
            { RoomKind.GuestRoom, new[] { FurnitureKind.SingleBed, FurnitureKind.Wardrobe, FurnitureKind.ConsoleTable } },
            // 窓を塞がないように、低い物だけを置く
            { RoomKind.SunRoom, new[] { FurnitureKind.ConsoleTable, FurnitureKind.Sideboard } },
            { RoomKind.SmokingRoom, new[] { FurnitureKind.Sideboard, FurnitureKind.Cabinet, FurnitureKind.GrandfatherClock } },
            { RoomKind.Library, new[] { FurnitureKind.Desk, FurnitureKind.Bookshelf, FurnitureKind.Bookshelf, FurnitureKind.ConsoleTable } },
            { RoomKind.DressingRoom, new[] { FurnitureKind.Dresser, FurnitureKind.Wardrobe, FurnitureKind.CoatStand } },
        };

        // 窓の下に置いても、外が見える高さの物
        private static readonly HashSet<FurnitureKind> LowPieces = new HashSet<FurnitureKind>
        {
            FurnitureKind.ConsoleTable, FurnitureKind.Sideboard, FurnitureKind.Counter, FurnitureKind.Desk, FurnitureKind.Crate,
            FurnitureKind.DoubleBed, FurnitureKind.SingleBed, FurnitureKind.Bathtub, FurnitureKind.Sofa, FurnitureKind.Armchair,
        };

        /// <summary>前から見た幅（x）と奥行き（y）。単位はm。</summary>
        public static Vector2 SizeOf(FurnitureKind kind) => Sizes[kind];

        /// <summary>窓の下に置いてもよいか。</summary>
        public static bool IsLow(FurnitureKind kind) => LowPieces.Contains(kind);

        /// <summary>部屋の中ほどに置く物。</summary>
        public static IReadOnlyList<FurnitureKind> IslandsOf(RoomKind room) => Find(Islands, room);

        /// <summary>壁につけて置く物。</summary>
        public static IReadOnlyList<FurnitureKind> WallPiecesOf(RoomKind room) => Find(WallPieces, room);

        private static FurnitureKind[] Find(Dictionary<RoomKind, FurnitureKind[]> table, RoomKind room) =>
            table.TryGetValue(room, out FurnitureKind[] kinds) ? kinds : Array.Empty<FurnitureKind>();
    }
}
