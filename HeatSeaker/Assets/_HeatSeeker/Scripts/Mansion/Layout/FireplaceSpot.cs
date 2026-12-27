using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>暖炉を置く所。廊下と反対側の壁は、どの間取りでも扉が付かないので、その真ん中にする。</summary>
    public readonly struct FireplaceSpot
    {
        /// <summary>壁の上の場所。マスで数える。</summary>
        public readonly Vector2 Position;
        /// <summary>左の壁にあるか。</summary>
        public readonly bool IsOnLeftWall;

        private FireplaceSpot(Vector2 position, bool isOnLeftWall)
        {
            Position = position;
            IsOnLeftWall = isOnLeftWall;
        }

        public static FireplaceSpot Find(FloorPlan floor, RoomKind room)
        {
            RectInt area = floor.Rooms[room];
            bool isCorridorOnRight = floor.Corridor.Any(cell =>
                cell.x == area.xMax && cell.y >= area.yMin && cell.y < area.yMax);
            float y = area.yMin + area.height / 2f;
            return new FireplaceSpot(new Vector2(isCorridorOnRight ? area.xMin : area.xMax, y), isCorridorOnRight);
        }
    }
}
