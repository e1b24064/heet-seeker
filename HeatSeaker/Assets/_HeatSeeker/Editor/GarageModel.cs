using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// ガレージの内装の形。原点はシャッターの付いた壁の真ん中（厚みの中心）の床で、+zが部屋の内側。
    /// 部屋は7.5m四方で、壁の表面は中心から0.05の所にある。ゲーム中とエンディングで、同じ物を使う。
    /// </summary>
    internal static class GarageModel
    {
        public const float Size = 7.5f;
        public const float Height = 3f;

        private const float Half = Size / 2f - WallFace;
        private const float WallFace = 0.05f;
        private const float DoorHalf = 1.5f;
        private const float DoorHeight = 2.5f;
        private const int Rows = 9;
        private const float Row = DoorHeight / Rows;
        // シャッターの板の、壁の中心からの距離
        private const float SlatZ = 0.09f;
        // 雪の山の、横と奥の分け方
        private const int SnowAcross = 18;
        private const int SnowDeep = 9;

        private static readonly Rect Wood = Area(0, 0, 128, 64);
        private static readonly Rect Pegboard = Area(128, 0, 64, 64);
        private static readonly Rect ShelfMetal = Area(192, 0, 64, 64);
        private static readonly Rect Cardboard = Area(0, 64, 64, 64);
        private static readonly Rect RedPaint = Area(64, 64, 64, 64);
        private static readonly Rect Tread = Area(128, 64, 64, 64);
        private static readonly Rect ExtinguisherLabel = Area(192, 64, 32, 64);
        private static readonly Rect OilCan = Area(224, 64, 32, 64);
        private static readonly Rect Sign = Area(0, 128, 128, 64);
        private static readonly Rect FuseBox = Area(128, 128, 64, 64);
        private static readonly Rect Steel = Area(192, 128, 64, 64);
        private static readonly Rect DarkSteel = Area(64, 192, 64, 64);
        private static readonly Rect LampTube = Area(128, 192, 64, 64);
        private static readonly Rect GreenPaint = Area(192, 192, 64, 64);

        /// <summary>床。絵は、部屋全体で1枚。</summary>
        public static AtlasMesh BuildFloor()
        {
            const int Cells = 6;
            var mesh = new AtlasMesh();
            for (int x = 0; x < Cells; x++)
            {
                for (int z = 0; z < Cells; z++)
                {
                    float left = Lerp(x, Cells), right = Lerp(x + 1, Cells), near = Lerp(z, Cells) + Half + WallFace, far = Lerp(z + 1, Cells) + Half + WallFace;
                    mesh.Quad(P(left, 0f, near), P(right, 0f, near), P(right, 0f, far), P(left, 0f, far), new Rect(x / (float)Cells, z / (float)Cells, 1f / Cells, 1f / Cells));
                }
            }
            return mesh;
        }

        /// <summary>天井の板。</summary>
        public static AtlasMesh BuildCeiling()
        {
            const int Cells = 4;
            var mesh = new AtlasMesh();
            for (int x = 0; x < Cells; x++)
            {
                for (int z = 0; z < Cells; z++)
                {
                    float left = Lerp(x, Cells), right = Lerp(x + 1, Cells), near = Lerp(z, Cells) + Half + WallFace, far = Lerp(z + 1, Cells) + Half + WallFace;
                    mesh.Quad(P(right, Height, near), P(left, Height, near), P(left, Height, far), P(right, Height, far), new Rect(x * 0.93f, z * 0.93f, 0.93f, 0.93f));
                }
            }
            return mesh;
        }

        private static float Lerp(int index, int count) => -Half + Half * 2f * index / count;

        /// <summary>シャッターの付いた壁の、シャッター以外の所。絵は、横2m、縦3mで1枚。</summary>
        public static AtlasMesh BuildShutterWall()
        {
            const float Frame = 1.6f;
            const float Housing = 2.68f;
            const float Z = WallFace + 0.012f;
            var mesh = new AtlasMesh();
            Panel(mesh, Half, Frame, 0f, Height, Z);
            Panel(mesh, -Frame, -Half, 0f, Height, Z);
            Panel(mesh, Frame, -Frame, Housing, Height, Z);
            return mesh;
        }

        // 部屋の中から見るので、+xが左になる
        private static void Panel(AtlasMesh mesh, float left, float right, float bottom, float top, float z) =>
            mesh.Quad(P(left, bottom, z), P(right, bottom, z), P(right, top, z), P(left, top, z),
                new Rect(-left / 2f, bottom / Height, (left - right) / 2f, (top - bottom) / Height));

        /// <summary>動かない小物。梁、点かない照明、消火器、看板、配電盤、滑車。</summary>
        public static AtlasMesh BuildFixtures()
        {
            var mesh = new AtlasMesh();
            foreach (float z in new[] { 1.4f, 3.75f, 6.1f })
            {
                foreach (float x in new[] { -2.8f, -0.95f, 0.95f, 2.8f })
                    mesh.Box(P(x, Height - 0.1f, z), P(1.86f, 0.2f, 0.16f), Wood);
            }
            foreach (float x in new[] { -1.9f, 1.9f })
            {
                mesh.Box(P(x, 2.72f, 3.1f), P(0.2f, 0.06f, 1.3f), Steel);
                foreach (int side in new[] { -1, 1 }) mesh.Tube(P(x + side * 0.05f, 2.67f, 2.5f), P(x + side * 0.05f, 2.67f, 3.7f), 0.02f, 6, LampTube, LampTube);
                foreach (float z in new[] { 2.6f, 3.6f }) mesh.Box(P(x, 2.86f, z), P(0.02f, 0.26f, 0.02f), DarkSteel);
            }

            // シャッターの両脇の壁。家具が前に来ても、当たらない厚みにする
            mesh.Quad(P(-1.95f, 1.45f, 0.075f), P(-2.75f, 1.45f, 0.075f), P(-2.75f, 1.85f, 0.075f), P(-1.95f, 1.85f, 0.075f), Sign);
            mesh.Box(P(2.1f, 1.5f, 0.11f), P(0.36f, 0.5f, 0.1f), Steel);
            mesh.Quad(P(2.28f, 1.25f, 0.162f), P(1.92f, 1.25f, 0.162f), P(1.92f, 1.75f, 0.162f), P(2.28f, 1.75f, 0.162f), FuseBox);
            mesh.Tube(P(2.1f, 1.75f, 0.1f), P(2.1f, 2.98f, 0.1f), 0.022f, 6, Steel, Steel);
            mesh.Tube(P(2.1f, 2.75f, 0.1f), P(1.7f, 2.75f, 0.1f), 0.022f, 6, Steel, Steel);
            AddExtinguisher(mesh, P(-1.8f, 0.95f, 0.15f));

            // 梁から下がった、エンジンを吊る滑車と鎖
            Vector3 hoist = P(1.15f, 2.72f, 6.1f);
            mesh.Box(hoist, P(0.16f, 0.2f, 0.2f), RedPaint);
            foreach (int side in new[] { -1, 1 })
            {
                for (int i = 0; i < 5; i++)
                    mesh.Box(hoist + P(side * 0.05f, -0.15f - i * 0.075f, 0f), i % 2 == 0 ? P(0.012f, 0.07f, 0.032f) : P(0.032f, 0.07f, 0.012f), DarkSteel);
            }
            mesh.Box(hoist + P(0f, -0.53f, 0f), P(0.14f, 0.05f, 0.05f), DarkSteel);
            return mesh;
        }

        private static void AddExtinguisher(AtlasMesh mesh, Vector3 foot)
        {
            mesh.Tube(foot, foot + Vector3.up * 0.42f, 0.075f, 8, ExtinguisherLabel, RedPaint);
            mesh.Tube(foot + Vector3.up * 0.42f, foot + Vector3.up * 0.5f, 0.03f, 6, DarkSteel, DarkSteel);
            mesh.Box(foot + P(0.03f, 0.52f, 0f), P(0.13f, 0.03f, 0.03f), DarkSteel);
            mesh.Tube(foot + P(-0.05f, 0.47f, 0f), foot + P(-0.09f, 0.2f, 0.05f), 0.012f, 5, Tread, Tread);
        }

        /// <summary>シャッターの枠と、巻き上げる箱。絵は除雪車と同じ物。</summary>
        public static AtlasMesh BuildShutterFrame()
        {
            var mesh = new AtlasMesh();
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Box(P(side * 1.56f, 0.65f, 0.1f), P(0.12f, 1.3f, 0.1f), SnowcatModel.Steel);
                mesh.Box(P(side * 1.56f, 1.92f, 0.1f), P(0.12f, 1.24f, 0.1f), SnowcatModel.Steel);
            }
            for (int i = 0; i < 4; i++) mesh.Box(P(-1.215f + 0.81f * i, 2.56f, 0.16f), P(0.81f, 0.3f, 0.22f), SnowcatModel.Shutter);
            return mesh;
        }

        /// <summary>壊れたシャッター。上の5段は残り、その下はちぎれて傾いている。絵は除雪車と同じ物。</summary>
        public static AtlasMesh BuildShutter()
        {
            var mesh = new AtlasMesh();
            for (int row = Rows - 5; row < Rows; row++)
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = -1.125f + 0.75f * i;
                    mesh.Box(P(x, (row + 0.5f) * Row + 0.015f, SlatZ), P(0.75f, Row - 0.04f, 0.03f), SnowcatModel.Shutter);
                    mesh.Box(P(x, row * Row + 0.01f, SlatZ), P(0.75f, 0.05f, 0.012f), SnowcatModel.Rubber);
                }
            }
            // ちぎれて垂れ下がった板。左、右、左下
            Hanging(mesh, P(1.48f, 1.02f, 0.1f), P(0.22f, 0.78f, 0.2f), 0.26f);
            Hanging(mesh, P(0.12f, 0.7f, 0.24f), P(-0.32f, 0.98f, 0.12f), 0.24f);
            Hanging(mesh, P(-0.55f, 0.72f, 0.22f), P(-1.48f, 1.0f, 0.1f), 0.26f);
            Hanging(mesh, P(1.48f, 0.55f, 0.12f), P(0.86f, 0.38f, 0.34f), 0.24f);
            Hanging(mesh, P(-1.12f, 0.12f, 0.36f), P(-1.48f, 0.3f, 0.1f), 0.25f);
            Hanging(mesh, P(1.48f, 0.05f, 0.1f), P(1.2f, 0.02f, 0.28f), 0.3f);
            return mesh;
        }

        // 左右の端を渡して、間を少しくぼませた板
        private static void Hanging(AtlasMesh mesh, Vector3 left, Vector3 right, float height)
        {
            Vector3 middle = Vector3.Lerp(left, right, 0.55f) + P(0f, -0.03f, 0.06f);
            Vector3 up = P(0.02f, height, -0.02f);
            mesh.Sheet(left, middle, middle + up * 0.92f, left + up, SnowcatModel.Shutter);
            mesh.Sheet(middle, right, right + up * 0.75f, middle + up * 0.92f, SnowcatModel.Shutter);
        }

        /// <summary>シャッターの前に吹き寄せられた雪。絵は館の外の雪と同じ物で、2mで1枚。</summary>
        public static AtlasMesh BuildSnow()
        {
            var mesh = new AtlasMesh();
            for (int x = 0; x < SnowAcross; x++)
            {
                for (int z = 0; z < SnowDeep; z++)
                {
                    Vector3 a = OnSnow(x, z), b = OnSnow(x + 1, z), c = OnSnow(x + 1, z + 1), d = OnSnow(x, z + 1);
                    mesh.Quad(a, b, c, d, new Rect(a.x / 2f, a.z / 2f, (b.x - a.x) / 2f, (d.z - a.z) / 2f));
                }
            }
            return mesh;
        }

        private static Vector3 OnSnow(int column, int line)
        {
            const float HalfWidth = 2.7f;
            const float Reach = 2.1f;
            float across = column / (float)SnowAcross * 2f - 1f, deep = line / (float)SnowDeep;
            float x = across * HalfWidth, z = WallFace + 0.01f + deep * deep * Reach;
            float edge = Mathf.Clamp((1f - Mathf.Abs(across)) * 3f, 0f, 1f) * (1f - deep);
            float height = 0.46f * Mathf.Exp(-z * 1.5f) * (1.15f - 0.55f * across * across) + 0.1f * Mathf.PerlinNoise(x * 1.7f + 9f, z * 1.9f + 4f);
            // 端は床の下まで下げて、床の絵の雪となじませる
            return P(x, height * edge - 0.012f, z);
        }

        /// <summary>作業台。原点は床の真ん中で、+zが手前。右の3分の2は、物を置けるように空けておく。</summary>
        public static AtlasMesh BuildWorkbench(float width, float depth)
        {
            const float Top = 0.9f;
            float half = width / 2f, back = -depth / 2f;
            var mesh = new AtlasMesh();
            for (int i = 0; i < 2; i++) mesh.Box(P((i - 0.5f) * half, Top - 0.03f, 0f), P(half, 0.06f, depth), Wood);
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Box(P(x * (half - 0.05f), Top / 2f - 0.03f, z * (depth / 2f - 0.05f)), P(0.08f, Top - 0.06f, 0.08f), Wood);
            mesh.Box(P(0f, 0.2f, 0f), P(width - 0.12f, 0.04f, depth - 0.08f), Wood);
            mesh.Box(P(0f, 0.78f, depth / 2f - 0.03f), P(width - 0.2f, 0.1f, 0.03f), Wood);

            // 壁の工具掛けと、工具
            mesh.Box(P(0f, 1.55f, back + 0.015f), P(width - 0.1f, 0.7f, 0.03f), Pegboard);
            float wall = back + 0.045f;
            for (int i = 0; i < 4; i++)
            {
                float x = 0.62f - i * 0.13f, length = 0.34f - i * 0.05f;
                mesh.Box(P(x, 1.8f - length / 2f, wall), P(0.028f, length, 0.014f), Steel);
                mesh.Box(P(x, 1.8f, wall), P(0.065f, 0.05f, 0.016f), Steel);
                mesh.Box(P(x, 1.8f - length, wall), P(0.055f, 0.045f, 0.016f), Steel);
            }
            mesh.Box(P(-0.08f, 1.56f, wall), P(0.03f, 0.36f, 0.03f), Wood);
            mesh.Box(P(-0.08f, 1.75f, wall + 0.01f), P(0.17f, 0.06f, 0.05f), DarkSteel);
            mesh.Hexahedron(P(-0.62f, 1.5f, wall - 0.004f), P(-0.28f, 1.62f, wall - 0.004f), P(-0.28f, 1.62f, wall + 0.004f), P(-0.62f, 1.5f, wall + 0.004f), P(0.01f, 0.07f, 0f), Steel);
            mesh.Box(P(-0.68f, 1.52f, wall), P(0.12f, 0.12f, 0.025f), Wood);

            // 万力と工具箱と缶
            mesh.Box(P(-half + 0.16f, 0.94f, depth * 0.2f), P(0.16f, 0.08f, 0.2f), DarkSteel);
            foreach (float z in new[] { 0.12f, 0.27f }) mesh.Box(P(-half + 0.16f, 1.03f, z), P(0.17f, 0.12f, 0.045f), DarkSteel);
            mesh.Tube(P(-half + 0.16f, 1.0f, 0.27f), P(-half + 0.16f, 1.0f, 0.4f), 0.016f, 6, Steel, Steel);
            mesh.Tube(P(-half + 0.07f, 1.0f, 0.39f), P(-half + 0.25f, 1.0f, 0.39f), 0.009f, 5, Steel, Steel);
            mesh.Box(P(-0.5f, 0.99f, -0.14f), P(0.34f, 0.18f, 0.18f), RedPaint);
            mesh.Box(P(-0.5f, 1.1f, -0.14f), P(0.18f, 0.03f, 0.03f), DarkSteel);
            mesh.Tube(P(-0.24f, Top, -0.2f), P(-0.24f, Top + 0.15f, -0.2f), 0.05f, 8, OilCan, Steel);

            // 下の段の、燃料の缶、段ボール、古いタイヤ
            mesh.Box(P(0.55f, 0.4f, -0.04f), P(0.34f, 0.36f, 0.18f), GreenPaint);
            mesh.Box(P(0.55f, 0.6f, -0.04f), P(0.16f, 0.03f, 0.03f), DarkSteel);
            mesh.Box(P(0.05f, 0.36f, -0.02f), P(0.42f, 0.28f, 0.34f), Cardboard);
            AddTire(mesh, P(-0.52f, 0.22f, 0f), 0.24f);
            return mesh;
        }

        /// <summary>金属の棚。原点は床の真ん中で、+zが手前。物を置く2か所は、空けておく。</summary>
        public static AtlasMesh BuildShelf(float width, float depth)
        {
            const float Tall = 1.9f;
            const int Shelves = 4;
            float half = width / 2f;
            var mesh = new AtlasMesh();
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Box(P(x * (half - 0.02f), Tall / 2f, z * (depth / 2f - 0.02f)), P(0.04f, Tall, 0.04f), ShelfMetal);
            mesh.Box(P(0f, Tall / 2f, -depth / 2f + 0.01f), P(width - 0.04f, Tall, 0.01f), ShelfMetal);
            for (int i = 0; i < Shelves; i++)
                mesh.Box(P(0f, Mathf.Clamp(Tall * i / (Shelves - 1), 0.02f, Tall - 0.02f), 0f), P(width - 0.02f, 0.035f, depth - 0.01f), ShelfMetal);

            mesh.Box(P(-0.28f, 0.2f, 0f), P(0.46f, 0.32f, 0.32f), Cardboard);
            AddTire(mesh, P(0.3f, 0.04f, 0f), 0.19f);
            AddTire(mesh, P(0.31f, 0.18f, 0.01f), 0.185f);
            mesh.Box(P(-0.38f, 0.8f, -0.02f), P(0.3f, 0.3f, 0.28f), Cardboard);
            foreach (float x in new[] { -0.14f, -0.02f }) mesh.Tube(P(x, 0.65f, -0.08f), P(x, 0.82f, -0.08f), 0.05f, 8, OilCan, Steel);
            foreach (float x in new[] { 0.12f, 0.25f, 0.38f }) mesh.Tube(P(x, 1.285f, -0.06f), P(x, 1.45f, -0.06f), 0.052f, 8, OilCan, Steel);
            mesh.Tube(P(0.5f, 1.285f, 0.04f), P(0.5f, 1.4f, 0.04f), 0.04f, 8, RedPaint, Steel);
            mesh.Box(P(0.24f, 2.02f, 0f), P(0.5f, 0.24f, 0.3f), Cardboard);
            mesh.Box(P(-0.3f, 1.98f, 0.02f), P(0.3f, 0.16f, 0.2f), GreenPaint);
            return mesh;
        }

        // 横に寝かせたタイヤ
        private static void AddTire(AtlasMesh mesh, Vector3 foot, float radius)
        {
            mesh.Tube(foot, foot + Vector3.up * 0.13f, radius, 10, Tread, Tread);
            mesh.Tube(foot + Vector3.up * 0.125f, foot + Vector3.up * 0.133f, radius * 0.52f, 10, DarkSteel, DarkSteel);
        }

        // 絵の中の場所。左上から数えたドット。隣の絵がにじまないように、端を少し避ける
        private static Rect Area(int x, int y, int width, int height)
        {
            const float Pixels = 256f;
            const float Inset = 0.5f;
            return new Rect((x + Inset) / Pixels, 1f - (y + height - Inset) / Pixels, (width - Inset * 2f) / Pixels, (height - Inset * 2f) / Pixels);
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);
    }
}
