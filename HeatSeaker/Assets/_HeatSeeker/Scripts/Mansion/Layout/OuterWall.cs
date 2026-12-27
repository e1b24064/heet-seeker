using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>部屋の、廊下と反対側の壁。どの間取りでも扉が付かないので、暖炉やシャッターを付けられる。</summary>
    public readonly struct OuterWall
    {
        /// <summary>壁の真ん中の場所。マスで数える。</summary>
        public readonly Vector2 Center;
        /// <summary>部屋の左の壁か。falseなら右。</summary>
        public readonly bool IsOnLeft;

        /// <summary>部屋の内側の向き。</summary>
        public Vector2 Inward => IsOnLeft ? Vector2.right : Vector2.left;

        private OuterWall(Vector2 center, bool isOnLeft)
        {
            Center = center;
            IsOnLeft = isOnLeft;
        }

        public static OuterWall Find(FloorPlan floor, RoomKind room)
        {
            RectInt area = floor.Rooms[room];
            bool isCorridorOnRight = floor.Corridor.Any(cell =>
                cell.x == area.xMax && cell.y >= area.yMin && cell.y < area.yMax);
            float y = area.yMin + area.height / 2f;
            return new OuterWall(new Vector2(isCorridorOnRight ? area.xMin : area.xMax, y), isCorridorOnRight);
        }
    }
}
