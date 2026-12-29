using System.Linq;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>家具を組み立てる形の部品。前は+z。場所は、箱と布団は真ん中、ろくろの形は下の真ん中で渡す。</summary>
    internal sealed class FurnitureMesh
    {
        public AtlasMesh Mesh { get; } = new AtlasMesh();

        /// <summary>軸に沿った箱。木目は長い方へ通る。</summary>
        public void Box(FurnitureSkin skin, float x, float y, float z, float w, float h, float d) =>
            Block(skin, new Vector3(x, y, z), new Vector3(w, h, d), Quaternion.identity);

        /// <summary>傾けた箱。</summary>
        public void Block(FurnitureSkin skin, Vector3 center, Vector3 size, Quaternion turn)
        {
            Vector3 right = turn * Vector3.right * (size.x / 2f), up = turn * Vector3.up * (size.y / 2f), front = turn * Vector3.forward * (size.z / 2f);
            Side(skin, center + front, -right, up);
            Side(skin, center - front, right, up);
            Side(skin, center + right, front, up);
            Side(skin, center - right, -front, up);
            Side(skin, center + up, right, front);
            Side(skin, center - up, -right, front);
        }

        /// <param name="right">外から見て、真ん中から右の端まで</param>
        private void Side(FurnitureSkin skin, Vector3 center, Vector3 right, Vector3 up)
        {
            float width = right.magnitude * 2f, height = up.magnitude * 2f;
            Vector3 a = center - right - up, b = center + right - up, c = center + right + up, d = center - right + up;
            // 絵の木目は縦なので、横に長い面では絵を寝かせる
            if (FurniturePicture.HasGrain(skin) && width > height) Mesh.Quad(b, c, d, a, FurniturePicture.Cut(skin, height, width, center));
            else Mesh.Quad(a, b, c, d, FurniturePicture.Cut(skin, width, height, center));
        }

        /// <summary>前を向いた、1枚の絵。</summary>
        public void Front(Rect picture, float x, float y, float z, float w, float h) =>
            Mesh.Quad(new Vector3(x + w / 2f, y - h / 2f, z), new Vector3(x - w / 2f, y - h / 2f, z),
                new Vector3(x - w / 2f, y + h / 2f, z), new Vector3(x + w / 2f, y + h / 2f, z), picture);

        /// <summary>上を向いた、1枚の絵。絵の下が前に来る。</summary>
        public void Top(Rect picture, float x, float y, float z, float w, float d) =>
            Mesh.Quad(new Vector3(x + w / 2f, y, z + d / 2f), new Vector3(x - w / 2f, y, z + d / 2f),
                new Vector3(x - w / 2f, y, z - d / 2f), new Vector3(x + w / 2f, y, z - d / 2f), picture);

        /// <summary>前の面にだけ絵を貼った、薄い板。扉や引き出しに使う。</summary>
        public void Panel(FurnitureSkin edge, Rect picture, float x, float y, float z, float w, float h, float thickness = 0.018f)
        {
            Box(edge, x, y, z + thickness / 2f, w, h, thickness);
            Front(picture, x, y, z + thickness + 0.001f, w, h);
        }

        /// <summary>真鍮のつまみ。</summary>
        public void Knob(float x, float y, float z) => Limb(FurnitureSkin.Brass, 6, Vector3.up,
            new Vector4(x, y, z, 0.007f), new Vector4(x, y, z + 0.012f, 0.007f), new Vector4(x, y, z + 0.018f, 0.017f), new Vector4(x, y, z + 0.032f, 0.013f), new Vector4(x, y, z + 0.034f, 0.001f));

        /// <summary>ろくろで挽いた、縦の形。上は閉じる。下へ折り返せば、器の内側になる。</summary>
        /// <param name="rings">xが高さ、yが半径</param>
        public void Turned(FurnitureSkin skin, float x, float z, int sides, params Vector2[] rings)
        {
            Vector2 top = rings[rings.Length - 1];
            Vector2[] closed = rings.Concat(new[] { new Vector2(top.x + 0.0005f, 0.001f) }).ToArray();
            Round(skin, sides, closed.Select(ring => new Vector3(x, ring.x, z)).ToArray(), closed.Select(ring => Vector2.one * ring.y).ToArray());
        }

        /// <summary>水平な輪を、下から順につないだ形。上で折り返して下げれば、内側の面になる。</summary>
        /// <param name="sizes">輪の半径。xが横、yが奥行き</param>
        public void Round(FurnitureSkin skin, int sides, Vector3[] rings, Vector2[] sizes)
        {
            Rect picture = FurniturePicture.Cut(skin, sizes.Max(size => size.x + size.y) * 3f, LengthOf(rings) + 0.02f, rings[0]);
            for (int ring = 0; ring + 1 < rings.Length; ring++)
            {
                for (int i = 0; i < sides; i++)
                {
                    var part = new Rect(picture.x + picture.width * i / sides, picture.y + picture.height * ring / rings.Length, picture.width / sides, picture.height / rings.Length);
                    Mesh.Quad(OnRing(rings[ring], sizes[ring], i, sides), OnRing(rings[ring], sizes[ring], i + 1, sides),
                        OnRing(rings[ring + 1], sizes[ring + 1], i + 1, sides), OnRing(rings[ring + 1], sizes[ring + 1], i, sides), part);
                }
            }
        }

        private static Vector3 OnRing(Vector3 center, Vector2 size, int index, int sides)
        {
            float angle = (index + 0.5f) * 2f * Mathf.PI / sides;
            return center + new Vector3(Mathf.Cos(angle) * size.x, 0f, Mathf.Sin(angle) * size.y);
        }

        private static float LengthOf(Vector3[] rings)
        {
            float length = 0f;
            for (int i = 1; i < rings.Length; i++) length += (rings[i] - rings[i - 1]).magnitude;
            return length;
        }

        /// <summary>太さの変わる、曲がった棒。</summary>
        /// <param name="rings">wが半径</param>
        public void Limb(FurnitureSkin skin, int sides, Vector3 thick, params Vector4[] rings) =>
            Body(skin, sides, thick, rings.Select(ring => (Vector3)ring).ToArray(), rings.Select(ring => Vector2.one * ring.w).ToArray());

        /// <param name="sizes">輪の半径。xが横、yが厚みの向き</param>
        public void Body(FurnitureSkin skin, int sides, Vector3 thick, Vector3[] rings, Vector2[] sizes) =>
            Mesh.Loft(rings, sizes, thick, sides, FurniturePicture.Cut(skin, sizes.Max(size => size.x) * 6f, LengthOf(rings), rings[0]));

        /// <summary>角の丸い、柔らかい箱。</summary>
        public void Soft(FurnitureSkin skin, float x, float y, float z, float w, float h, float d, float round)
        {
            var center = new Vector3(x, y, z);
            Vector3 half = new Vector3(w, h, d) / 2f;
            round = Mathf.Min(round, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.98f);
            for (int axis = 0; axis < 3; axis++)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                foreach (int side in new[] { 1, -1 })
                {
                    // 平らな面
                    AddFacing(skin, center, Corner(half, round, axis, side, u, -1, v, -1), Corner(half, round, axis, side, u, 1, v, -1),
                        Corner(half, round, axis, side, u, 1, v, 1), Corner(half, round, axis, side, u, -1, v, 1));
                    // 隣の面とつなぐ、斜めの面
                    foreach (int other in new[] { 1, -1 })
                        AddFacing(skin, center, Corner(half, round, axis, side, u, other, v, -1), Corner(half, round, axis, side, u, other, v, 1),
                            Corner(half, round, u, other, axis, side, v, 1), Corner(half, round, u, other, axis, side, v, -1));
                }
            }
            foreach (int sx in new[] { 1, -1 })
                foreach (int sy in new[] { 1, -1 })
                    foreach (int sz in new[] { 1, -1 })
                    {
                        Vector3 last = Corner(half, round, 2, sz, 0, sx, 1, sy);
                        AddFacing(skin, center, Corner(half, round, 0, sx, 1, sy, 2, sz), Corner(half, round, 1, sy, 2, sz, 0, sx), last, last);
                    }
        }

        // axisの向きの面の角。ほかの2つの向きは、丸める分だけ内側に寄せる
        private static Vector3 Corner(Vector3 half, float round, int axis, int side, int u, int sideU, int v, int sideV)
        {
            Vector3 point = Vector3.zero;
            point[axis] = side * half[axis];
            point[u] = sideU * (half[u] - round);
            point[v] = sideV * (half[v] - round);
            return point;
        }

        // 真ん中から見て、外を向くように貼る
        private void AddFacing(FurnitureSkin skin, Vector3 center, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Vector3 normal = Vector3.Cross(c - a, b - a);
            bool isOutward = Vector3.Dot(normal, a + b + c + d) > 0f;
            Rect picture = FurniturePicture.Cut(skin, (b - a).magnitude, Mathf.Max((d - a).magnitude, (c - a).magnitude * 0.5f), center + a);
            if (isOutward) Mesh.Quad(center + a, center + b, center + c, center + d, picture);
            else Mesh.Quad(center + b, center + a, center + d, center + c, picture);
        }
    }
}
