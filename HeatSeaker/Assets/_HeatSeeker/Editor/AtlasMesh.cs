using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 1枚の絵のいろいろな所を貼って、1つのメッシュを作る。単位はm。
    /// 4つの角は、外から見て左下、右下、右上、左上の順に渡す。
    /// </summary>
    internal sealed class AtlasMesh
    {
        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<Vector2> Uvs { get; } = new List<Vector2>();
        public List<int> Triangles { get; } = new List<int>();

        /// <param name="area">絵の中で使う範囲</param>
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Rect area)
        {
            int first = Vertices.Count;
            Vertices.AddRange(new[] { a, b, c, d });
            Uvs.AddRange(new[]
            {
                new Vector2(area.xMin, area.yMin), new Vector2(area.xMax, area.yMin),
                new Vector2(area.xMax, area.yMax), new Vector2(area.xMin, area.yMax),
            });
            Triangles.AddRange(new[] { first, first + 3, first + 2, first, first + 2, first + 1 });
        }

        /// <summary>裏からも見える板。</summary>
        public void Sheet(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Rect area)
        {
            Quad(a, b, c, d, area);
            Quad(b, a, d, c, area);
        }

        /// <summary>軸に沿った箱。</summary>
        public void Box(Vector3 center, Vector3 size, Rect area)
        {
            Vector3 h = size / 2f;
            Hexahedron(center + new Vector3(-h.x, -h.y, -h.z), center + new Vector3(h.x, -h.y, -h.z),
                center + new Vector3(h.x, -h.y, h.z), center + new Vector3(-h.x, -h.y, h.z), Vector3.up * size.y, area);
        }

        /// <summary>底の4つの角を、同じ向きに持ち上げた形。底は上から見て、左奥、右奥、右手前、左手前（手前が+z）。</summary>
        public void Hexahedron(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 rise, Rect area)
        {
            Quad(a, b, b + rise, a + rise, area);
            Quad(b, c, c + rise, b + rise, area);
            Quad(c, d, d + rise, c + rise, area);
            Quad(d, a, a + rise, d + rise, area);
            Quad(d + rise, a + rise, b + rise, c + rise, area);
            Quad(a, d, c, b, area);
        }

        /// <summary>2点をつなぐ、角ばった筒。</summary>
        /// <param name="cap">両端に貼る絵の範囲。中心が絵の真ん中になる</param>
        public void Tube(Vector3 from, Vector3 to, float radius, int sides, Rect area, Rect cap)
        {
            Vector3 axis = (to - from).normalized;
            Vector3 up = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            Vector3 right = Vector3.Cross(up, axis);
            for (int i = 0; i < sides; i++)
            {
                Vector2 p = OnCircle(i, sides), q = OnCircle(i + 1, sides);
                Vector3 near = (right * p.x + up * p.y) * radius, far = (right * q.x + up * q.y) * radius;
                Quad(from + far, from + near, to + near, to + far, area);
                Triangle(to, to + near, to + far, cap, p, q);
                Triangle(from, from + far, from + near, cap, q, p);
            }
        }

        /// <summary>太さの変わる筒。輪を順につなぐ。手や服のような、曲がった形に使う。</summary>
        /// <param name="rings">輪の真ん中</param>
        /// <param name="sizes">輪の半径。xが横、yが厚みの向き</param>
        /// <param name="thick">厚みの向き</param>
        public void Loft(Vector3[] rings, Vector2[] sizes, Vector3 thick, int sides, Rect area)
        {
            for (int ring = 0; ring + 1 < rings.Length; ring++)
            {
                for (int i = 0; i < sides; i++)
                {
                    var part = new Rect(area.x + area.width * i / sides, area.y + area.height * ring / rings.Length, area.width / sides, area.height / rings.Length);
                    Quad(OnRing(rings, sizes, thick, ring, i + 1, sides), OnRing(rings, sizes, thick, ring, i, sides),
                        OnRing(rings, sizes, thick, ring + 1, i, sides), OnRing(rings, sizes, thick, ring + 1, i + 1, sides), part);
                }
            }
        }

        private static Vector3 OnRing(Vector3[] rings, Vector2[] sizes, Vector3 thick, int ring, int index, int sides)
        {
            Vector3 axis = rings[Mathf.Min(ring + 1, rings.Length - 1)] - rings[Mathf.Max(ring - 1, 0)];
            Vector3 side = Vector3.Cross(axis, thick).normalized;
            Vector3 up = Vector3.Cross(side, axis).normalized;
            Vector2 point = OnCircle(index, sides);
            return rings[ring] + up * (point.x * sizes[ring].y) + side * (point.y * sizes[ring].x);
        }

        private void Triangle(Vector3 center, Vector3 a, Vector3 b, Rect area, Vector2 uvA, Vector2 uvB)
        {
            int first = Vertices.Count;
            Vertices.AddRange(new[] { center, a, b });
            Uvs.AddRange(new[] { InCircle(area, Vector2.zero), InCircle(area, uvA), InCircle(area, uvB) });
            Triangles.AddRange(new[] { first, first + 1, first + 2 });
        }

        private static Vector2 InCircle(Rect area, Vector2 point) =>
            new Vector2(area.center.x + point.x * area.width / 2f, area.center.y + point.y * area.height / 2f);

        private static Vector2 OnCircle(int index, int sides)
        {
            float angle = (index + 0.5f) * 2f * Mathf.PI / sides;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
