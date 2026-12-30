using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>300通りの館に家具を置いて、どの部屋でも詰まらないか確かめる。</summary>
    public sealed class FurniturePlannerTests
    {
        private const int PlanCount = 300;

        private static List<FurnishedRoom> _rooms;

        [SetUp]
        public void SetUp()
        {
            if (_rooms == null) _rooms = Enumerable.Range(0, PlanCount).SelectMany(FurnishAll).ToList();
        }

        [Test]
        public void 家具が扉と暖炉と始まりの場所を塞がない()
        {
            Assert.That(_rooms.All(room => !room.Furniture.Any(piece =>
                room.Space.ClearAreas.Any(piece.Area.Overlaps))), Is.True);
        }

        [Test]
        public void 家具どうしが重ならない()
        {
            Assert.That(_rooms.All(room => !room.Furniture.Any(piece =>
                room.Furniture.Any(other => !other.Equals(piece) && other.Area.Overlaps(piece.Area)))), Is.True);
        }

        [Test]
        public void 家具が部屋からはみ出さない()
        {
            const float Tolerance = 0.001f;
            Assert.That(_rooms.All(room => room.Furniture.All(piece =>
                piece.Area.xMin >= room.Space.Bounds.xMin - Tolerance && piece.Area.xMax <= room.Space.Bounds.xMax + Tolerance
                && piece.Area.yMin >= room.Space.Bounds.yMin - Tolerance && piece.Area.yMax <= room.Space.Bounds.yMax + Tolerance)), Is.True);
        }

        [Test]
        public void 背の高い家具が窓を塞がない()
        {
            Assert.That(_rooms.All(room => !room.Furniture.Any(piece => !FurnitureCatalog.IsLow(piece.Kind)
                && !FurnitureCatalog.IslandsOf(room.Space.Room).Contains(piece.Kind)
                && room.Space.WindowAreas.Any(piece.Area.Overlaps))), Is.True);
        }

        [Test]
        public void 扉を全部開けたままでも_部屋のどの扉からもほかの扉と暖炉へ歩いて行ける()
        {
            Assert.That(_rooms.All(room => WalkCheck.AreConnected(room.Space.Bounds,
                room.Furniture.Select(piece => piece.Area).Concat(room.Space.OpenDoors).ToList(), room.Space.Entries)), Is.True);
        }

        [Test]
        public void 何の部屋か分かる家具が必ずある()
        {
            Assert.That(_rooms.All(room =>
            {
                FurnitureKind main = FurnitureCatalog.IslandsOf(room.Space.Room)
                    .Concat(FurnitureCatalog.WallPiecesOf(room.Space.Room)).First();
                return room.Furniture.Any(piece => piece.Kind == main);
            }), Is.True);
        }

        [Test]
        public void 同じシード値なら同じ並びになる()
        {
            MansionPlan plan = MansionPlanner.Create(7);
            IReadOnlyList<PlacedWindow> windows = WindowPlanner.Create(plan).Ground.Windows;
            Assert.That(FurniturePlanner.Create(plan.Ground, windows, 7)
                .SequenceEqual(FurniturePlanner.Create(plan.Ground, windows, 7)), Is.True);
        }

        private static IEnumerable<FurnishedRoom> FurnishAll(int seed)
        {
            MansionPlan plan = MansionPlanner.Create(seed);
            WindowPlan windows = WindowPlanner.Create(plan);
            return Furnish(plan.Ground, windows.Ground, seed).Concat(Furnish(plan.Upper, windows.Upper, seed));
        }

        private static IEnumerable<FurnishedRoom> Furnish(FloorPlan floor, FloorWindows windows, int seed)
        {
            ILookup<RoomKind, PlacedFurniture> furniture =
                FurniturePlanner.Create(floor, windows.Windows, seed).ToLookup(piece => piece.Room);
            foreach (RoomKind room in floor.Rooms.Keys.Where(room => !RoomCatalog.IsStairs(room)))
                yield return new FurnishedRoom(new RoomSpace(floor, room, windows.Windows), furniture[room].ToList());
        }

        private sealed class FurnishedRoom
        {
            public readonly RoomSpace Space;
            public readonly List<PlacedFurniture> Furniture;

            public FurnishedRoom(RoomSpace space, List<PlacedFurniture> furniture)
            {
                Space = space;
                Furniture = furniture;
            }
        }
    }
}
