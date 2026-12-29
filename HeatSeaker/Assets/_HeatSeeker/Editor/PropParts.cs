using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>メモ、スイッチ、電池、割れたガラスなどの小物。1枚の絵を分け合う。</summary>
    internal static class PropParts
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Props/";
        private const float PictureSide = 128f;

        private static readonly Rect Paper = Picture(0f, 0f, 64f, 88f);
        private static readonly Rect PaperBack = Picture(68f, 92f, 32f, 32f);
        private static readonly Rect Plate = Picture(68f, 0f, 34f, 52f);
        private static readonly Rect PlateEdge = Picture(74f, 14f, 6f, 8f);
        private static readonly Rect Ivory = Picture(104f, 0f, 12f, 16f);
        private static readonly Rect Dark = Picture(118f, 0f, 8f, 8f);
        private static readonly Rect BatterySide = Picture(104f, 20f, 8f, 40f);
        private static readonly Rect BatteryEnd = Picture(112f, 20f, 16f, 16f);
        private static readonly Rect Glass = Picture(68f, 56f, 32f, 32f);
        private static readonly Rect GlassEdge = Picture(104f, 64f, 8f, 8f);

        /// <summary>形を保存して、親に付ける。</summary>
        public static Transform Add(Transform parent, string name, string file, AtlasMesh mesh) =>
            SnowcatMenu.AddPart(parent, name, SnowcatMenu.SaveMeshAt($"{Folder}{file}.asset", mesh),
                PictureMaterial.Load(Folder + "M_Props.mat", Folder + "Props.png", hasMipmaps: false)).transform;

        /// <summary>手帳から破った紙。真ん中に折り目があって、端が少し浮いている。原点は床に付く所。</summary>
        internal static AtlasMesh BuildNote()
        {
            const int Columns = 8, Rows = 6;
            var random = new System.Random(3);
            var torn = new float[Columns + 1];
            for (int i = 0; i <= Columns; i++) torn[i] = 0.006f + (float)random.NextDouble() * 0.012f;

            var mesh = new AtlasMesh();
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    float left = column / (float)Columns, right = (column + 1) / (float)Columns;
                    float near = row / (float)Rows, far = (row + 1) / (float)Rows;
                    Vector3 a = OnPaper(left, near, torn[column]), b = OnPaper(right, near, torn[column + 1]);
                    Vector3 c = OnPaper(right, far, torn[column + 1]), d = OnPaper(left, far, torn[column]);
                    mesh.Quad(a, b, c, d, Part(Paper, column, row, Columns, Rows));
                    mesh.Quad(b, a, d, c, Part(PaperBack, column, row, Columns, Rows));
                }
            }
            return mesh;
        }

        /// <param name="torn">上の端が、どれだけ短く破れているか（m）</param>
        private static Vector3 OnPaper(float across, float along, float torn)
        {
            const float Width = 0.16f, Length = 0.22f;
            float z = (along - 0.5f) * Length - (along >= 1f ? torn : 0f);
            float fold = Mathf.Abs(along - 0.5f) * 2f, corner = Mathf.Abs(across - 0.5f) * 2f;
            // 右の角の方が、大きくめくれている
            float height = 0.003f + 0.007f * fold + 0.012f * fold * fold * corner * corner * (across > 0.5f ? 1f : 0.35f);
            return new Vector3((across - 0.5f) * Width, height, z);
        }

        /// <summary>スイッチの板。原点は壁の表面で、+zが部屋の内側。</summary>
        internal static AtlasMesh BuildSwitchPlate()
        {
            const float Width = 0.085f, Height = 0.13f, Thick = 0.007f, Bevel = 0.004f;
            var mesh = new AtlasMesh();
            var back = new Vector2(Width, Height) / 2f;
            Vector2 front = back - Vector2.one * Bevel;
            mesh.Quad(At(front, 1, -1, Thick), At(front, -1, -1, Thick), At(front, -1, 1, Thick), At(front, 1, 1, Thick), Plate);
            // 斜めに落とした縁
            var corners = new[] { new Vector2(1, -1), new Vector2(-1, -1), new Vector2(-1, 1), new Vector2(1, 1) };
            for (int i = 0; i < 4; i++)
            {
                Vector2 p = corners[i], q = corners[(i + 1) % 4];
                mesh.Quad(At(back, p.x, p.y, 0f), At(back, q.x, q.y, 0f), At(front, q.x, q.y, Thick), At(front, p.x, p.y, Thick), PlateEdge);
            }
            var slot = new Vector2(0.007f, 0.019f);
            mesh.Quad(At(slot, 1, -1, Thick + 0.0006f), At(slot, -1, -1, Thick + 0.0006f), At(slot, -1, 1, Thick + 0.0006f), At(slot, 1, 1, Thick + 0.0006f), Dark);
            return mesh;
        }

        /// <summary>スイッチのつまみ。原点は軸で、+zへ伸びて先が太くなる。</summary>
        internal static AtlasMesh BuildSwitchLever()
        {
            var mesh = new AtlasMesh();
            Vector3[] rings = { new Vector3(0f, 0f, -0.006f), new Vector3(0f, 0f, 0.018f), new Vector3(0f, 0f, 0.026f), new Vector3(0f, 0f, 0.029f) };
            mesh.Loft(rings, new[] { V(0.0048f), V(0.0068f), V(0.0062f), V(0.0008f) }, Vector3.up, 6, Ivory);
            return mesh;
        }

        /// <summary>転がり出た電池。原点は真ん中で、+xの端に出っ張りがある。</summary>
        internal static AtlasMesh BuildBattery()
        {
            var mesh = new AtlasMesh();
            mesh.Tube(new Vector3(-0.0275f, 0f, 0f), new Vector3(0.0265f, 0f, 0f), 0.016f, 8, BatterySide, BatteryEnd);
            mesh.Tube(new Vector3(0.026f, 0f, 0f), new Vector3(0.03f, 0f, 0f), 0.0055f, 6, BatteryEnd, BatteryEnd);
            return mesh;
        }

        /// <summary>割れたガラスの、とがった破片。</summary>
        /// <param name="facing">表の向き。長さは1</param>
        internal static void AddShard(AtlasMesh mesh, Vector3 a, Vector3 b, Vector3 tip, Vector3 facing, float thick)
        {
            if (Vector3.Dot(Vector3.Cross(tip - a, b - a), facing) < 0f)
            {
                Vector3 other = a;
                a = b;
                b = other;
            }
            Vector3 middle = (a + b + tip) / 3f, back = facing * -thick, lift = facing * 0.0008f;
            mesh.Quad(a, b, tip, tip, Glass);
            var corners = new[] { a, b, tip };
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = corners[i], q = corners[(i + 1) % 3];
                mesh.Quad(p + back, q + back, q, p, GlassEdge);
                // 割れ口は厚みがあって、明るく光る
                mesh.Quad(p + lift, q + lift, Inward(q, middle, thick) + lift, Inward(p, middle, thick) + lift, GlassEdge);
            }
        }

        private static Vector3 Inward(Vector3 point, Vector3 middle, float thick) => point + (middle - point).normalized * (thick * 2.5f);

        private static Vector3 At(Vector2 half, float x, float y, float z) => new Vector3(half.x * x, half.y * y, z);

        private static Vector2 V(float radius) => Vector2.one * radius;

        private static Rect Part(Rect area, int column, int row, int columns, int rows) =>
            new Rect(area.x + area.width * column / columns, area.y + area.height * row / rows, area.width / columns, area.height / rows);

        private static Rect Picture(float x, float y, float width, float height) =>
            new Rect(x / PictureSide, 1f - (y + height) / PictureSide, width / PictureSide, height / PictureSide);
    }
}
