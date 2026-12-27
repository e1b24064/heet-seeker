using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>家具を置いた部屋の中を、歩いて行き来できるか調べる。</summary>
    public static class WalkCheck
    {
        // PlayerとGuestの体の半径0.3mに、少し余裕を足す
        private const float BodyRadius = 0.35f;
        private const float Step = 0.15f;

        /// <summary>全部の場所が、互いに歩いてつながっているか。</summary>
        public static bool AreConnected(Rect bounds, IReadOnlyList<Rect> obstacles, IReadOnlyList<Vector2> places)
        {
            if (places.Count < 2) return true;

            HashSet<Vector2Int> reached = Spread(bounds, obstacles, ToCell(bounds, places[0]));
            return places.All(place => reached.Contains(ToCell(bounds, place)));
        }

        private static HashSet<Vector2Int> Spread(Rect bounds, IReadOnlyList<Rect> obstacles, Vector2Int start)
        {
            var reached = new HashSet<Vector2Int>();
            var waiting = new Queue<Vector2Int>();
            waiting.Enqueue(start);
            while (waiting.Count > 0)
            {
                Vector2Int cell = waiting.Dequeue();
                if (!CanStand(bounds, obstacles, cell) || !reached.Add(cell)) continue;
                foreach (Vector2Int next in Cells.Neighbours(cell)) waiting.Enqueue(next);
            }
            return reached;
        }

        private static bool CanStand(Rect bounds, IReadOnlyList<Rect> obstacles, Vector2Int cell)
        {
            float x = bounds.xMin + (cell.x + 0.5f) * Step;
            float y = bounds.yMin + (cell.y + 0.5f) * Step;
            if (x < bounds.xMin + BodyRadius || x > bounds.xMax - BodyRadius
                || y < bounds.yMin + BodyRadius || y > bounds.yMax - BodyRadius) return false;

            foreach (Rect obstacle in obstacles)
            {
                if (x > obstacle.xMin - BodyRadius && x < obstacle.xMax + BodyRadius
                    && y > obstacle.yMin - BodyRadius && y < obstacle.yMax + BodyRadius) return false;
            }
            return true;
        }

        private static Vector2Int ToCell(Rect bounds, Vector2 place) => new Vector2Int(
            Mathf.FloorToInt((place.x - bounds.xMin) / Step), Mathf.FloorToInt((place.y - bounds.yMin) / Step));
    }
}
