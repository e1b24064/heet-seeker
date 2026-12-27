using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    internal static class Cells
    {
        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        };

        public static IEnumerable<Vector2Int> EachCell(this RectInt area)
        {
            for (int x = area.xMin; x < area.xMax; x++)
                for (int y = area.yMin; y < area.yMax; y++)
                    yield return new Vector2Int(x, y);
        }

        public static IEnumerable<Vector2Int> Neighbours(Vector2Int cell)
        {
            foreach (Vector2Int direction in Directions) yield return cell + direction;
        }

        /// <summary>縦と横に何マス離れているか。</summary>
        public static int Distance(Vector2Int a, Vector2Int b) => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}
