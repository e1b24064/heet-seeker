using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>外観の面の素材。並び順が、メッシュの素材の番号になる。</summary>
    internal enum ExteriorSurface
    {
        Stone,
        Plaster,
        Timber,
        Roof,
        Window,
        Door,
        Snow,
        Ice
    }

    /// <summary>
    /// 素材ごとに面を溜めて、最後に1つのメッシュにする。単位はm。
    /// 4つの角は、外から見て左下、右下、右上、左上の順に渡す。
    /// </summary>
    internal sealed class ExteriorMesh
    {
        public const int SurfaceCount = (int)ExteriorSurface.Ice + 1;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<int>[] _triangles = new List<int>[SurfaceCount];

        public ExteriorMesh()
        {
            for (int i = 0; i < SurfaceCount; i++) _triangles[i] = new List<int>();
        }

        public List<Vector3> Vertices => _vertices;
        public List<Vector2> Uvs => _uvs;

        public List<int> TrianglesOf(int surface) => _triangles[surface];

        /// <summary>絵を、実際の大きさのまま繰り返して貼る四角。</summary>
        public void Quad(ExteriorSurface surface, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            float width = (b - a).magnitude;
            float height = (d - a).magnitude;
            Quad(surface, a, b, c, d, Vector2.zero, new Vector2(width, height) / TileSize(surface));
        }

        /// <summary>絵の、決まった範囲を貼る四角。</summary>
        public void Quad(ExteriorSurface surface, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uvMin, Vector2 uvMax)
        {
            int first = Add(a, uvMin);
            Add(b, new Vector2(uvMax.x, uvMin.y));
            Add(c, uvMax);
            Add(d, new Vector2(uvMin.x, uvMax.y));
            _triangles[(int)surface].AddRange(new[] { first, first + 3, first + 2, first, first + 2, first + 1 });
        }

        /// <summary>左下、右下、頂点の三角。破風や、とがった屋根に使う。</summary>
        /// <param name="uvHeight">頂点での、絵の縦の位置</param>
        public void Triangle(ExteriorSurface surface, Vector3 a, Vector3 b, Vector3 top, float uvWidth, float uvHeight)
        {
            int first = Add(a, Vector2.zero);
            Add(b, new Vector2(uvWidth, 0f));
            Add(top, new Vector2(uvWidth / 2f, uvHeight));
            _triangles[(int)surface].AddRange(new[] { first, first + 2, first + 1 });
        }

        /// <summary>軸に沿った箱。地面に埋まる底は作らない。</summary>
        public void Box(ExteriorSurface surface, Vector3 min, Vector3 max, bool hasBottom = false)
        {
            Quad(surface, P(max.x, min.y, max.z), P(min.x, min.y, max.z), P(min.x, max.y, max.z), P(max.x, max.y, max.z));
            Quad(surface, P(min.x, min.y, min.z), P(max.x, min.y, min.z), P(max.x, max.y, min.z), P(min.x, max.y, min.z));
            Quad(surface, P(max.x, min.y, min.z), P(max.x, min.y, max.z), P(max.x, max.y, max.z), P(max.x, max.y, min.z));
            Quad(surface, P(min.x, min.y, max.z), P(min.x, min.y, min.z), P(min.x, max.y, min.z), P(min.x, max.y, max.z));
            Quad(surface, P(max.x, max.y, max.z), P(min.x, max.y, max.z), P(min.x, max.y, min.z), P(max.x, max.y, min.z));
            if (hasBottom) Quad(surface, P(max.x, min.y, min.z), P(min.x, min.y, min.z), P(min.x, min.y, max.z), P(max.x, min.y, max.z));
        }

        /// <summary>厚みのある屋根の1面。絵の下端が軒、上端が棟になる。</summary>
        public void RoofSlope(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            const float Thickness = 0.28f;
            Vector3 down = Vector3.down * Thickness;
            float width = (b - a).magnitude / TileSize(ExteriorSurface.Roof);
            Quad(ExteriorSurface.Roof, a, b, c, d, Vector2.zero, new Vector2(width, 1f));
            Quad(ExteriorSurface.Timber, b + down, a + down, d + down, c + down);
            Quad(ExteriorSurface.Timber, a + down, b + down, b, a);
            Quad(ExteriorSurface.Timber, b + down, c + down, c, b);
            Quad(ExteriorSurface.Timber, d + down, a + down, a, d);
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        // 1枚の絵が、実際の何mにあたるか
        private static float TileSize(ExteriorSurface surface) => surface == ExteriorSurface.Roof ? 4f : 2f;

        private int Add(Vector3 position, Vector2 uv)
        {
            _vertices.Add(position);
            _uvs.Add(uv);
            return _vertices.Count - 1;
        }
    }
}
