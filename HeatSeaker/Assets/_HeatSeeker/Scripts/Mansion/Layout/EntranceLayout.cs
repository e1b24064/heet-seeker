using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>玄関ホールの、導入に使う物の場所。単位はm。どの間取りでも、同じ所にある。</summary>
    public static class EntranceLayout
    {
        // 入ってすぐ、下を向かなくても見える所
        private const float FlashlightFromWall = 3.9f;
        private const float FlashlightAside = 0.42f;

        /// <summary>壊れた懐中電灯が落ちている、床の場所。</summary>
        public static Vector2 FlashlightPoint(FloorPlan ground)
        {
            Vector2 entrance = new Vector2(ground.StartCell.x + 0.5f, ground.StartCell.y) * RoomCatalog.CellSize;
            return entrance + new Vector2(FlashlightAside, FlashlightFromWall);
        }

        /// <summary>
        /// 電気のスイッチを付ける壁の場所。廊下へ出る所のすぐ右で、歩いて行く時に正面に見える。
        /// マスの境目なので、隣に扉や窓が来ても重ならない。
        /// </summary>
        public static Vector2 SwitchPoint(FloorPlan ground) =>
            new Vector2(ground.StartCell.x + 1f, ground.Rooms[RoomKind.EntranceHall].yMax) * RoomCatalog.CellSize;
    }
}
