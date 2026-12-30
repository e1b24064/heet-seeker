using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>500通りの館で、開いた扉が道を塞がないか確かめる。</summary>
    public sealed class DoorSwingTests
    {
        private const float PassageWidth = 1.2f;
        private const float PassageDepth = 0.9f;

        private static List<FloorPlan> _floors;

        [SetUp]
        public void SetUp()
        {
            if (_floors == null)
                _floors = Enumerable.Range(0, 500).Select(MansionPlanner.Create).SelectMany(plan => new[] { plan.Ground, plan.Upper }).ToList();
        }

        [Test]
        public void 開け閉めする扉の全部に_開き方が決まっている()
        {
            Assert.That(_floors.All(floor => floor.Swings.Count
                == floor.Doors.Count(door => door.Kind != DoorKind.Open && door.Kind != DoorKind.Boarded)), Is.True);
        }

        [Test]
        public void 廊下へは開かない()
        {
            Assert.That(_floors.All(floor => floor.Swings.All(swing =>
                swing.Into != RoomKind.Corridor && swing.Door.Touches(swing.Into)
                && !floor.Corridor.Any(cell => Shrink(CellArea(cell)).Overlaps(swing.OpenLeaf)))), Is.True);
        }

        [Test]
        public void 開いた扉が_ほかの出入り口を塞がない()
        {
            Assert.That(_floors.All(floor => floor.Swings.All(swing => !floor.Doors.Any(door =>
                door.Touches(swing.Into) && !door.Equals(swing.Door) && swing.OpenLeaf.Overlaps(PassageOf(door, swing.Into))))), Is.True);
        }

        [Test]
        public void 開いた扉どうしがぶつからない()
        {
            Assert.That(_floors.All(floor => !floor.Swings.Any(swing => floor.Swings.Any(other =>
                !other.Door.Equals(swing.Door) && other.Into == swing.Into && other.OpenLeaf.Overlaps(swing.OpenLeaf)))), Is.True);
        }

        private static Rect PassageOf(Doorway door, RoomKind room)
        {
            Vector2 inward = DoorSwing.InwardOf(door, room);
            Vector2 center = DoorSwing.CenterOf(door) + inward * (PassageDepth / 2f);
            Vector2 size = Mathf.Abs(inward.x) > 0.5f ? new Vector2(PassageDepth, PassageWidth) : new Vector2(PassageWidth, PassageDepth);
            return new Rect(center - size / 2f, size);
        }

        private static Rect CellArea(Vector2Int cell) =>
            new Rect(cell.x * RoomCatalog.CellSize, cell.y * RoomCatalog.CellSize, RoomCatalog.CellSize, RoomCatalog.CellSize);

        // 壁の厚みの分は、廊下の側にもかかる
        private static Rect Shrink(Rect area) => Rect.MinMaxRect(area.xMin + 0.12f, area.yMin + 0.12f, area.xMax - 0.12f, area.yMax - 0.12f);
    }
}
