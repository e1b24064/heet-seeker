using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>扉の開き方。どちらの部屋へ、どちらの端を軸にして開くか。単位はm。</summary>
    public readonly struct DoorSwing
    {
        private const float DoorWidth = DoorOpening.Width;
        // ノブの出っ張りまで含めた、板の厚みの半分
        private const float LeafHalfDepth = 0.1f;

        public readonly Doorway Door;
        /// <summary>開いた扉の板が入る部屋。</summary>
        public readonly RoomKind Into;
        /// <summary>出入り口の真ん中の場所。</summary>
        public readonly Vector2 Center;
        /// <summary>開く向き。</summary>
        public readonly Vector2 Inward;
        /// <summary>閉まっている時の、蝶番からノブへの向き。</summary>
        public readonly Vector2 Along;
        /// <summary>開ききった時の角度（度）。</summary>
        public readonly float Angle;

        /// <param name="isMirrored">部屋の中から見て、蝶番を反対の端に付けるか</param>
        public DoorSwing(Doorway door, RoomKind into, bool isMirrored, float angle)
        {
            Door = door;
            Into = into;
            Center = CenterOf(door);
            Inward = InwardOf(door, into);
            Along = new Vector2(-Inward.y, Inward.x) * (isMirrored ? -1f : 1f);
            Angle = angle;
        }

        /// <summary>蝶番の場所。</summary>
        public Vector2 Hinge => Center - Along * (DoorWidth / 2f);

        /// <summary>開ききった板がある範囲。</summary>
        public Rect OpenLeaf
        {
            get
            {
                float radians = Angle * Mathf.Deg2Rad;
                Vector2 direction = Along * Mathf.Cos(radians) + Inward * Mathf.Sin(radians);
                return Around(Hinge, Hinge + direction * DoorWidth, LeafHalfDepth);
            }
        }

        /// <summary>開ききるまでに、板が通る範囲。</summary>
        public Rect Swept
        {
            get
            {
                Vector2 behind = Angle > 90f ? Along * (DoorWidth * Mathf.Cos(Angle * Mathf.Deg2Rad)) : Vector2.zero;
                return Around(Hinge + behind, Hinge + (Along + Inward) * DoorWidth, 0.05f);
            }
        }

        /// <summary>出入り口の真ん中の場所。</summary>
        // 2マスの真ん中が、扉の場所になる
        public static Vector2 CenterOf(Doorway door) =>
            new Vector2(door.Cell.x + door.BeyondCell.x + 1f, door.Cell.y + door.BeyondCell.y + 1f) * (RoomCatalog.CellSize / 2f);

        /// <summary>出入り口から、その部屋の内側へ向かう向き。</summary>
        public static Vector2 InwardOf(Doorway door, RoomKind room)
        {
            Vector2Int toRoom = door.Cell - door.BeyondCell;
            return new Vector2(toRoom.x, toRoom.y) * (door.Room == room ? 1f : -1f);
        }

        private static Rect Around(Vector2 a, Vector2 b, float margin) => Rect.MinMaxRect(
            Mathf.Min(a.x, b.x) - margin, Mathf.Min(a.y, b.y) - margin,
            Mathf.Max(a.x, b.x) + margin, Mathf.Max(a.y, b.y) + margin);
    }
}
