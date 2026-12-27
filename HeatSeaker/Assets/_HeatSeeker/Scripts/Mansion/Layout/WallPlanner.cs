using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>間取りから、壁を立てる所を求める。箱の数を減らすため、まっすぐ続く所は1枚にまとめる。</summary>
    public static class WallPlanner
    {
        /// <summary>扉の穴を除いた、全部の壁。打ち付けた扉の後ろには壁がある。</summary>
        public static List<WallRun> FindWalls(FloorPlan floor)
        {
            HashSet<GridEdge> edges = FindBorders(floor);
            foreach (Doorway door in floor.Doors)
                if (door.Kind != DoorKind.Boarded) edges.Remove(GridEdge.Between(door.Cell, door.BeyondCell));

            var walls = new List<WallRun>();
            foreach (GridEdge edge in edges)
            {
                // 端から数え始める。途中の境目は、端から数えた時に入る
                if (edges.Contains(edge.Next(-1))) continue;

                int length = 1;
                while (edges.Contains(edge.Next(length))) length++;
                walls.Add(new WallRun(edge, length));
            }
            return walls;
        }

        /// <summary>場所が切り替わる、全部の境目。</summary>
        public static HashSet<GridEdge> FindBorders(FloorPlan floor)
        {
            var borders = new HashSet<GridEdge>();
            foreach (Vector2Int cell in floor.Cells)
                foreach (Vector2Int next in Cells.Neighbours(cell))
                    if (floor.SpaceAt(cell) != floor.SpaceAt(next)) borders.Add(GridEdge.Between(cell, next));
            return borders;
        }
    }
}
