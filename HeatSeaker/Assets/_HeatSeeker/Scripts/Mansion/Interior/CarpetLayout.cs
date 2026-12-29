using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>赤い絨毯を敷くマス。玄関の扉から広間を通り、廊下の奥まで1本でつながる。</summary>
    public sealed class CarpetLayout
    {
        private readonly HashSet<Vector2Int> _cells;

        public IReadOnlyCollection<Vector2Int> Cells => _cells;

        public CarpetLayout(FloorPlan plan)
        {
            _cells = new HashSet<Vector2Int>(plan.Corridor);
            if (!plan.Rooms.TryGetValue(RoomKind.EntranceHall, out RectInt hall)) return;

            Vector2Int start = plan.StartCell;
            for (int y = hall.yMin; y < hall.yMax; y++) _cells.Add(new Vector2Int(start.x, y));
        }

        public bool Covers(Vector2Int cell) => _cells.Contains(cell);

        /// <summary>そのマスから、絨毯が続いている向き。</summary>
        public List<Vector2Int> DirectionsFrom(Vector2Int cell) =>
            Mansion.Cells.Neighbours(cell).Where(Covers).Select(next => next - cell).ToList();
    }
}
