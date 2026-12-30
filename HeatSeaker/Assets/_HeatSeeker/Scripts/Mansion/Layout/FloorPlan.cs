using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>1つの階の間取り。</summary>
    public sealed class FloorPlan
    {
        private readonly Dictionary<Vector2Int, RoomKind> _spaces = new Dictionary<Vector2Int, RoomKind>();

        public IReadOnlyDictionary<RoomKind, RectInt> Rooms { get; }
        public IReadOnlyList<Vector2Int> Corridor { get; }
        public IReadOnlyList<Doorway> Doors { get; }
        /// <summary>開け閉めする扉の、開き方。</summary>
        public IReadOnlyList<DoorSwing> Swings { get; }

        public FloorPlan(IReadOnlyDictionary<RoomKind, RectInt> rooms, IReadOnlyList<Vector2Int> corridor,
            IReadOnlyList<Doorway> doors)
        {
            Rooms = rooms;
            Corridor = corridor;
            Doors = doors;

            foreach (Vector2Int cell in corridor) _spaces[cell] = RoomKind.Corridor;
            foreach (KeyValuePair<RoomKind, RectInt> room in rooms)
                foreach (Vector2Int cell in room.Value.EachCell()) _spaces[cell] = room.Key;
            Swings = DoorSwingPlanner.Plan(this);
        }

        /// <summary>床のある全部のマス。</summary>
        public IEnumerable<Vector2Int> Cells => _spaces.Keys;

        /// <summary>Playerが始まるマス。玄関ホールの、入口の前。1階だけにある。</summary>
        public Vector2Int StartCell => new Vector2Int(0, Rooms[RoomKind.EntranceHall].yMin);

        /// <summary>そのマスがどの場所か。館の外ならNone。</summary>
        public RoomKind SpaceAt(Vector2Int cell) =>
            _spaces.TryGetValue(cell, out RoomKind space) ? space : RoomKind.None;

        /// <summary>その部屋から出られる扉の数。溶かせば開く扉も数える。</summary>
        public int CountExits(RoomKind room) => Doors.Count(door => door.Touches(room) && door.Kind != DoorKind.Boarded);

        /// <summary>何も溶かさず、鍵も使わずに、廊下から行ける場所。</summary>
        public static HashSet<RoomKind> FindReachable(IReadOnlyCollection<Doorway> doors)
        {
            var reached = new HashSet<RoomKind> { RoomKind.Corridor };
            var waiting = new Queue<RoomKind>(reached);
            while (waiting.Count > 0)
            {
                RoomKind here = waiting.Dequeue();
                foreach (Doorway door in doors)
                {
                    if (!door.Touches(here) || (door.Kind != DoorKind.Open && door.Kind != DoorKind.Normal)) continue;

                    RoomKind next = door.Room == here ? door.Beyond : door.Room;
                    if (reached.Add(next)) waiting.Enqueue(next);
                }
            }
            return reached;
        }
    }
}
