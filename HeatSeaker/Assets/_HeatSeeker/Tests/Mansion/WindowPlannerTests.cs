using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>500通りの館で、窓と寒い場所の決まりが守られているか確かめる。</summary>
    public sealed class WindowPlannerTests
    {
        private const int PlanCount = 500;

        private static MansionPlan[] _mansions;
        private static WindowPlan[] _plans;

        [SetUp]
        public void SetUp()
        {
            if (_plans != null) return;
            _mansions = Enumerable.Range(0, PlanCount).Select(MansionPlanner.Create).ToArray();
            _plans = _mansions.Select(WindowPlanner.Create).ToArray();
        }

        [Test]
        public void 窓の外には部屋も廊下もない()
        {
            Assert.That(Floors().All(floor => floor.Windows.Windows.All(window =>
                floor.Plan.SpaceAt(window.Outside) == RoomKind.None && floor.Plan.SpaceAt(window.Cell) == window.Space)), Is.True);
        }

        [Test]
        public void サンルームと廊下には_いつも窓がある()
        {
            Assert.That(_plans.All(plan => plan.Ground.Windows.Concat(plan.Upper.Windows).Any(window => window.Space == RoomKind.SunRoom)), Is.True);
            Assert.That(_plans.All(plan => plan.Ground.Windows.Concat(plan.Upper.Windows).Any(window => window.Space == RoomKind.Corridor)), Is.True);
        }

        [Test]
        public void 同じ壁に窓が2つ付かず_扉とも重ならない()
        {
            Assert.That(Floors().All(floor =>
            {
                List<GridEdge> edges = floor.Windows.Windows.Select(window => window.Edge)
                    .Concat(floor.Plan.Doors.Select(door => GridEdge.Between(door.Cell, door.BeyondCell))).ToList();
                return edges.Distinct().Count() == edges.Count;
            }), Is.True);
        }

        [Test]
        public void 寒い部屋と寒い廊下が1つずつある()
        {
            Assert.That(_plans.All(plan => new[] { plan.Ground, plan.Upper }.Count(floor => floor.ColdRoom != RoomKind.None) == 1
                && new[] { plan.Ground, plan.Upper }.Count(floor => floor.ColdCorridor != null) == 1), Is.True);
        }

        [Test]
        public void 割れた窓は寒い場所だけにあり_必ず1つはある()
        {
            Assert.That(Floors().All(floor =>
            {
                List<PlacedWindow> broken = floor.Windows.Windows.Where(window => window.IsBroken).ToList();
                bool isRoomBroken = broken.Any(window => window.Space == floor.Windows.ColdRoom);
                bool isCorridorBroken = broken.Any(window => window.Space == RoomKind.Corridor);
                return broken.All(window => window.Space == floor.Windows.ColdRoom || window.Space == RoomKind.Corridor)
                    && isRoomBroken == (floor.Windows.ColdRoom != RoomKind.None)
                    && isCorridorBroken == (floor.Windows.ColdCorridor != null);
            }), Is.True);
        }

        [Test]
        public void 寒い廊下は割れた窓を含み_廊下からはみ出さない()
        {
            Assert.That(Floors().Where(floor => floor.Windows.ColdCorridor != null).All(floor =>
            {
                RectInt area = floor.Windows.ColdCorridor.Value;
                return area.height >= 4 && floor.Windows.Windows.Any(window => window.IsBroken && area.Contains(window.Cell))
                    && Enumerable.Range(area.yMin, area.height)
                        .All(y => floor.Plan.SpaceAt(new Vector2Int(area.xMin, y)) == RoomKind.Corridor);
            }), Is.True);
        }

        [Test]
        public void サンルームにはいつも大きい窓がある()
        {
            Assert.That(_plans.All(plan => plan.Ground.Windows.Count(window => window.IsTall) >= 3), Is.True);
        }

        [Test]
        public void 同じシード値なら同じ窓になる()
        {
            Assert.That(WindowPlanner.Create(_mansions[7]).Ground.Windows.SequenceEqual(_plans[7].Ground.Windows), Is.True);
        }

        private static IEnumerable<Floor> Floors()
        {
            for (int i = 0; i < PlanCount; i++)
            {
                yield return new Floor(_mansions[i].Ground, _plans[i].Ground);
                yield return new Floor(_mansions[i].Upper, _plans[i].Upper);
            }
        }

        private readonly struct Floor
        {
            public readonly FloorPlan Plan;
            public readonly FloorWindows Windows;

            public Floor(FloorPlan plan, FloorWindows windows)
            {
                Plan = plan;
                Windows = windows;
            }
        }
    }
}
