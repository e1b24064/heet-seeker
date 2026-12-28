using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>1,000通り作って、どの館でも決まりが守られているか確かめる。</summary>
    public sealed class MansionPlannerTests
    {
        private const int PlanCount = 1000;

        private static readonly RoomKind[] GroundRooms =
        {
            RoomKind.EntranceHall, RoomKind.DiningRoom, RoomKind.Kitchen, RoomKind.DrawingRoom, RoomKind.StorageRoom,
            RoomKind.SunRoom, RoomKind.SmokingRoom, RoomKind.Garage, RoomKind.FrontStairs, RoomKind.BackStairs,
        };
        private static readonly RoomKind[] UpperRooms =
        {
            RoomKind.Study, RoomKind.TrophyRoom, RoomKind.MasterBedroom, RoomKind.Bathroom, RoomKind.GuestRoom,
            RoomKind.Library, RoomKind.DressingRoom, RoomKind.FrontStairs, RoomKind.BackStairs,
        };

        private static MansionPlan[] _plans;

        [SetUp]
        public void SetUp()
        {
            if (_plans == null) _plans = Enumerable.Range(0, PlanCount).Select(MansionPlanner.Create).ToArray();
        }

        [Test]
        public void 部屋が全部そろっている()
        {
            Assert.That(_plans.All(plan => new HashSet<RoomKind>(plan.Ground.Rooms.Keys).SetEquals(GroundRooms)
                && new HashSet<RoomKind>(plan.Upper.Rooms.Keys).SetEquals(UpperRooms)), Is.True);
        }

        [Test]
        public void 部屋と廊下が重ならない()
        {
            Assert.That(Floors().All(floor =>
            {
                List<Vector2Int> cells = floor.Rooms.Values.SelectMany(CellsOf).Concat(floor.Corridor).ToList();
                return cells.Distinct().Count() == cells.Count;
            }), Is.True);
        }

        [Test]
        public void 溶かさず鍵も使わずに_ガレージ以外の全部へ行ける()
        {
            Assert.That(Floors().All(floor =>
            {
                HashSet<RoomKind> reached = FloorPlan.FindReachable(floor.Doors);
                return floor.Rooms.Keys.All(room => reached.Contains(room) != (room == RoomKind.Garage));
            }), Is.True);
        }

        [Test]
        public void ガレージと階段以外は出口が2つ以上ある()
        {
            Assert.That(Floors().All(floor => floor.Rooms.Keys
                .Where(room => room != RoomKind.Garage && !RoomCatalog.IsStairs(room))
                .All(room => floor.CountExits(room) >= 2)), Is.True);
        }

        [Test]
        public void 階段は1階と2階で同じ場所にある()
        {
            Assert.That(_plans.All(plan => new[] { RoomKind.FrontStairs, RoomKind.BackStairs }
                .All(stairs => plan.Ground.Rooms[stairs].Equals(plan.Upper.Rooms[stairs]))), Is.True);
        }

        [Test]
        public void 階段の下と上の出口は反対の端にある()
        {
            Assert.That(_plans.All(plan => new[] { RoomKind.FrontStairs, RoomKind.BackStairs }
                .All(stairs => ExitOf(plan.Upper, stairs).y - ExitOf(plan.Ground, stairs).y
                    == RoomCatalog.LengthOf(stairs) - 1)), Is.True);
        }

        [Test]
        public void 扉は隣り合うマスの間にある()
        {
            Assert.That(Floors().All(floor => floor.Doors.All(door =>
                Mathf.Abs(door.Cell.x - door.BeyondCell.x) + Mathf.Abs(door.Cell.y - door.BeyondCell.y) == 1
                && IsIn(floor, door.Room, door.Cell) && IsIn(floor, door.Beyond, door.BeyondCell))), Is.True);
        }

        [Test]
        public void 同じ場所に扉が2つ付かない()
        {
            Assert.That(Floors().All(floor => floor.Doors
                .Select(door => (door.Cell + door.BeyondCell, door.Cell.x == door.BeyondCell.x))
                .Distinct().Count() == floor.Doors.Count), Is.True);
        }

        [Test]
        public void 凍った扉と打ち付けた扉が各階にある()
        {
            Assert.That(Floors().All(floor => Count(floor, DoorKind.Frozen) == 2
                && Count(floor, DoorKind.Boarded) >= 1 && Count(floor, DoorKind.Boarded) <= 3), Is.True);
        }

        [Test]
        public void 同じシード値なら同じ間取りになる()
        {
            MansionPlan again = MansionPlanner.Create(7);

            Assert.That(again.Ground.Doors.SequenceEqual(_plans[7].Ground.Doors)
                && again.Upper.Doors.SequenceEqual(_plans[7].Upper.Doors), Is.True);
        }

        private static IEnumerable<FloorPlan> Floors() => _plans.SelectMany(plan => new[] { plan.Ground, plan.Upper });

        private static int Count(FloorPlan floor, DoorKind kind) => floor.Doors.Count(door => door.Kind == kind);

        private static Vector2Int ExitOf(FloorPlan floor, RoomKind room) =>
            floor.Doors.First(door => door.Touches(room)).Cell;

        private static bool IsIn(FloorPlan floor, RoomKind room, Vector2Int cell)
        {
            if (room == RoomKind.Corridor) return floor.Corridor.Contains(cell);
            if (room != RoomKind.None) return floor.Rooms[room].Contains(cell);
            return !floor.Corridor.Contains(cell) && !floor.Rooms.Values.Any(area => area.Contains(cell));
        }

        private static IEnumerable<Vector2Int> CellsOf(RectInt area)
        {
            for (int x = area.xMin; x < area.xMax; x++)
                for (int y = area.yMin; y < area.yMax; y++)
                    yield return new Vector2Int(x, y);
        }
    }
}
