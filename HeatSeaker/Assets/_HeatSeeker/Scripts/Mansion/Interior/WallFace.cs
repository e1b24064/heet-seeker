using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>部屋の内側から見える、1マス分の壁の面。</summary>
    public readonly struct WallFace
    {
        /// <summary>壁の手前の場所。</summary>
        public readonly RoomKind Space;
        public readonly Vector2Int Cell;
        /// <summary>マスから壁への向き。</summary>
        public readonly Vector2Int Toward;
        /// <summary>壁に開いている扉。なければnull</summary>
        public readonly DoorKind? Opening;
        /// <summary>左右の端が、部屋の外へ張り出した角か。falseなら、隣の面へ続くか、くぼんだ角</summary>
        public readonly bool IsLeftOuterCorner, IsRightOuterCorner;
        /// <summary>左右に、同じ向きの面が続くか。</summary>
        public readonly bool ContinuesLeft, ContinuesRight;

        /// <summary>壁に向かって、右の向き。</summary>
        public Vector2Int Right => RightOf(Toward);

        private WallFace(FloorPlan plan, RoomKind space, Vector2Int cell, Vector2Int toward, DoorKind? opening)
        {
            Space = space;
            Cell = cell;
            Toward = toward;
            Opening = opening;
            Vector2Int right = RightOf(toward);
            ContinuesLeft = IsFace(plan, space, cell - right, toward);
            ContinuesRight = IsFace(plan, space, cell + right, toward);
            IsLeftOuterCorner = !ContinuesLeft && plan.SpaceAt(cell - right) == space;
            IsRightOuterCorner = !ContinuesRight && plan.SpaceAt(cell + right) == space;
        }

        /// <summary>1つの階の、全部の壁の面。1枚の壁の表と裏は、別の面になる。</summary>
        public static List<WallFace> Find(FloorPlan plan)
        {
            // 打ち付けた扉の後ろには、壁がある
            Dictionary<GridEdge, DoorKind> openings = plan.Doors.Where(door => door.Kind != DoorKind.Boarded)
                .ToDictionary(door => GridEdge.Between(door.Cell, door.BeyondCell), door => door.Kind);
            var faces = new List<WallFace>();
            foreach (Vector2Int cell in plan.Cells)
            {
                RoomKind space = plan.SpaceAt(cell);
                foreach (Vector2Int next in Cells.Neighbours(cell))
                {
                    if (!IsFace(plan, space, cell, next - cell)) continue;
                    bool isOpen = openings.TryGetValue(GridEdge.Between(cell, next), out DoorKind kind);
                    faces.Add(new WallFace(plan, space, cell, next - cell, isOpen ? kind : (DoorKind?)null));
                }
            }
            return faces;
        }

        private static bool IsFace(FloorPlan plan, RoomKind space, Vector2Int cell, Vector2Int toward) =>
            plan.SpaceAt(cell) == space && plan.SpaceAt(cell + toward) != space;

        private static Vector2Int RightOf(Vector2Int toward) => new Vector2Int(toward.y, -toward.x);
    }
}
