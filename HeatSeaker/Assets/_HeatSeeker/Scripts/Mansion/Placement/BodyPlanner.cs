using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// ヴォスの遺体を、どの部屋の床に倒しておくか決める。家具と扉を避け、部屋の中を行き来できる所を選ぶ。
    /// 部屋だけから選ぶので、廊下と階段には置かれない。
    /// </summary>
    public static class BodyPlanner
    {
        /// <summary>足を奥へ向けた時の、幅（x）と長さ（y）。単位はm。</summary>
        public static readonly Vector2 Size = new Vector2(1.35f, 2f);

        private const int Attempts = 60;

        /// <summary>1つの階の、間取りと、もう置いてある物。</summary>
        public readonly struct Floor
        {
            public readonly FloorPlan Plan;
            public readonly IReadOnlyCollection<PlacedWindow> Windows;
            public readonly IReadOnlyCollection<PlacedFurniture> Furniture;

            public Floor(FloorPlan plan, IReadOnlyCollection<PlacedWindow> windows, IReadOnlyCollection<PlacedFurniture> furniture)
            {
                Plan = plan;
                Windows = windows;
                Furniture = furniture;
            }
        }

        /// <returns>どの部屋にも収まらなければnull</returns>
        public static PlacedBody Create(int seed, Floor ground, Floor upper)
        {
            var random = new Random(seed);
            List<KeyValuePair<Floor, RoomKind>> places = PlacesIn(ground).Concat(PlacesIn(upper)).ToList();
            random.Shuffle(places);

            foreach (KeyValuePair<Floor, RoomKind> place in places)
            {
                PlacedBody body = TryLay(place.Key, place.Value, place.Key.Plan == upper.Plan, random);
                if (body != null) return body;
            }
            return null;
        }

        private static IEnumerable<KeyValuePair<Floor, RoomKind>> PlacesIn(Floor floor) =>
            floor.Plan.Rooms.Keys.Where(CanHold).Select(room => new KeyValuePair<Floor, RoomKind>(floor, room));

        // 始まってすぐに見つかると、探す楽しみがなくなる。ガレージは、除雪車の周りを逃げ回る場所を空ける
        private static bool CanHold(RoomKind room) =>
            !RoomCatalog.IsStairs(room) && room != RoomKind.EntranceHall && room != RoomKind.Garage;

        private static PlacedBody TryLay(Floor floor, RoomKind room, bool isUpper, Random random)
        {
            var space = new RoomSpace(floor.Plan, room, floor.Windows);
            List<Rect> furniture = floor.Furniture.Where(piece => piece.Room == room).Select(piece => piece.Area).ToList();
            for (int attempt = 0; attempt < Attempts; attempt++)
            {
                float angle = random.Next(4) * 90f;
                Vector2 size = angle == 90f || angle == 270f ? new Vector2(Size.y, Size.x) : Size;
                Rect bounds = space.Bounds;
                if (size.x > bounds.width || size.y > bounds.height) continue;

                var area = new Rect(bounds.xMin + (float)random.NextDouble() * (bounds.width - size.x),
                    bounds.yMin + (float)random.NextDouble() * (bounds.height - size.y), size.x, size.y);
                if (space.ClearAreas.Any(area.Overlaps) || furniture.Any(area.Overlaps)) continue;
                if (!WalkCheck.AreConnected(bounds, furniture.Concat(space.OpenDoors).Append(area).ToList(), space.Entries)) continue;

                return new PlacedBody(room, isUpper, area, angle);
            }
            return null;
        }
    }
}
