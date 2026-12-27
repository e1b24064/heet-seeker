using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>300通りの館で、壁に穴がなく、扉が塞がれていないか確かめる。</summary>
    public sealed class WallPlannerTests
    {
        private const int PlanCount = 300;

        private static FloorPlan[] _floors;

        [SetUp]
        public void SetUp()
        {
            if (_floors == null)
                _floors = Enumerable.Range(0, PlanCount).Select(MansionPlanner.Create)
                    .SelectMany(plan => new[] { plan.Ground, plan.Upper }).ToArray();
        }

        [Test]
        public void 境目には壁か扉のどちらか1つだけがある()
        {
            Assert.That(_floors.All(floor =>
            {
                List<GridEdge> filled = EdgesOf(WallPlanner.FindWalls(floor)).Concat(Openings(floor)).ToList();
                return filled.Count == filled.Distinct().Count()
                    && WallPlanner.FindBorders(floor).SetEquals(filled);
            }), Is.True);
        }

        [Test]
        public void 続いている壁は1枚にまとまっている()
        {
            Assert.That(_floors.All(floor =>
            {
                List<WallRun> walls = WallPlanner.FindWalls(floor);
                var starts = new HashSet<GridEdge>(walls.Select(wall => wall.First));
                return !walls.Any(wall => starts.Contains(wall.First.Next(wall.Length)));
            }), Is.True);
        }

        [Test]
        public void 暖炉とシャッターの後ろは扉のない壁になっている()
        {
            Assert.That(_floors.All(floor => floor.Rooms.Keys.Where(room => RoomCatalog.HasFireplace(room) || room == RoomKind.Garage).All(room =>
            {
                OuterWall wall = OuterWall.Find(floor, room);
                return floor.Doors.Where(door => door.Touches(room))
                    .Select(door => GridEdge.Between(door.Cell, door.BeyondCell))
                    .All(edge => edge.IsAlongX || edge.Start.x != (int)wall.Center.x);
            })), Is.True);
        }

        private static IEnumerable<GridEdge> Openings(FloorPlan floor) => floor.Doors
            .Where(door => door.Kind != DoorKind.Boarded)
            .Select(door => GridEdge.Between(door.Cell, door.BeyondCell));

        private static IEnumerable<GridEdge> EdgesOf(IEnumerable<WallRun> walls) =>
            walls.SelectMany(wall => Enumerable.Range(0, wall.Length).Select(wall.First.Next));
    }
}
