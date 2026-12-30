using System;
using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>300通りの館で、ヴォスの遺体の置き場所を確かめる。</summary>
    public sealed class BodyPlannerTests
    {
        private static bool All(Func<MansionPlan, List<PlacedFurniture>, PlacedBody, bool> isRight) => Enumerable.Range(0, 300).All(seed =>
        {
            MansionPlan plan = MansionPlanner.Create(seed);
            WindowPlan windows = WindowPlanner.Create(plan);
            List<PlacedFurniture> ground = FurniturePlanner.Create(plan.Ground, windows.Ground.Windows, seed);
            List<PlacedFurniture> upper = FurniturePlanner.Create(plan.Upper, windows.Upper.Windows, seed);
            PlacedBody body = BodyPlanner.Create(seed, new BodyPlanner.Floor(plan.Ground, windows.Ground.Windows, ground),
                new BodyPlanner.Floor(plan.Upper, windows.Upper.Windows, upper));
            return isRight(plan, body != null && body.IsUpper ? upper : ground, body);
        });

        [Test]
        public void どの館にも_必ず1体ある() => Assert.That(All((plan, furniture, body) => body != null), Is.True);

        [Test]
        public void 廊下と階段と玄関ホールには_倒れていない() => Assert.That(All((plan, furniture, body) =>
        {
            FloorPlan floor = body.IsUpper ? plan.Upper : plan.Ground;
            var corners = new[] { body.Area.min, body.Area.max };
            return corners.All(corner => floor.SpaceAt(new UnityEngine.Vector2Int(
                    UnityEngine.Mathf.FloorToInt(corner.x / RoomCatalog.CellSize), UnityEngine.Mathf.FloorToInt(corner.y / RoomCatalog.CellSize))) == body.Room)
                && body.Room != RoomKind.Corridor && body.Room != RoomKind.EntranceHall && !RoomCatalog.IsStairs(body.Room);
        }), Is.True);

        [Test]
        public void 家具と重ならない() => Assert.That(All((plan, furniture, body) =>
            furniture.Where(piece => piece.Room == body.Room).All(piece => !piece.Area.Overlaps(body.Area))), Is.True);
    }
}
