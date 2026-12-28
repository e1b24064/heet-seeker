using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 壁の表面に貼る、内装の板。部屋の壁は隣と共用なので、片側だけの見た目を変えたい時に使う。
    /// 絵は、横2m、縦は床から天井までで1枚。
    /// </summary>
    public static class WallPanels
    {
        private const float WallFace = 0.05f;
        // 壁とちらつかないように、少し手前に出す
        private const float Outward = 0.012f;
        private const float TextureWidth = 2f;
        private const float Cell = RoomCatalog.CellSize;

        /// <summary>1つの壁を、扉の穴を避けて四角に分ける。xは壁の左端からの距離、yは高さ（m）。</summary>
        /// <param name="cells">壁の長さ（マス）</param>
        /// <param name="doorCell">扉のあるマス。左から数え、なければ-1</param>
        public static List<Rect> FindAreas(int cells, int doorCell, Vector2 doorSize, float height)
        {
            var areas = new List<Rect>();
            for (int i = 0; i < cells; i++)
            {
                // 角で、隣の壁の中にはみ出さないようにする
                float left = i * Cell + (i == 0 ? WallFace : 0f), right = (i + 1) * Cell - (i == cells - 1 ? WallFace : 0f);
                if (i != doorCell)
                {
                    areas.Add(Rect.MinMaxRect(left, 0f, right, height));
                    continue;
                }
                float doorLeft = (i + 0.5f) * Cell - doorSize.x / 2f, doorRight = doorLeft + doorSize.x;
                areas.Add(Rect.MinMaxRect(left, 0f, doorLeft, height));
                areas.Add(Rect.MinMaxRect(doorRight, 0f, right, height));
                areas.Add(Rect.MinMaxRect(doorLeft, doorSize.y, doorRight, height));
            }
            return areas;
        }

        /// <summary>壁1つ分の形を足す。</summary>
        /// <param name="wall">壁の真ん中の、床の高さの場所</param>
        /// <param name="inward">部屋の内側の向き</param>
        /// <param name="length">壁の長さ（m）</param>
        public static void Add(List<Vector3> vertices, List<Vector2> uvs, List<int> triangles,
            IEnumerable<Rect> areas, Vector3 wall, Vector3 inward, float length, float height)
        {
            // 部屋の中から見て、右の向き
            var right = new Vector3(-inward.z, 0f, inward.x);
            Vector3 start = wall - right * (length / 2f) + inward * (WallFace + Outward);
            foreach (Rect area in areas)
            {
                int first = vertices.Count;
                foreach (Vector2 corner in new[] { new Vector2(area.xMin, area.yMin), new Vector2(area.xMax, area.yMin), new Vector2(area.xMax, area.yMax), new Vector2(area.xMin, area.yMax) })
                {
                    vertices.Add(start + right * corner.x + Vector3.up * corner.y);
                    uvs.Add(new Vector2(corner.x / TextureWidth, corner.y / height));
                }
                triangles.AddRange(new[] { 0, 3, 2, 0, 2, 1 }.Select(corner => first + corner));
            }
        }
    }
}
