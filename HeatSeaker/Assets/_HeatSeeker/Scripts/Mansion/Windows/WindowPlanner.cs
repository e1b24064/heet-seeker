using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 窓を付ける壁と、割れた窓で早く冷える場所を決める。
    /// 向こう側に何もない壁だけを使うので、窓の外に別の部屋が来ることはない。
    /// </summary>
    public sealed class WindowPlanner
    {
        private const int MaxPerRoom = 2;
        private const int MaxInCorridor = 3;
        private const int MaxBroken = 2;
        // 廊下の窓どうしが並んで見えない距離（マス）
        private const int CorridorSpacing = 4;
        // 割れた窓から廊下の両側へ、冷気が届くマスの数
        private const int DraftReach = 3;
        // これより短い廊下は、一瞬で通り過ぎてしまう
        private const int MinDraftLength = 4;

        // 暖炉のある部屋は、火と寒さで打ち消し合う。始まりの部屋、狭い部屋、もともと寒いガレージも除く
        private static readonly RoomKind[] CanBeCold =
        {
            RoomKind.SunRoom, RoomKind.SmokingRoom, RoomKind.Kitchen,
            RoomKind.Library, RoomKind.DressingRoom, RoomKind.TrophyRoom, RoomKind.MasterBedroom,
        };
        private static readonly RoomKind[] WithoutWindows = { RoomKind.Garage, RoomKind.StorageRoom };

        private readonly Random _random;
        private readonly FloorPlan _floor;

        private WindowPlanner(FloorPlan floor, Random random)
        {
            _floor = floor;
            _random = random;
        }

        public static WindowPlan Create(MansionPlan plan)
        {
            var random = new Random(plan.Seed);
            var ground = new WindowPlanner(plan.Ground, random);
            var upper = new WindowPlanner(plan.Upper, random);

            // 冷える部屋と廊下は、できるだけ違う階に分ける。続けて通ると、戻る所がなくなる
            WindowPlanner[] floors = { ground, upper };
            random.Shuffle(floors);
            RoomKind room = floors[0].PickColdRoom();
            PlacedWindow? draft = floors[1].PickDraft();
            bool isSameFloor = draft == null;
            if (isSameFloor) draft = floors[0].PickDraft();

            FloorWindows first = floors[0].Plan(room, isSameFloor ? draft : null);
            FloorWindows second = floors[1].Plan(RoomKind.None, isSameFloor ? null : draft);
            return floors[0] == ground ? new WindowPlan(first, second) : new WindowPlan(second, first);
        }

        private RoomKind PickColdRoom() => _random.Pick(_floor.Rooms.Keys
            .Where(room => CanBeCold.Contains(room) && FindSpots(room).Count > 0).ToList());

        // 廊下の中で、窓を割れる所。なければnull
        private PlacedWindow? PickDraft()
        {
            List<PlacedWindow> spots = FindSpots(RoomKind.Corridor)
                .Where(spot => FindDraftArea(spot.Cell).height >= MinDraftLength).ToList();
            return spots.Count == 0 ? (PlacedWindow?)null : _random.Pick(spots).Break();
        }

        private FloorWindows Plan(RoomKind coldRoom, PlacedWindow? draft)
        {
            var windows = new List<PlacedWindow>();
            foreach (RoomKind room in _floor.Rooms.Keys)
                windows.AddRange(PlanRoom(room, room == coldRoom));
            windows.AddRange(PlanCorridor(draft));
            return new FloorWindows(windows, coldRoom, draft == null ? (RectInt?)null : FindDraftArea(draft.Value.Cell));
        }

        private IEnumerable<PlacedWindow> PlanRoom(RoomKind room, bool isCold)
        {
            List<PlacedWindow> spots = FindSpots(room);
            _random.Shuffle(spots);
            List<PlacedWindow> chosen = room == RoomKind.SunRoom ? spots : spots.Take(MaxPerRoom).ToList();
            return isCold ? chosen.Select((window, i) => i < MaxBroken ? window.Break() : window) : chosen;
        }

        private IEnumerable<PlacedWindow> PlanCorridor(PlacedWindow? draft)
        {
            var chosen = new List<PlacedWindow>();
            if (draft != null) chosen.Add(draft.Value);

            List<PlacedWindow> spots = FindSpots(RoomKind.Corridor);
            _random.Shuffle(spots);
            foreach (PlacedWindow spot in spots)
            {
                if (chosen.Count == MaxInCorridor) break;
                if (chosen.All(other => Cells.Distance(other.Cell, spot.Cell) >= CorridorSpacing)) chosen.Add(spot);
            }
            return chosen;
        }

        // 窓のあるマスから、まっすぐ続いている廊下の範囲
        private RectInt FindDraftArea(Vector2Int cell)
        {
            int from = cell.y;
            int to = cell.y;
            while (cell.y - from < DraftReach && IsCorridor(cell.x, from - 1)) from--;
            while (to - cell.y < DraftReach && IsCorridor(cell.x, to + 1)) to++;
            return new RectInt(cell.x, from, 1, to - from + 1);
        }

        private bool IsCorridor(int x, int y) => _floor.SpaceAt(new Vector2Int(x, y)) == RoomKind.Corridor;

        /// <summary>館の外に面していて、扉も暖炉もない壁。玄関の扉のある所も除く。</summary>
        private List<PlacedWindow> FindSpots(RoomKind space)
        {
            if (WithoutWindows.Contains(space) || RoomCatalog.IsStairs(space)) return new List<PlacedWindow>();

            var doors = new HashSet<GridEdge>(_floor.Doors.Select(door => GridEdge.Between(door.Cell, door.BeyondCell)));
            IEnumerable<Vector2Int> cells = space == RoomKind.Corridor ? _floor.Corridor : _floor.Rooms[space].EachCell();
            return (from cell in cells
                    from outside in Cells.Neighbours(cell)
                    where _floor.SpaceAt(outside) == RoomKind.None
                    let window = new PlacedWindow(space, cell, outside, space == RoomKind.SunRoom, isBroken: false)
                    where !doors.Contains(window.Edge) && !IsBehindFireplace(window) && !EntranceLayout.HitsFrontDoor(_floor, window)
                    select window).ToList();
        }

        private bool IsBehindFireplace(PlacedWindow window)
        {
            if (!RoomCatalog.HasFireplace(window.Space)) return false;

            const float ClearCells = 1.6f;
            Vector2 offset = OuterWall.Find(_floor, window.Space).Center - window.Center;
            return Mathf.Abs(offset.x) < 0.1f && Mathf.Abs(offset.y) < ClearCells;
        }
    }
}
