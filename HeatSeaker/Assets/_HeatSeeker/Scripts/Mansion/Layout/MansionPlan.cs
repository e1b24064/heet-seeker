using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>館全体の間取り。1階と2階は、同じ位置にある2つの階段でつながる。</summary>
    public sealed class MansionPlan
    {
        public int Seed { get; }
        public FloorPlan Ground { get; }
        public FloorPlan Upper { get; }

        public MansionPlan(int seed, FloorPlan ground, FloorPlan upper)
        {
            Seed = seed;
            Ground = ground;
            Upper = upper;
        }

        /// <summary>その場所がどの部屋か。</summary>
        /// <param name="position">館の中での場所（m）</param>
        /// <param name="floor">1階なら1、2階なら2</param>
        public RoomKind FindRoom(Vector3 position, out int floor)
        {
            bool isUpper = position.y > RoomCatalog.FloorHeight / 2f;
            floor = isUpper ? 2 : 1;
            var cell = new Vector2Int(Mathf.FloorToInt(position.x / RoomCatalog.CellSize),
                Mathf.FloorToInt(position.z / RoomCatalog.CellSize));
            return (isUpper ? Upper : Ground).SpaceAt(cell);
        }
    }
}
