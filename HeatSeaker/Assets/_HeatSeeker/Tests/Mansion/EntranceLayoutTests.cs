using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>300通りの館で、玄関ホールの入ってきた扉、懐中電灯、スイッチが、いつも見えて使えるか確かめる。</summary>
    public sealed class EntranceLayoutTests
    {
        private const float SwitchHalfWidth = 0.05f;
        private const float DoorHalfWidth = 0.6f;

        [Test]
        public void スイッチが_扉とも窓とも重ならない()
        {
            Assert.That(Enumerable.Range(0, 300).All(seed =>
            {
                MansionPlan plan = MansionPlanner.Create(seed);
                Vector2 place = EntranceLayout.SwitchPoint(plan.Ground);
                bool isOnDoor = plan.Ground.Doors.Where(door => door.Touches(RoomKind.EntranceHall)).Any(door =>
                {
                    var center = new Vector2(door.Cell.x + door.BeyondCell.x + 1f, door.Cell.y + door.BeyondCell.y + 1f);
                    return IsNear(center * (RoomCatalog.CellSize / 2f), place);
                });
                bool isOnWindow = WindowPlanner.Create(plan).Ground.Windows.Any(window =>
                    IsNear(window.Center * RoomCatalog.CellSize, place));
                return !isOnDoor && !isOnWindow;
            }), Is.True);
        }

        [Test]
        public void 懐中電灯とスイッチの前に_家具が来ない()
        {
            Assert.That(Enumerable.Range(0, 300).All(seed =>
            {
                MansionPlan plan = MansionPlanner.Create(seed);
                Vector2 flashlight = EntranceLayout.FlashlightPoint(plan.Ground);
                Vector2 beforeSwitch = EntranceLayout.SwitchPoint(plan.Ground) + new Vector2(0f, -0.3f);
                return FurniturePlanner.Create(plan.Ground, WindowPlanner.Create(plan).Ground.Windows, seed)
                    .All(piece => !piece.Area.Contains(flashlight) && !piece.Area.Contains(beforeSwitch));
            }), Is.True);
        }

        [Test]
        public void 入ってきた扉と_窓が重ならない()
        {
            Assert.That(Enumerable.Range(0, 300).All(seed =>
            {
                MansionPlan plan = MansionPlanner.Create(seed);
                Vector2 door = EntranceLayout.FrontDoorPoint(plan.Ground);
                return WindowPlanner.Create(plan).Ground.Windows.All(window =>
                {
                    Vector2 center = window.Center * RoomCatalog.CellSize;
                    return Mathf.Abs(center.y - door.y) > 0.1f || Mathf.Abs(center.x - door.x) > 1.8f;
                });
            }), Is.True);
        }

        [Test]
        public void 入ってきた扉の前に_家具が来ない()
        {
            Assert.That(Enumerable.Range(0, 300).All(seed =>
            {
                MansionPlan plan = MansionPlanner.Create(seed);
                Vector2 door = EntranceLayout.FrontDoorPoint(plan.Ground);
                Vector2[] places = { door + new Vector2(-1.2f, 0.5f), door + new Vector2(0f, 0.5f), door + new Vector2(1.2f, 0.5f) };
                return FurniturePlanner.Create(plan.Ground, WindowPlanner.Create(plan).Ground.Windows, seed)
                    .All(piece => !places.Any(piece.Area.Contains));
            }), Is.True);
        }

        private static bool IsNear(Vector2 opening, Vector2 place) =>
            Mathf.Abs(opening.y - place.y) < 0.1f && Mathf.Abs(opening.x - place.x) < DoorHalfWidth + SwitchHalfWidth;
    }
}
