using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>外壁の1面。壁の左端からの距離と高さで、窓や柱の場所を決められるようにする。</summary>
    internal readonly struct WallFace
    {
        private readonly ExteriorMesh _mesh;
        private readonly Vector3 _left;
        private readonly Vector3 _right;
        private readonly Vector3 _out;

        /// <summary>壁の幅（m）。</summary>
        public float Width { get; }

        /// <param name="left">外から見た左端（x、z）</param>
        /// <param name="right">外から見た右端（x、z）</param>
        public WallFace(ExteriorMesh mesh, Vector2 left, Vector2 right)
        {
            _mesh = mesh;
            _left = new Vector3(left.x, 0f, left.y);
            var along = new Vector3(right.x - left.x, 0f, right.y - left.y);
            Width = along.magnitude;
            _right = along / Width;
            _out = new Vector3(_right.z, 0f, -_right.x);
        }

        /// <param name="along">左端からの距離</param>
        /// <param name="outward">壁から手前に出す距離</param>
        public Vector3 Point(float along, float height, float outward = 0f) =>
            _left + _right * along + Vector3.up * height + _out * outward;

        public void Fill(ExteriorSurface surface, float bottom, float top) =>
            _mesh.Quad(surface, Point(0f, bottom), Point(Width, bottom), Point(Width, top), Point(0f, top));

        /// <summary>壁から出っ張った板。柱、梁、窓台に使う。</summary>
        public void Slab(ExteriorSurface surface, float from, float to, float bottom, float top, float depth)
        {
            Vector3 a = Point(from, bottom, depth), b = Point(to, bottom, depth), c = Point(to, top, depth), d = Point(from, top, depth);
            Vector3 a0 = Point(from, bottom), b0 = Point(to, bottom), c0 = Point(to, top), d0 = Point(from, top);
            _mesh.Quad(surface, a, b, c, d);
            _mesh.Quad(surface, a0, a, d, d0);
            _mesh.Quad(surface, b, b0, c0, c);
            _mesh.Quad(surface, d, c, c0, d0);
            _mesh.Quad(surface, a0, b0, b, a);
        }

        /// <summary>斜めの筋交い。</summary>
        public void Brace(float from, float bottom, float to, float top)
        {
            const float Half = 0.11f;
            const float Depth = 0.05f;
            _mesh.Quad(ExteriorSurface.Timber, Point(from - Half, bottom, Depth), Point(from + Half, bottom, Depth),
                Point(to + Half, top, Depth), Point(to - Half, top, Depth));
        }

        /// <summary>窓の絵を1枚貼り、下に雪の積もった窓台を付ける。</summary>
        /// <param name="center">左端から、窓の真ん中まで</param>
        public void Window(float center, float bottom, float width, float height)
        {
            const float Outward = 0.06f;
            float from = center - width / 2f;
            float to = center + width / 2f;
            _mesh.Quad(ExteriorSurface.Window, Point(from, bottom, Outward), Point(to, bottom, Outward),
                Point(to, bottom + height, Outward), Point(from, bottom + height, Outward), Vector2.zero, Vector2.one);
            Slab(ExteriorSurface.Timber, from - 0.12f, to + 0.12f, bottom - 0.16f, bottom, 0.2f);
            Slab(ExteriorSurface.Timber, from - 0.12f, to + 0.12f, bottom + height, bottom + height + 0.16f, 0.12f);
            Slab(ExteriorSurface.Snow, from - 0.06f, to + 0.06f, bottom, bottom + 0.09f, 0.18f);
        }
    }
}
