using System.Collections.Generic;
using HeatSeeker.Escape;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 除雪車の形。原点は真ん中の地面で、+zが前、+xが右。大きさは、当たり判定とそろえてある。
    /// </summary>
    internal static class SnowcatModel
    {
        private static readonly Rect Paint = Area(0, 0, 128, 128);
        internal static readonly Rect Steel = Area(128, 0, 64, 64);
        internal static readonly Rect Rubber = Area(192, 0, 64, 64);
        private static readonly Rect Panel = Area(128, 64, 64, 64);
        private static readonly Rect Gauges = Area(192, 64, 64, 32);
        private static readonly Rect Vinyl = Area(192, 96, 64, 32);
        private static readonly Rect Grille = Area(0, 128, 64, 64);
        private static readonly Rect LensGlass = Area(64, 128, 32, 32);
        private static readonly Rect TailGlass = Area(96, 128, 32, 32);
        private static readonly Rect Stripes = Area(64, 160, 64, 16);
        private static readonly Rect Number = Area(64, 176, 64, 16);
        private static readonly Rect CleatSteel = Area(128, 128, 64, 64);
        private static readonly Rect Belt = Area(192, 128, 64, 64);
        private static readonly Rect WheelDisc = Area(0, 192, 64, 64);
        private static readonly Rect Snow = Area(64, 192, 64, 32);
        private static readonly Rect Beacon = Area(128, 192, 32, 32);
        private static readonly Rect Hole = Area(160, 192, 32, 32);
        internal static readonly Rect Shutter = Area(64, 224, 64, 32);
        internal static readonly Rect Glove = Area(192, 192, 64, 32);
        internal static readonly Rect Coat = Area(192, 224, 64, 32);

        private const float HullSide = 0.75f;
        private const float HullBottom = 0.58f;
        private const float HullTop = 1.03f;
        private const float HoodTop = 1.08f;
        private const float CabBack = -1.1f;
        private const float CabFront = 0.4f;
        private const float CabBottom = 1.05f;
        private const float CabTop = 1.94f;
        private const float FloorHeight = 0.72f;
        private const float TrackCenter = 0.74f;

        /// <summary>車輪の場所（x：前後、y：高さ）と半径。</summary>
        public static readonly Vector3[] Wheels =
        {
            new Vector3(-TrackLoop.WheelDistance, TrackLoop.WheelHeight, 0.225f), new Vector3(-0.72f, 0.235f, 0.165f),
            new Vector3(-0.24f, 0.235f, 0.165f), new Vector3(0.24f, 0.235f, 0.165f), new Vector3(0.72f, 0.235f, 0.165f),
            new Vector3(TrackLoop.WheelDistance, TrackLoop.WheelHeight, 0.225f),
        };

        /// <summary>左右のキャタピラの、真ん中のx。</summary>
        public static float TrackSide => TrackCenter;

        /// <summary>前のライトの場所。</summary>
        public static Vector3 LightPoint(int side) => new Vector3(side * 0.5f, 0.83f, 1.72f);

        /// <summary>部品の4つのランプの場所。</summary>
        public static Vector3 LampPoint(int index) => new Vector3(-0.27f + 0.18f * index, 1.17f, 0.76f);

        /// <summary>ハンドルの真ん中。</summary>
        public static readonly Vector3 SteeringPoint = new Vector3(0f, 1.2f, 0.05f);

        /// <param name="glass">窓ガラスだけを入れるメッシュ。絵の範囲は、1枚に1つ分</param>
        public static AtlasMesh BuildBody(AtlasMesh glass)
        {
            var mesh = new AtlasMesh();
            AddHull(mesh);
            AddCab(mesh, glass);
            AddInterior(mesh);
            AddDetails(mesh);
            return mesh;
        }

        private static void AddHull(AtlasMesh mesh)
        {
            const float Nose = 1.6f;
            const float NoseTop = 1.46f;
            const float Back = -1.6f;
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * HullSide;
                // 長い面は、絵が伸びないように2つに分ける
                Side(mesh, side, P(x, HullBottom, Back), P(x, HullBottom, 0f), P(x, HullTop, 0f), P(x, HullTop, Back), Paint);
                Side(mesh, side, P(x, HullBottom, 0f), P(x, HullBottom, Nose), P(x, HullTop - 0.04f, NoseTop), P(x, HullTop, 0f), Paint);
                // ボンネットの、斜めの縁
                Side(mesh, side, P(x, HullTop, CabFront), P(x, HullTop - 0.04f, NoseTop), P(side * 0.68f, HoodTop - 0.03f, NoseTop - 0.05f), P(side * 0.68f, HoodTop, CabFront), Paint);
                AddFender(mesh, side);
            }
            mesh.Quad(P(HullSide, HullBottom, Nose), P(-HullSide, HullBottom, Nose), P(-HullSide, HullTop - 0.04f, NoseTop), P(HullSide, HullTop - 0.04f, NoseTop), Paint);
            mesh.Quad(P(HullSide, HullTop - 0.04f, NoseTop), P(-HullSide, HullTop - 0.04f, NoseTop), P(-0.68f, HoodTop - 0.03f, NoseTop - 0.05f), P(0.68f, HoodTop - 0.03f, NoseTop - 0.05f), Paint);
            mesh.Quad(P(0.68f, HoodTop - 0.03f, NoseTop - 0.05f), P(-0.68f, HoodTop - 0.03f, NoseTop - 0.05f), P(-0.68f, HoodTop, CabFront), P(0.68f, HoodTop, CabFront), Paint);
            mesh.Quad(P(-HullSide, HullBottom, Back), P(HullSide, HullBottom, Back), P(HullSide, HullTop, Back), P(-HullSide, HullTop, Back), Paint);
            // 運転席の後ろの荷台と、運転席の両脇
            mesh.Quad(P(HullSide, HullTop, CabBack), P(-HullSide, HullTop, CabBack), P(-HullSide, HullTop, Back), P(HullSide, HullTop, Back), Paint);
            foreach (int side in new[] { -1, 1 })
                mesh.Box(P(side * 0.715f, HullTop - 0.01f, -0.35f), P(0.07f, 0.03f, 1.5f), Paint);
            // キャタピラの間の腹
            mesh.Box(P(0f, 0.42f, 0f), P(1f, 0.34f, 3f), Rubber);

            // 鼻先の傾きに沿って、格子と番号を貼る
            Vector3 lean = P(0f, HullTop - 0.04f - HullBottom, NoseTop - Nose);
            Vector3 low = P(0f, HullBottom, Nose + 0.012f) + lean * 0.12f;
            Vector3 high = P(0f, HullBottom, Nose + 0.012f) + lean * 0.72f;
            mesh.Quad(low + P(0.3f, 0f, 0f), low - P(0.3f, 0f, 0f), high - P(0.3f, 0f, 0f), high + P(0.3f, 0f, 0f), Grille);
        }

        private static void AddFender(AtlasMesh mesh, int side)
        {
            float center = side * 0.76f;
            mesh.Box(P(center, 0.605f, 0f), P(0.42f, 0.03f, 3.04f), Paint);
            // 前と後ろの泥よけ
            foreach (int end in new[] { -1, 1 })
            {
                Vector3 inner = P(center - 0.21f, 0.605f, end * 1.52f), outer = P(center + 0.21f, 0.605f, end * 1.52f);
                Vector3 drop = P(0f, -0.2f, end * 0.16f);
                mesh.Sheet(inner + drop, outer + drop, outer, inner, Rubber);
            }
        }

        private static void AddCab(AtlasMesh mesh, AtlasMesh glass)
        {
            // 上に行くほど少し細い
            Vector3 frontLeft = P(-0.69f, CabBottom, CabFront), frontRight = P(0.69f, CabBottom, CabFront);
            Vector3 backLeft = P(-0.69f, CabBottom, CabBack), backRight = P(0.69f, CabBottom, CabBack);
            Vector3 topFrontLeft = P(-0.62f, CabTop, 0.2f), topFrontRight = P(0.62f, CabTop, 0.2f);
            Vector3 topBackLeft = P(-0.62f, CabTop, -1.05f), topBackRight = P(0.62f, CabTop, -1.05f);
            AddWindowWall(mesh, glass, frontRight, frontLeft, topFrontLeft, topFrontRight, new Vector4(0.07f, 0.07f, 0.22f, 0.1f));
            AddWindowWall(mesh, glass, backLeft, backRight, topBackRight, topBackLeft, new Vector4(0.16f, 0.16f, 0.42f, 0.14f));
            AddWindowWall(mesh, glass, backRight, frontRight, topFrontRight, topBackRight, new Vector4(0.12f, 0.1f, 0.34f, 0.12f));
            AddWindowWall(mesh, glass, frontLeft, backLeft, topBackLeft, topFrontLeft, new Vector4(0.1f, 0.12f, 0.34f, 0.12f));

            mesh.Box(P(0f, CabTop + 0.03f, -0.42f), P(1.36f, 0.06f, 1.42f), Paint);
            // 天井。屋根の底と重なってちらつかないように、少し下げる
            Vector3 lower = P(0f, -0.01f, 0f);
            mesh.Quad(topFrontLeft + lower, topFrontRight + lower, topBackRight + lower, topBackLeft + lower, Panel);
            mesh.Box(P(0.05f, CabTop + 0.085f, -0.5f), P(1.16f, 0.06f, 1.14f), Snow);
            mesh.Box(P(-0.1f, CabTop + 0.13f, -0.6f), P(0.8f, 0.05f, 0.75f), Snow);
        }

        /// <param name="margins">窓の周りに残す幅の割合。左、右、下、上</param>
        private static void AddWindowWall(AtlasMesh mesh, AtlasMesh glass, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 margins)
        {
            Vector3 inward = Vector3.Cross(b - a, d - a).normalized;
            Vector3[] hole =
            {
                Inside(a, b, c, d, margins.x, margins.z), Inside(a, b, c, d, 1f - margins.y, margins.z),
                Inside(a, b, c, d, 1f - margins.y, 1f - margins.w), Inside(a, b, c, d, margins.x, 1f - margins.w),
            };
            Vector3[] rim = { a, b, c, d };
            Vector3 thickness = inward * 0.035f;
            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                mesh.Quad(rim[i], rim[next], hole[next], hole[i], i % 2 == 0 ? Paint : Part(Paint, 0.3f));
                mesh.Quad(rim[next] + thickness, rim[i] + thickness, hole[i] + thickness, hole[next] + thickness, Panel);
                mesh.Quad(hole[i], hole[next], hole[next] + thickness, hole[i] + thickness, Rubber);
            }
            Vector3 middle = inward * 0.018f;
            glass.Quad(hole[0] + middle, hole[1] + middle, hole[2] + middle, hole[3] + middle, new Rect(0f, 0f, 1f, 1f));
        }

        private static Vector3 Inside(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float x, float y) =>
            Vector3.Lerp(Vector3.Lerp(a, b, x), Vector3.Lerp(d, c, x), y);

        // 足元は車体の中まで下がっている。面はどれも、中から見える向き
        private static void AddInterior(AtlasMesh mesh)
        {
            const float Wide = 0.645f;
            const float Back = CabBack + 0.035f;
            const float Front = CabFront - 0.02f;
            // 上の壁の内側に、少し重ねる
            const float Top = CabBottom + 0.05f;
            mesh.Quad(P(-Wide, FloorHeight, Back), P(Wide, FloorHeight, Back), P(Wide, FloorHeight, Front), P(-Wide, FloorHeight, Front), Rubber);
            mesh.Quad(P(-Wide, FloorHeight, Back), P(-Wide, FloorHeight, Front), P(-Wide, Top, Front), P(-Wide, Top, Back), Panel);
            mesh.Quad(P(Wide, FloorHeight, Front), P(Wide, FloorHeight, Back), P(Wide, Top, Back), P(Wide, Top, Front), Panel);
            mesh.Quad(P(-Wide, FloorHeight, Front), P(Wide, FloorHeight, Front), P(Wide, Top, Front), P(-Wide, Top, Front), Panel);
            mesh.Quad(P(Wide, FloorHeight, Back), P(-Wide, FloorHeight, Back), P(-Wide, Top, Back), P(Wide, Top, Back), Panel);

            // 計器盤は、運転する人の方へ傾けて、上に庇を付ける
            mesh.Quad(P(-0.6f, 1f, 0.2f), P(0.6f, 1f, 0.2f), P(0.6f, 1.2f, 0.29f), P(-0.6f, 1.2f, 0.29f), Rubber);
            mesh.Quad(P(-0.24f, 1.03f, 0.205f), P(0.24f, 1.03f, 0.205f), P(0.24f, 1.18f, 0.273f), P(-0.24f, 1.18f, 0.273f), Gauges);
            mesh.Quad(P(-0.6f, 1.2f, 0.29f), P(0.6f, 1.2f, 0.29f), P(0.6f, 1.23f, Front), P(-0.6f, 1.23f, Front), Rubber);
            mesh.Quad(P(-0.6f, 0.94f, Front), P(0.6f, 0.94f, Front), P(0.6f, 1f, 0.2f), P(-0.6f, 1f, 0.2f), Rubber);
            mesh.Tube(P(0f, 0.95f, 0.28f), SteeringPoint, 0.025f, 5, Rubber, Rubber);

            mesh.Box(P(0f, 0.84f, -0.62f), P(0.46f, 0.24f, 0.44f), Rubber);
            mesh.Box(P(0f, 1f, -0.6f), P(0.52f, 0.1f, 0.5f), Vinyl);
            mesh.Hexahedron(P(-0.25f, 1.05f, -0.92f), P(0.25f, 1.05f, -0.92f), P(0.25f, 1.05f, -0.82f), P(-0.25f, 1.05f, -0.82f), P(0f, 0.36f, -0.05f), Vinyl);
            foreach (int side in new[] { -1, 1 })
            {
                // 排土板のレバーと、ペダル
                Vector3 grip = P(side * 0.4f, 1.17f, -0.12f);
                mesh.Tube(P(side * 0.4f, FloorHeight, -0.02f), grip, 0.012f, 4, Steel, Steel);
                mesh.Box(grip, P(0.04f, 0.07f, 0.04f), Rubber);
                mesh.Hexahedron(P(side * 0.13f - 0.05f, 0.78f, 0.25f), P(side * 0.13f + 0.05f, 0.78f, 0.25f), P(side * 0.13f + 0.05f, 0.78f, 0.27f),
                    P(side * 0.13f - 0.05f, 0.78f, 0.27f), P(0f, 0.13f, 0.06f), Steel);
            }
        }

        private static void AddDetails(AtlasMesh mesh)
        {
            // 部品のランプの台
            mesh.Box(P(0f, 1.105f, 0.76f), P(0.8f, 0.11f, 0.22f), Rubber);
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 light = LightPoint(side);
                mesh.Tube(light - P(0f, 0f, 0.2f), light - P(0f, 0f, 0.012f), 0.125f, 10, Rubber, Hole);
                mesh.Box(P(side * 0.62f, 0.8f, -1.615f), P(0.12f, 0.08f, 0.03f), TailGlass);
                // 扉の取っ手と蝶番、手すり
                mesh.Box(P(side * 0.7f, 1.2f, -0.86f), P(0.03f, 0.03f, 0.14f), Steel);
                mesh.Box(P(side * 0.7f, 1.16f, 0.2f), P(0.03f, 0.07f, 0.03f), Steel);
                mesh.Tube(P(side * 0.7f, 1.12f, 0.45f), P(side * 0.66f, 1.8f, 0.3f), 0.012f, 4, Steel, Steel);
                mesh.Box(P(side * 0.84f, 0.63f, -0.35f), P(0.2f, 0.02f, 0.5f), Steel);
                Side(mesh, side, P(side * 0.757f, 0.72f, 0.5f), P(side * 0.757f, 0.72f, 1.2f), P(side * 0.757f, 0.9f, 1.2f), P(side * 0.757f, 0.9f, 0.5f), Number);
            }
            // エンジンの空気穴、煙突、燃料の缶
            mesh.Quad(P(0.4f, HullTop + 0.008f, -1.16f), P(-0.4f, HullTop + 0.008f, -1.16f), P(-0.4f, HullTop + 0.008f, -1.54f), P(0.4f, HullTop + 0.008f, -1.54f), Grille);
            mesh.Tube(P(0.58f, 1f, -1.3f), P(0.58f, 1.82f, -1.3f), 0.045f, 7, Steel, Hole);
            mesh.Tube(P(0.58f, 1.2f, -1.3f), P(0.58f, 1.6f, -1.3f), 0.075f, 7, CleatSteel, CleatSteel);
            mesh.Box(P(-0.56f, 1.19f, -1.32f), P(0.18f, 0.32f, 0.3f), Rubber);
            mesh.Box(P(-0.56f, 1.39f, -1.36f), P(0.03f, 0.03f, 0.16f), Rubber);
            mesh.Tube(P(-0.56f, 1.34f, -1.22f), P(-0.56f, 1.4f, -1.2f), 0.03f, 6, Steel, Steel);
            mesh.Tube(P(-0.5f, CabTop + 0.05f, -0.05f), P(-0.5f, CabTop + 0.17f, -0.05f), 0.055f, 7, Beacon, Beacon);
            // 風の当たらない所に残った雪
            mesh.Box(P(0f, HullTop + 0.03f, -1.34f), P(0.7f, 0.05f, 0.3f), Snow);
        }

        /// <summary>前に突き出した、反った鉄の板。</summary>
        public static AtlasMesh BuildBlade()
        {
            const float Half = 1f;
            // 横から見た反り。x：前後、y：高さ
            Vector2[] curve = { new Vector2(2.05f, 0.03f), new Vector2(1.95f, 0.16f), new Vector2(1.92f, 0.36f), new Vector2(1.95f, 0.56f), new Vector2(2.02f, 0.68f) };
            const float Thickness = 0.03f;
            var mesh = new AtlasMesh();
            for (int i = 0; i + 1 < curve.Length; i++)
            {
                Vector2 low = curve[i], high = curve[i + 1];
                Rect front = i == curve.Length - 2 ? Stripes : Steel;
                foreach (int side in new[] { -1, 1 })
                {
                    float left = side < 0 ? 0f : Half, right = left - Half;
                    mesh.Quad(P(left, low.y, low.x), P(right, low.y, low.x), P(right, high.y, high.x), P(left, high.y, high.x), front);
                    mesh.Quad(P(right, low.y, low.x - Thickness), P(left, low.y, low.x - Thickness), P(left, high.y, high.x - Thickness), P(right, high.y, high.x - Thickness), Steel);
                    mesh.Quad(side < 0 ? P(-Half, low.y, low.x) : P(Half, low.y, low.x - Thickness), side < 0 ? P(-Half, low.y, low.x - Thickness) : P(Half, low.y, low.x),
                        side < 0 ? P(-Half, high.y, high.x - Thickness) : P(Half, high.y, high.x), side < 0 ? P(-Half, high.y, high.x) : P(Half, high.y, high.x - Thickness), Steel);
                }
            }
            Vector2 top = curve[curve.Length - 1];
            mesh.Quad(P(Half, top.y, top.x), P(-Half, top.y, top.x), P(-Half, top.y, top.x - Thickness), P(Half, top.y, top.x - Thickness), Steel);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Box(P(side * 0.32f, 0.34f, 1.68f), P(0.08f, 0.1f, 0.42f), Steel);
                mesh.Tube(P(side * 0.32f, 0.52f, 1.5f), P(side * 0.32f, 0.5f, 1.89f), 0.03f, 6, CleatSteel, CleatSteel);
                mesh.Box(P(side * 0.7f, 0.35f, 1.885f), P(0.05f, 0.5f, 0.05f), Steel);
            }
            return mesh;
        }

        /// <summary>キャタピラの、鉄の歯の内側にある黒い帯。</summary>
        public static AtlasMesh BuildBelt()
        {
            const int Steps = 40;
            const float Half = 0.2f;
            const float Thickness = 0.025f;
            var mesh = new AtlasMesh();
            for (int i = 0; i < Steps; i++)
            {
                Vector2 near = TrackLoop.PointAt(TrackLoop.Length * i / Steps, out Vector2 nearOut);
                Vector2 far = TrackLoop.PointAt(TrackLoop.Length * (i + 1) / Steps, out Vector2 farOut);
                Vector2 nearIn = near - nearOut * Thickness, farIn = far - farOut * Thickness;
                mesh.Quad(P(-Half, near.y, near.x), P(Half, near.y, near.x), P(Half, far.y, far.x), P(-Half, far.y, far.x), Belt);
                mesh.Quad(P(Half, nearIn.y, nearIn.x), P(-Half, nearIn.y, nearIn.x), P(-Half, farIn.y, farIn.x), P(Half, farIn.y, farIn.x), Belt);
                mesh.Quad(P(Half, near.y, near.x), P(Half, nearIn.y, nearIn.x), P(Half, farIn.y, farIn.x), P(Half, far.y, far.x), Belt);
                mesh.Quad(P(-Half, nearIn.y, nearIn.x), P(-Half, near.y, near.x), P(-Half, far.y, far.x), P(-Half, farIn.y, farIn.x), Belt);
            }
            return mesh;
        }

        /// <summary>キャタピラの、鉄の歯。動かす時はSnowcatTracksが、同じ順番で頂点を書き直す。</summary>
        public static AtlasMesh BuildCleats(float halfWidth)
        {
            var corners = new List<Vector3>();
            TrackLoop.WriteCleats(0f, halfWidth, corners);
            var mesh = new AtlasMesh();
            for (int i = 0; i < corners.Count; i += 4)
                mesh.Quad(corners[i], corners[i + 1], corners[i + 2], corners[i + 3], CleatSteel);
            return mesh;
        }

        /// <summary>半径1、幅1の車輪。x軸で回る。</summary>
        public static AtlasMesh BuildWheel()
        {
            var mesh = new AtlasMesh();
            mesh.Tube(P(-0.5f, 0f, 0f), P(0.5f, 0f, 0f), 1f, 12, Rubber, WheelDisc);
            return mesh;
        }

        /// <summary>前のライトのガラス。原点が真ん中で、前を向く。</summary>
        public static AtlasMesh BuildLens()
        {
            var mesh = new AtlasMesh();
            mesh.Tube(P(0f, 0f, -0.02f), P(0f, 0f, 0f), 0.115f, 10, Rubber, LensGlass);
            return mesh;
        }

        public static AtlasMesh BuildLamp()
        {
            var mesh = new AtlasMesh();
            mesh.Box(Vector3.zero, P(0.09f, 0.03f, 0.09f), Hole);
            return mesh;
        }

        /// <summary>ハンドル。原点が真ん中で、輪はxとyの向きに広がる。</summary>
        public static AtlasMesh BuildSteeringWheel()
        {
            const int Sides = 12;
            const float Radius = 0.17f;
            var mesh = new AtlasMesh();
            for (int i = 0; i < Sides; i++)
            {
                float from = i * 2f * Mathf.PI / Sides, to = (i + 1) * 2f * Mathf.PI / Sides;
                mesh.Tube(P(Mathf.Cos(from) * Radius, Mathf.Sin(from) * Radius, 0f), P(Mathf.Cos(to) * Radius, Mathf.Sin(to) * Radius, 0f), 0.014f, 5, Rubber, Rubber);
            }
            for (int i = 0; i < 3; i++)
            {
                float angle = Mathf.PI * (0.5f + i * 2f / 3f) + Mathf.PI;
                mesh.Tube(Vector3.zero, P(Mathf.Cos(angle) * Radius, Mathf.Sin(angle) * Radius, 0f), 0.011f, 4, Steel, Steel);
            }
            mesh.Tube(P(0f, 0f, -0.025f), P(0f, 0f, 0.02f), 0.038f, 8, Rubber, Rubber);
            return mesh;
        }

        // 右の面も左の面も、後ろから前の順に書けるようにする
        private static void Side(AtlasMesh mesh, int side, Vector3 backLow, Vector3 frontLow, Vector3 frontHigh, Vector3 backHigh, Rect area)
        {
            if (side > 0) mesh.Quad(backLow, frontLow, frontHigh, backHigh, area);
            else mesh.Quad(frontLow, backLow, backHigh, frontHigh, area);
        }

        private static Rect Part(Rect area, float ratio) => new Rect(area.x, area.y, area.width * ratio, area.height);

        // 絵の中の場所。左上から数えたドット。隣の絵がにじまないように、端を少し避ける
        private static Rect Area(int x, int y, int width, int height)
        {
            const float Size = 256f;
            const float Inset = 0.5f;
            return new Rect((x + Inset) / Size, 1f - (y + height - Inset) / Size, (width - Inset * 2f) / Size, (height - Inset * 2f) / Size);
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);
    }
}
