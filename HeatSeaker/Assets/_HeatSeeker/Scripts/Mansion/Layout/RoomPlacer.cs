using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>廊下を通し、その左右に部屋を並べる。</summary>
    internal sealed class RoomPlacer
    {
        private const int MinHalfLength = 5;
        private const int MaxCorridorLength = 26;
        // 片側に固まると、廊下の半分に何もなくなる
        private const int MinUpperRows = 3;

        // 続けて並べる部屋の組。間に扉が付き、廊下に出ずに通り抜けられる
        private static readonly RoomKind[][] GroundGroups =
        {
            new[] { RoomKind.DiningRoom, RoomKind.Kitchen, RoomKind.StorageRoom },
            new[] { RoomKind.DrawingRoom, RoomKind.SmokingRoom },
            new[] { RoomKind.SunRoom },
        };
        private static readonly RoomKind[][] UpperGroups =
        {
            new[] { RoomKind.MasterBedroom, RoomKind.Bathroom, RoomKind.DressingRoom },
            new[] { RoomKind.Study, RoomKind.Library },
            new[] { RoomKind.TrophyRoom },
            new[] { RoomKind.GuestRoom },
        };
        private static readonly int[] Bends = { -3, -2, 2, 3 };

        private readonly Random _random;
        private readonly HashSet<Vector2Int> _occupied = new HashSet<Vector2Int>();
        private Dictionary<RoomKind, RectInt> _rooms;

        public RoomPlacer(Random random) => _random = random;

        /// <summary>続けて並べる組に入っている2部屋か。</summary>
        public static bool AreGrouped(RoomKind a, RoomKind b) =>
            GroundGroups.Concat(UpperGroups).Any(group => group.Contains(a) && group.Contains(b));

        /// <summary>1階を並べる。階段は手前と奥に1つずつ、ガレージは必ず奥。収まらなければfalse。</summary>
        public bool TryPlaceGround(out CorridorShape corridor, out Dictionary<RoomKind, RectInt> rooms)
        {
            List<RoomKind>[] rows = Distribute(GroundGroups);
            int garageRow = PickRow(isBack: true);
            int backStairsRow = PickRow(isBack: true);
            rows[garageRow].Add(RoomKind.Garage);
            rows[PickRow(isBack: false)].Insert(0, RoomKind.FrontStairs);
            // ガレージと同じ側なら、階段が手前。両方を奥の端に置くことはできない
            rows[backStairsRow].Insert(backStairsRow == garageRow ? 0 : rows[backStairsRow].Count, RoomKind.BackStairs);

            int front = Math.Max(TotalLength(rows[0]), TotalLength(rows[1]));
            int back = Math.Max(TotalLength(rows[2]), TotalLength(rows[3]));
            corridor = new CorridorShape(front, back, _random.Pick(Bends));
            Begin(corridor, new Dictionary<RoomKind, RectInt>());
            rooms = _rooms;

            if (rows.Any(row => row.Count == 0) || Math.Min(front, back) < MinHalfLength
                || front + back > MaxCorridorLength) return false;

            // 始まりの広間は、廊下の手前の端にまたがる
            int width = RoomCatalog.DepthOf(RoomKind.EntranceHall);
            int length = RoomCatalog.LengthOf(RoomKind.EntranceHall);
            if (!TryAdd(RoomKind.EntranceHall, new RectInt(-width / 2, -length, width, length))) return false;

            for (int row = 0; row < rows.Length; row++)
            {
                // 奥の階段だけは廊下の端に寄せる。2つの階段が離れているほど、回って逃げやすい
                int slack = corridor.LengthOf(row) - TotalLength(rows[row]);
                int offset = 0;
                foreach (RoomKind room in rows[row])
                {
                    if (room == RoomKind.BackStairs && row != garageRow) offset += slack;
                    if (!TryAdd(room, corridor.PlaceIn(row, offset, room))) return false;
                    offset += RoomCatalog.LengthOf(room);
                }
            }
            return true;
        }

        /// <summary>1階と同じ廊下と階段の周りに、2階の部屋を並べる。収まらなければfalse。</summary>
        public bool TryPlaceUpper(CorridorShape corridor, IReadOnlyDictionary<RoomKind, RectInt> ground,
            out Dictionary<RoomKind, RectInt> rooms)
        {
            Begin(corridor, ground.Where(room => RoomCatalog.IsStairs(room.Key))
                .ToDictionary(room => room.Key, room => room.Value));
            rooms = _rooms;

            List<RoomKind>[] rows = Distribute(UpperGroups);
            if (rows.Count(row => row.Count > 0) < MinUpperRows) return false;

            for (int row = 0; row < rows.Length; row++)
                if (!TryPlaceRow(corridor, row, rows[row])) return false;
            return true;
        }

        // 列のどこかに、すき間なく並べて置く
        private bool TryPlaceRow(CorridorShape corridor, int row, List<RoomKind> kinds)
        {
            if (kinds.Count == 0) return true;

            int slack = corridor.LengthOf(row) - TotalLength(kinds);
            if (slack < 0) return false;

            List<int> starts = Enumerable.Range(0, slack + 1).ToList();
            _random.Shuffle(starts);
            foreach (int start in starts)
            {
                var areas = new List<RectInt>();
                int offset = start;
                foreach (RoomKind kind in kinds)
                {
                    areas.Add(corridor.PlaceIn(row, offset, kind));
                    offset += RoomCatalog.LengthOf(kind);
                }
                if (!areas.All(IsFree)) continue;

                for (int i = 0; i < kinds.Count; i++) TryAdd(kinds[i], areas[i]);
                return true;
            }
            return false;
        }

        private List<RoomKind>[] Distribute(RoomKind[][] groups)
        {
            var rows = new List<RoomKind>[CorridorShape.RowCount];
            for (int row = 0; row < rows.Length; row++) rows[row] = new List<RoomKind>();

            RoomKind[][] order = groups.Select(group => group.ToArray()).ToArray();
            _random.Shuffle(order);
            foreach (RoomKind[] group in order)
            {
                _random.Shuffle(group);
                rows[_random.Next(rows.Length)].AddRange(group);
            }
            return rows;
        }

        private int PickRow(bool isBack) => _random.Next(2) + (isBack ? 2 : 0);

        private void Begin(CorridorShape corridor, Dictionary<RoomKind, RectInt> rooms)
        {
            _rooms = rooms;
            _occupied.Clear();
            _occupied.UnionWith(corridor.Cells);
            foreach (RectInt area in rooms.Values) _occupied.UnionWith(area.EachCell());
        }

        private bool TryAdd(RoomKind room, RectInt area)
        {
            if (!IsFree(area)) return false;

            _rooms.Add(room, area);
            _occupied.UnionWith(area.EachCell());
            return true;
        }

        private bool IsFree(RectInt area) => !area.EachCell().Any(_occupied.Contains);

        private static int TotalLength(IEnumerable<RoomKind> rooms) => rooms.Sum(RoomCatalog.LengthOf);
    }
}
