using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>玄関ホールの、導入に使う物の場所。単位はm。どの間取りでも、同じ所にある。</summary>
    public static class EntranceLayout
    {
        // 入ってすぐ、下を向かなくても見える所
        private const float FlashlightFromWall = 3.9f;
        private const float FlashlightAside = 0.42f;
        /// <summary>玄関の扉の、枠まで入れた幅の半分。</summary>
        public const float FrontDoorHalfWidth = 1.27f;
        private const float WindowHalfWidth = 0.6f;

        /// <summary>入ってきた玄関の扉がある、壁の場所。Playerは、この扉を背にして始まる。</summary>
        public static Vector2 FrontDoorPoint(FloorPlan ground) =>
            new Vector2(ground.StartCell.x + 0.5f, ground.StartCell.y) * RoomCatalog.CellSize;

        /// <summary>そこに窓を付けると、玄関の扉と重なるか。</summary>
        public static bool HitsFrontDoor(FloorPlan ground, in PlacedWindow window)
        {
            if (window.Space != RoomKind.EntranceHall) return false;

            Vector2 offset = window.Center * RoomCatalog.CellSize - FrontDoorPoint(ground);
            return Mathf.Abs(offset.y) < 0.1f && Mathf.Abs(offset.x) < FrontDoorHalfWidth + WindowHalfWidth;
        }

        /// <summary>壊れた懐中電灯が落ちている、床の場所。</summary>
        public static Vector2 FlashlightPoint(FloorPlan ground)
        {
            return FrontDoorPoint(ground) + new Vector2(FlashlightAside, FlashlightFromWall);
        }

        /// <summary>
        /// 電気のスイッチを付ける壁の場所。廊下へ出る所のすぐ右で、歩いて行く時に正面に見える。
        /// マスの境目なので、隣に扉や窓が来ても重ならない。
        /// </summary>
        public static Vector2 SwitchPoint(FloorPlan ground) =>
            new Vector2(ground.StartCell.x + 1f, ground.Rooms[RoomKind.EntranceHall].yMax) * RoomCatalog.CellSize;
    }
}
