using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 扉の開き方を決める。廊下へは開かず、開いた扉がほかの出入り口や暖炉の前を塞がないようにする。
    /// </summary>
    internal static class DoorSwingPlanner
    {
        private const float NormalAngle = 95f;
        // 壁に付くまで開く。壁際に家具を置けなくなるので、ほかに開き方がない時と、除雪車の周りを逃げ回るガレージだけにする
        private const float WideAngle = 170f;
        // 塞いではいけない、出入り口の前の奥行き（m）
        private const float PassageDepth = 0.9f;
        private const float FireplaceWidth = 2.4f;
        private const float FireplaceDepth = 1.5f;
        // 板と板の間を、人が通れる幅（m）
        private const float BodyWidth = 0.8f;
        // ほかの扉の開き方が決まってから、選び直す回数
        private const int Passes = 3;

        public static List<DoorSwing> Plan(FloorPlan floor)
        {
            List<Doorway> doors = floor.Doors.Where(HasLeaf).ToList();
            var chosen = new DoorSwing?[doors.Count];
            for (int pass = 0; pass < Passes; pass++)
            {
                for (int i = 0; i < doors.Count; i++)
                {
                    chosen[i] = null;
                    chosen[i] = Candidates(doors[i]).OrderBy(swing => Cost(floor, swing, chosen)).First();
                }
            }
            return chosen.Select(swing => swing.Value).ToList();
        }

        /// <summary>出入り口の前の、人が通る所。</summary>
        public static Rect PassageOf(Doorway door, RoomKind room) =>
            InFrontOf(DoorSwing.CenterOf(door), DoorSwing.InwardOf(door, room), DoorOpening.Width, PassageDepth);

        private static bool HasLeaf(Doorway door) =>
            door.Kind == DoorKind.Normal || door.Kind == DoorKind.Frozen || door.Kind == DoorKind.Locked;

        private static IEnumerable<DoorSwing> Candidates(Doorway door)
        {
            foreach (RoomKind room in new[] { door.Room, door.Beyond })
            {
                if (room == RoomKind.Corridor) continue;
                foreach (bool isMirrored in new[] { false, true })
                {
                    yield return new DoorSwing(door, room, isMirrored, NormalAngle);
                    yield return new DoorSwing(door, room, isMirrored, WideAngle);
                }
            }
        }

        private static float Cost(FloorPlan floor, DoorSwing swing, IEnumerable<DoorSwing?> others)
        {
            Rect leaf = swing.OpenLeaf;
            // 隅の扉は、横の壁に当たるので広くは開けない
            float cost = swing.Angle < WideAngle ? 0f
                : !IsInside(floor.Rooms[swing.Into], leaf) ? 100f
                : swing.Into == RoomKind.Garage ? -5f : 4f;
            foreach (Doorway door in floor.Doors)
            {
                if (door.Touches(swing.Into) && !IsSame(door, swing.Door) && leaf.Overlaps(PassageOf(door, swing.Into))) cost += 10f;
            }
            foreach (DoorSwing? other in others)
            {
                if (other == null || other.Value.Into != swing.Into) continue;

                Rect otherLeaf = other.Value.OpenLeaf;
                if (leaf.Overlaps(otherLeaf)) cost += 10f;
                // 2枚の板で囲まれて、部屋の隅から出られなくなるのを防ぐ
                else if (Inflate(leaf, BodyWidth).Overlaps(otherLeaf)) cost += 5f;
            }
            if (RoomCatalog.HasFireplace(swing.Into))
            {
                OuterWall wall = OuterWall.Find(floor, swing.Into);
                if (leaf.Overlaps(InFrontOf(wall.Center * RoomCatalog.CellSize, wall.Inward, FireplaceWidth, FireplaceDepth))) cost += 5f;
            }
            // 迷ったら、開いた扉が隅の壁に寄る方にする。部屋の真ん中に立たない
            return cost + DistanceToCorner(floor.Rooms[swing.Into], swing) * 0.1f;
        }

        private static Rect Inflate(Rect area, float amount) => Rect.MinMaxRect(
            area.xMin - amount, area.yMin - amount, area.xMax + amount, area.yMax + amount);

        private static bool IsInside(RectInt room, Rect leaf)
        {
            const float Cell = RoomCatalog.CellSize;
            const float Wall = 0.1f;
            return leaf.xMin >= room.xMin * Cell - Wall && leaf.xMax <= room.xMax * Cell + Wall
                && leaf.yMin >= room.yMin * Cell - Wall && leaf.yMax <= room.yMax * Cell + Wall;
        }

        private static bool IsSame(Doorway a, Doorway b) => a.Cell == b.Cell && a.BeyondCell == b.BeyondCell;

        private static float DistanceToCorner(RectInt room, DoorSwing swing)
        {
            Vector2 hinge = swing.Hinge;
            const float Cell = RoomCatalog.CellSize;
            if (swing.Along.x > 0.5f) return hinge.x - room.xMin * Cell;
            if (swing.Along.x < -0.5f) return room.xMax * Cell - hinge.x;
            return swing.Along.y > 0f ? hinge.y - room.yMin * Cell : room.yMax * Cell - hinge.y;
        }

        private static Rect InFrontOf(Vector2 wallPoint, Vector2 inward, float width, float depth)
        {
            Vector2 center = wallPoint + inward * (depth / 2f);
            Vector2 size = Mathf.Abs(inward.x) > 0.5f ? new Vector2(depth, width) : new Vector2(width, depth);
            return new Rect(center - size / 2f, size);
        }
    }
}
