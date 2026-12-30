using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 館を真上から見た図。窓の外に、張り出した自分の館の壁と屋根を描き、館のある所に木を立てないために使う。
    /// 1点が1マスで、色の4つの値の意味は、BlizzardWindow.cgincと合わせてある。
    /// </summary>
    public sealed class FootprintMap
    {
        // 館のまわりの、木を減らす範囲まで入れる
        private const int Margin = 8;
        // 1マス離れるごとに増やす値
        private const int DistanceStep = 16;
        // rの中で、屋根の高さが始まる桁。下の2桁は階の数
        private const int RoofShift = 2;
        // 屋根が高くなるのを止める、軒からのマス。1階だけの所は、2階の窓を塞がないように低くする
        private const int LowRoofCells = 1;
        private const int HighRoofCells = 3;

        // 窓の外側の向きと、値の中の位置。西、東、南、北の順
        private static readonly Vector2Int[] Sides =
        {
            new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(0, 1),
        };

        /// <summary>図の範囲（マス）。</summary>
        public RectInt Area { get; }

        /// <summary>
        /// 南西の角から、東へ順に並ぶ。
        /// r：階の数（0で何もない、1で1階だけ、2で2階まで）＋マスの南西の角の、屋根の高さ×4
        /// g：館までの距離　b：1階の窓　a：2階の窓
        /// </summary>
        public Color32[] Pixels { get; }

        public FootprintMap(MansionPlan plan, WindowPlan windows)
        {
            var upper = new HashSet<Vector2Int>(plan.Upper.Cells);
            List<Vector2Int> cells = plan.Ground.Cells.Union(upper).ToList();
            int left = cells.Min(cell => cell.x) - Margin, bottom = cells.Min(cell => cell.y) - Margin;
            Area = new RectInt(left, bottom, cells.Max(cell => cell.x) + Margin + 1 - left, cells.Max(cell => cell.y) + Margin + 1 - bottom);

            Pixels = new Color32[Area.width * Area.height];
            for (int i = 0; i < Pixels.Length; i++)
            {
                var here = new Vector2Int(left + i % Area.width, bottom + i / Area.width);
                float distance = Mathf.Sqrt(cells.Min(cell => SquareDistance(cell, here)));
                Pixels[i].g = (byte)Mathf.Min(Mathf.RoundToInt(distance * DistanceStep), 255);
            }
            var floors = cells.ToDictionary(cell => cell, cell => upper.Contains(cell) ? 2 : 1);
            foreach (Vector2Int cell in cells) Pixels[IndexOf(cell)].r = (byte)(floors[cell] | FindRoofHeight(floors, cell) << RoofShift);
            foreach (PlacedWindow window in windows.Ground.Windows) Pixels[IndexOf(window.Cell)].b |= SideOf(window);
            foreach (PlacedWindow window in windows.Upper.Windows) Pixels[IndexOf(window.Cell)].a |= SideOf(window);
        }

        public int IndexOf(Vector2Int cell) => cell.x - Area.xMin + (cell.y - Area.yMin) * Area.width;

        // 角が、軒から何マス入った所か。0が軒で、奥ほど高い。階の数が変わる所も軒になる
        private static int FindRoofHeight(IReadOnlyDictionary<Vector2Int, int> floors, Vector2Int cell)
        {
            int here = floors[cell];
            int limit = here == 1 ? LowRoofCells : HighRoofCells;
            for (int height = 0; height < limit; height++)
            {
                for (int x = -height - 1; x <= height; x++)
                    for (int y = -height - 1; y <= height; y++)
                        if (!floors.TryGetValue(cell + new Vector2Int(x, y), out int there) || there != here) return height;
            }
            return limit;
        }

        private static byte SideOf(in PlacedWindow window)
        {
            Vector2Int outward = window.Outside - window.Cell;
            return (byte)(1 << System.Array.FindIndex(Sides, side => side == outward));
        }

        private static int SquareDistance(Vector2Int a, Vector2Int b) => (a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y);
    }
}
