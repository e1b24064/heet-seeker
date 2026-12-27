using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>並べ終えた部屋に扉を付ける。逃げ込んだ部屋で詰まないよう、出口は2つ以上にする。</summary>
    internal sealed class DoorPlacer
    {
        private const int MinExits = 2;
        private const int FrozenDoors = 2;
        private const int MinBoardedDoors = 1;
        private const int MaxBoardedDoors = 3;
        // 同じ部屋の扉どうし、打ち付けた扉どうしが、並んで見えない距離（マス）
        private const int SameRoomSpacing = 2;
        private const int BoardedSpacing = 4;

        private readonly Random _random;
        private readonly IReadOnlyDictionary<RoomKind, RectInt> _rooms;
        private readonly HashSet<Vector2Int> _corridor;
        private readonly bool _isGround;
        private readonly List<Doorway> _doors = new List<Doorway>();

        public DoorPlacer(Random random, IReadOnlyDictionary<RoomKind, RectInt> rooms,
            IEnumerable<Vector2Int> corridor, bool isGround)
        {
            _random = random;
            _rooms = rooms;
            _corridor = new HashSet<Vector2Int>(corridor);
            _isGround = isGround;
        }

        /// <summary>出口を2つ作れない部屋があればfalse。</summary>
        public bool TryPlace(out List<Doorway> doors)
        {
            doors = _doors;
            foreach (RoomKind room in _rooms.Keys) ConnectToCorridor(room);
            ConnectNeighbours();
            if (!TryAddMissingExits()) return false;

            FreezeSome();
            BoardUpSome();
            return true;
        }

        private void ConnectToCorridor(RoomKind room)
        {
            List<Doorway> spots = FindCorridorSpots(room);
            if (RoomCatalog.IsStairs(room))
            {
                // 1階は手前の端から上り、2階は奥の端に出る
                IOrderedEnumerable<Doorway> fromFront = spots.OrderBy(spot => spot.Cell.y);
                _doors.Add((_isGround ? fromFront.First() : fromFront.Last()).As(DoorKind.Open));
                return;
            }

            DoorKind kind = room == RoomKind.EntranceHall ? DoorKind.Open
                : room == RoomKind.Garage ? DoorKind.Locked
                : DoorKind.Normal;
            // 部屋の角は、壁の厚みで扉が付けにくい
            List<Doorway> middle = spots.Count > 2 ? spots.GetRange(1, spots.Count - 2) : spots;
            _doors.Add(_random.Pick(middle).As(kind));
        }

        // 続けて並べた部屋はいつも、たまたま隣り合った部屋は出口が足りない時だけつなぐ
        private void ConnectNeighbours()
        {
            List<RoomKind> rooms = _rooms.Keys.Where(CanHaveExtraExits).ToList();
            for (int i = 0; i < rooms.Count; i++)
            {
                for (int j = i + 1; j < rooms.Count; j++)
                {
                    List<Doorway> spots = FindSpots(rooms[i], rooms[j], new HashSet<Vector2Int>(_rooms[rooms[j]].EachCell()));
                    if (spots.Count == 0) continue;

                    bool needsExit = CountExits(rooms[i]) < MinExits || CountExits(rooms[j]) < MinExits;
                    if (needsExit || RoomPlacer.AreGrouped(rooms[i], rooms[j])) _doors.Add(_random.Pick(spots));
                }
            }
        }

        private bool TryAddMissingExits()
        {
            foreach (RoomKind room in _rooms.Keys.Where(CanHaveExtraExits))
            {
                if (CountExits(room) >= MinExits) continue;

                Doorway first = _doors.First(door => door.Touches(room));
                List<Doorway> spots = FindCorridorSpots(room)
                    .Where(spot => Cells.Distance(spot.Cell, first.Cell) >= SameRoomSpacing).ToList();
                if (spots.Count == 0) return false;

                _doors.Add(spots.OrderByDescending(spot => Cells.Distance(spot.Cell, first.Cell)).First());
            }
            return true;
        }

        // 溶かさなくても全部の部屋へ行ける所だけを凍らせる。溶かすと、逃げ道が増える
        private void FreezeSome()
        {
            List<int> candidates = Enumerable.Range(0, _doors.Count)
                .Where(i => _doors[i].Kind == DoorKind.Normal).ToList();
            _random.Shuffle(candidates);

            int reachable = FloorPlan.FindReachable(_doors).Count;
            int frozen = 0;
            foreach (int i in candidates)
            {
                if (frozen == FrozenDoors) return;

                Doorway normal = _doors[i];
                _doors[i] = normal.As(DoorKind.Frozen);
                if (FloorPlan.FindReachable(_doors).Count == reachable) frozen++;
                else _doors[i] = normal;
            }
        }

        // 何もない壁に付ける。その先にも館が続いているように見える
        private void BoardUpSome()
        {
            var occupied = new HashSet<Vector2Int>(_corridor);
            foreach (RectInt area in _rooms.Values) occupied.UnionWith(area.EachCell());

            List<Doorway> spots = (from cell in _corridor
                                   from beyond in Cells.Neighbours(cell)
                                   where !occupied.Contains(beyond)
                                   select new Doorway(RoomKind.Corridor, RoomKind.None, cell, beyond, DoorKind.Boarded)).ToList();
            _random.Shuffle(spots);

            int count = _random.Next(MinBoardedDoors, MaxBoardedDoors + 1);
            var placed = new List<Doorway>();
            foreach (Doorway spot in spots)
            {
                if (placed.Count == count) break;
                if (placed.All(other => Cells.Distance(other.Cell, spot.Cell) >= BoardedSpacing)) placed.Add(spot);
            }
            _doors.AddRange(placed);
        }

        private List<Doorway> FindCorridorSpots(RoomKind room) => FindSpots(room, RoomKind.Corridor, _corridor);

        private List<Doorway> FindSpots(RoomKind room, RoomKind beyond, HashSet<Vector2Int> beyondCells) =>
            (from cell in _rooms[room].EachCell()
             from next in Cells.Neighbours(cell)
             where beyondCells.Contains(next)
             select new Doorway(room, beyond, cell, next, DoorKind.Normal)).ToList();

        private int CountExits(RoomKind room) => _doors.Count(door => door.Touches(room));

        private static bool CanHaveExtraExits(RoomKind room) => room != RoomKind.Garage && !RoomCatalog.IsStairs(room);
    }
}
