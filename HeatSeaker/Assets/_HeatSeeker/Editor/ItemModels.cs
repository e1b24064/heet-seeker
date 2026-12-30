using System.Linq;
using HeatSeeker.Fire;
using HeatSeeker.Items;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// アイテムの見た目。原点は、床に置いた時に床に付く所。手に持つ時は、-zの側がこちらを向く。
    /// 見た目だけを付け替えるので、持つ位置や当たり判定は変わらない。
    /// </summary>
    internal static class ItemModels
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Items/";
        private const string FlameName = "Flame";
        private const float PictureSide = 256f;

        private static readonly Rect CanLabel = Picture(0f, 0f, 64f, 64f);
        private static readonly Rect FrostedLabel = Picture(64f, 0f, 64f, 64f);
        private static readonly Rect CanLid = Picture(128f, 0f, 32f, 32f);
        private static readonly Rect FrostedLid = Picture(160f, 0f, 32f, 32f);
        private static readonly Rect Ice = Picture(192f, 0f, 64f, 64f);
        private static readonly Rect Bark = Picture(0f, 64f, 64f, 32f);
        private static readonly Rect SplitWood = Picture(64f, 64f, 64f, 32f);
        private static readonly Rect LogEnd = Picture(128f, 32f, 32f, 32f);
        private static readonly Rect Brass = Picture(160f, 32f, 32f, 32f);
        private static readonly Rect BatteryFront = Picture(128f, 64f, 64f, 64f);
        private static readonly Rect BatterySide = Picture(192f, 64f, 64f, 32f);
        private static readonly Rect BatteryTop = Picture(192f, 96f, 64f, 32f);
        private static readonly Rect JugLabel = Picture(0f, 96f, 64f, 48f);
        private static readonly Rect JugPlastic = Picture(64f, 96f, 64f, 64f);
        // 11ドット目に、ふたとの境目がある
        private static readonly Rect LighterBody = Picture(0f, 171f, 32f, 29f);
        private static readonly Rect LighterLid = Picture(0f, 160f, 32f, 11f);
        private static readonly Rect LighterSide = Picture(36f, 174f, 10f, 24f);
        private static readonly Rect Chimney = Picture(64f, 160f, 16f, 16f);
        private static readonly Rect Wheel = Picture(80f, 160f, 16f, 16f);
        private static readonly Rect Thread = Picture(96f, 160f, 32f, 32f);
        private static readonly Rect Ceramic = Picture(128f, 160f, 32f, 32f);
        private static readonly Rect Red = Picture(160f, 128f, 32f, 32f);
        private static readonly Rect Black = Picture(192f, 128f, 32f, 32f);
        private static readonly Rect Tag = Picture(224f, 128f, 32f, 32f);
        private static readonly Rect BeltTeeth = Picture(128f, 192f, 128f, 16f);
        private static readonly Rect BeltBack = Picture(128f, 208f, 128f, 16f);

        /// <summary>見た目を付け替える。</summary>
        public static void Dress(GameObject root, ItemKind kind)
        {
            foreach (Transform old in root.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(old.gameObject);
            if (kind == ItemKind.HandWarmer)
            {
                HandWarmerModel.Build(root);
                return;
            }
            if (kind == ItemKind.Brandy)
            {
                BrandyModel.Build(root);
                return;
            }
            AddPart(root, "Model", $"{kind}", Build(kind));
            if (kind == ItemKind.Lighter) AddLidAndFlame(root);
        }

        private static Transform AddPart(GameObject root, string name, string file, AtlasMesh mesh) =>
            SnowcatMenu.AddPart(root.transform, name, SnowcatMenu.SaveMeshAt($"{Folder}{file}.asset", mesh), PictureMaterial.Load(Folder + "M_Items.mat", Folder + "Items.png", hasMipmaps: false)).transform;

        internal static AtlasMesh Build(ItemKind kind)
        {
            var mesh = new AtlasMesh();
            switch (kind)
            {
                case ItemKind.Lighter: AddLighter(mesh); break;
                case ItemKind.Firewood: AddFirewood(mesh); break;
                case ItemKind.Key: AddKey(mesh); break;
                case ItemKind.Battery: AddBattery(mesh); break;
                case ItemKind.GlowPlug: AddGlowPlug(mesh); break;
                case ItemKind.Antifreeze: AddJug(mesh); break;
                case ItemKind.DriveBelt: AddBelt(mesh); break;
                case ItemKind.FrozenCan: AddCan(mesh, isFrozen: true); break;
                case ItemKind.WarmCan: AddCan(mesh, isFrozen: false); break;
                default: throw new System.ArgumentOutOfRangeException(nameof(kind), kind, "見た目を決めていないアイテム");
            }
            return mesh;
        }

        // ---- ライター ----

        private const float LighterWidth = 0.034f;
        private const float LighterHeight = 0.044f;
        private const float LighterThick = 0.013f;

        // ふたは動くので、別の部品にする。閉じた時に、芯の囲いとやすりがふたの中に収まる
        private static void AddLighter(AtlasMesh mesh)
        {
            const float Width = LighterWidth, Height = LighterHeight, Thick = LighterThick;
            Box(mesh, P(0f, Height / 2f, 0f), P(Width, Height, Thick), Quaternion.identity, LighterBody, LighterSide);
            Box(mesh, P(0.003f, Height + 0.007f, 0f), P(0.02f, 0.014f, 0.0095f), Quaternion.identity, Chimney, Chimney);
            mesh.Tube(P(0.0123f, Height + 0.0095f, -0.0035f), P(0.0123f, Height + 0.0095f, 0.0035f), 0.0042f, 8, Wheel, Wheel);
        }

        // 閉じた向きで作る。原点は、本体の左の角にあるちょうつがい
        internal static AtlasMesh BuildLighterLid()
        {
            const float Tall = 0.017f, Rim = 0.0015f;
            var mesh = new AtlasMesh();
            Box(mesh, P(LighterWidth / 2f, Tall / 2f, 0f), P(LighterWidth, Tall, LighterThick), Quaternion.identity, LighterLid, LighterSide);
            // 開けた時に見える、中の暗いくぼみ。閉じている間は、本体に隠れる
            Face(mesh, P(LighterWidth / 2f, -0.0002f, 0f), Vector3.left * (LighterWidth / 2f - Rim), Vector3.forward * (LighterThick / 2f - Rim), Black);
            return mesh;
        }

        private static void AddLidAndFlame(GameObject root)
        {
            Transform lid = AddPart(root, "Lid", "LighterLid", BuildLighterLid());
            lid.localPosition = P(-LighterWidth / 2f, LighterHeight, 0f);

            Transform flame = new GameObject(FlameName).transform;
            flame.SetParent(root.transform, false);
            flame.localPosition = P(0.003f, 0.057f, 0f);
            flame.localScale = P(0.009f, 0.032f, 0.009f);
            FireplaceModel.AddTongue(flame, forward: -1f);
            flame.gameObject.AddComponent<FlameTongue>();
            flame.gameObject.SetActive(false);

            var shown = root.GetComponent<LighterFlame>();
            if (shown == null) shown = root.AddComponent<LighterFlame>();
            UiParts.Assign(shown, "_flame", flame.gameObject);
            UiParts.Assign(shown, "_lid", lid);
        }

        // ---- 薪 ----

        // 丸太を4つに割った1本。皮を上にして転がっている
        private static void AddFirewood(AtlasMesh mesh)
        {
            const float Half = 0.18f, Radius = 0.088f;
            const int Arc = 4;
            var random = new System.Random(4);
            Vector2 core = new Vector2(0.004f, 0.012f);
            var rim = new Vector2[2, Arc + 1];
            for (int end = 0; end < 2; end++)
                for (int i = 0; i <= Arc; i++)
                {
                    float angle = Mathf.Lerp(12f, 104f, i / (float)Arc) * Mathf.Deg2Rad, reach = Radius * Mathf.Lerp(0.9f, 1.06f, (float)random.NextDouble());
                    rim[end, i] = new Vector2(core.x - 0.03f + Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach - 0.006f);
                }
            for (int end = 0; end < 2; end++)
            {
                rim[end, 0].y = 0.004f;
                rim[end, Arc].x = -0.052f;
            }

            Vector2 heart = new Vector2(-0.048f, 0f);
            for (int i = 0; i < Arc; i++)
                mesh.Quad(L(-Half, rim[0, i]), L(Half, rim[1, i]), L(Half, rim[1, i + 1]), L(-Half, rim[0, i + 1]), new Rect(Bark.x, Bark.y + Bark.height * i / Arc, Bark.width, Bark.height / Arc));
            mesh.Quad(L(Half, heart), L(-Half, heart), L(-Half, rim[0, Arc]), L(Half, rim[1, Arc]), SplitWood);
            mesh.Quad(L(-Half, heart), L(Half, heart), L(Half, rim[1, 0]), L(-Half, rim[0, 0]), SplitWood);
            for (int end = 0; end < 2; end++)
                for (int i = 0; i < Arc; i++)
                {
                    float x = end == 0 ? -Half : Half;
                    float from = i / (float)Arc, step = 1f / Arc;
                    var part = new Rect(LogEnd.x + LogEnd.width * from, LogEnd.y, LogEnd.width * step, LogEnd.height);
                    if (end == 0) mesh.Quad(L(x, heart), L(x, heart), L(x, rim[end, i]), L(x, rim[end, i + 1]), part);
                    else mesh.Quad(L(x, heart), L(x, heart), L(x, rim[end, i + 1]), L(x, rim[end, i]), part);
                }
        }

        // 長い向きをxに寝かせる
        private static Vector3 L(float along, Vector2 point) => new Vector3(along, point.y, -point.x);

        // ---- 鍵 ----

        private static void AddKey(AtlasMesh mesh)
        {
            const float Y = 0.005f;
            mesh.Tube(P(0f, Y, -0.012f), P(0f, Y, 0.058f), 0.0038f, 6, Brass, Brass);
            foreach (float z in new[] { -0.009f, -0.003f }) mesh.Tube(P(0f, Y, z - 0.0015f), P(0f, Y, z + 0.0015f), 0.0062f, 6, Brass, Brass);
            // 歯
            Box(mesh, P(0.0105f, Y, 0.046f), P(0.015f, 0.004f, 0.005f), Quaternion.identity, Brass, Brass);
            Box(mesh, P(0.0125f, Y, 0.0385f), P(0.019f, 0.004f, 0.005f), Quaternion.identity, Brass, Brass);
            Box(mesh, P(0.006f, Y, 0.0425f), P(0.006f, 0.004f, 0.013f), Quaternion.identity, Brass, Brass);
            // 輪の持ち手
            Ring(mesh, P(0f, Y, -0.031f), 0.0165f, 0.003f, 12);
            Box(mesh, P(0f, Y, -0.031f), P(0.0035f, 0.0035f, 0.032f), Quaternion.identity, Brass, Brass);
            // 革の札
            Ring(mesh, P(0f, Y, -0.053f), 0.0075f, 0.0012f, 8);
            Quaternion lean = Quaternion.Euler(0f, 14f, 0f);
            var center = P(-0.005f, 0.0035f, -0.08f);
            Box(mesh, center, P(0.034f, 0.0035f, 0.046f), lean, Tag, Tag);
            Vector3 right = lean * Vector3.right * 0.017f, up = lean * Vector3.forward * 0.023f;
            foreach (int side in new[] { 1, -1 })
            {
                Vector3 face = center + Vector3.up * (side * 0.002f), across = right * side;
                mesh.Quad(face - across - up, face + across - up, face + across + up, face - across + up, Tag);
            }
        }

        private static void Ring(AtlasMesh mesh, Vector3 center, float radius, float thick, int sides)
        {
            for (int i = 0; i < sides; i++)
                mesh.Tube(center + Around(i, sides) * radius, center + Around(i + 1, sides) * radius, thick, 4, Brass, Brass);
        }

        private static Vector3 Around(int index, int sides)
        {
            float angle = 2f * Mathf.PI * index / sides;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        // ---- 除雪車の部品 ----

        private static void AddBattery(AtlasMesh mesh)
        {
            Box(mesh, P(0f, 0.072f, 0f), P(0.218f, 0.144f, 0.138f), Quaternion.identity, BatteryFront, BatterySide);
            Box(mesh, P(0f, 0.148f, 0f), P(0.23f, 0.014f, 0.15f), Quaternion.identity, BatterySide, BatterySide);
            mesh.Quad(P(-0.115f, 0.1555f, -0.075f), P(0.115f, 0.1555f, -0.075f), P(0.115f, 0.1555f, 0.075f), P(-0.115f, 0.1555f, 0.075f), BatteryTop);
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 0.082f;
                mesh.Tube(P(x, 0.154f, 0.045f), P(x, 0.161f, 0.045f), 0.017f, 8, side < 0 ? Red : Black, side < 0 ? Red : Black);
                mesh.Tube(P(x, 0.16f, 0.045f), P(x, 0.181f, 0.045f), 0.0095f, 8, Thread, CanLid);
            }
            // 持ち手のひも
            foreach (int side in new[] { -1, 1 }) Box(mesh, P(side * 0.07f, 0.167f, -0.03f), P(0.022f, 0.004f, 0.03f), Quaternion.Euler(0f, 0f, side * -32f), Black, Black);
            Box(mesh, P(0f, 0.176f, -0.03f), P(0.125f, 0.004f, 0.03f), Quaternion.identity, Black, Black);
        }

        private static void AddGlowPlug(AtlasMesh mesh)
        {
            const float Y = 0.013f;
            // 後ろから、端子、六角、ねじ、発熱する棒
            float[] ends = { -0.06f, -0.048f, -0.044f, -0.034f, -0.032f, -0.016f, -0.012f, 0.03f, 0.036f, 0.085f };
            Tube(mesh, Y, ends[0], ends[1], 0.0036f, Thread);
            Tube(mesh, Y, ends[1], ends[2], 0.0065f, Brass);
            Tube(mesh, Y, ends[2], ends[3], 0.007f, Ceramic);
            mesh.Tube(P(0f, Y, ends[4]), P(0f, Y, ends[5]), 0.013f, 6, LighterSide, CanLid);
            Tube(mesh, Y, ends[5], ends[6], 0.0105f, Brass);
            Tube(mesh, Y, ends[6], ends[7], 0.0085f, Thread);
            Tube(mesh, Y, ends[7], ends[8], 0.006f, LighterSide);
            Tube(mesh, Y, ends[8], ends[9], 0.0038f, Black);
            Tube(mesh, Y, ends[3], ends[4], 0.0085f, Brass);
        }

        private static void Tube(AtlasMesh mesh, float y, float from, float to, float radius, Rect picture) =>
            mesh.Tube(P(0f, y, from), P(0f, y, to), radius, 8, picture, picture);

        private static void AddJug(AtlasMesh mesh)
        {
            // 肩から上が細くなる、四角いボトル
            var low = new Vector2(0.08f, 0.05f);
            Vector2[] sizes = { low * 0.94f, low, low, new Vector2(0.066f, 0.04f), new Vector2(0.032f, 0.026f) };
            float[] heights = { 0f, 0.012f, 0.17f, 0.2f, 0.222f };
            float[] shifts = { 0f, 0f, 0f, 0.006f, 0.036f };
            for (int i = 0; i + 1 < heights.Length; i++)
            {
                Vector3[] a = Corners(shifts[i], heights[i], sizes[i]), b = Corners(shifts[i + 1], heights[i + 1], sizes[i + 1]);
                for (int side = 0; side < 4; side++) mesh.Quad(a[side], a[(side + 1) % 4], b[(side + 1) % 4], b[side], JugPlastic);
            }
            foreach (int side in new[] { -1, 1 })
            {
                float z = side * 0.0508f;
                mesh.Quad(P(side * 0.068f, 0.035f, z), P(-side * 0.068f, 0.035f, z), P(-side * 0.068f, 0.14f, z), P(side * 0.068f, 0.14f, z), JugLabel);
            }
            mesh.Tube(P(0.036f, 0.22f, 0f), P(0.036f, 0.246f, 0f), 0.02f, 8, JugPlastic, JugPlastic);
            mesh.Tube(P(0.036f, 0.243f, 0f), P(0.036f, 0.272f, 0f), 0.026f, 10, BeltTeeth, Black);
            // 持ち手は、首の下から肩へ回る
            mesh.Tube(P(0.02f, 0.226f, 0f), P(-0.05f, 0.238f, 0f), 0.0105f, 6, JugPlastic, JugPlastic);
            mesh.Tube(P(-0.046f, 0.24f, 0f), P(-0.066f, 0.185f, 0f), 0.0105f, 6, JugPlastic, JugPlastic);
        }

        // 手前から見て左下、右下、奥の右、奥の左
        private static Vector3[] Corners(float x, float y, Vector2 half) => new[]
        {
            P(x - half.x, y, -half.y), P(x + half.x, y, -half.y), P(x + half.x, y, half.y), P(x - half.x, y, half.y),
        };

        // 使い込んで、少しゆがんだ輪。外側は平らで、内側に溝がある
        private static void AddBelt(AtlasMesh mesh)
        {
            const int Segments = 22;
            const float Tall = 0.032f, Thick = 0.016f;
            for (int i = 0; i < Segments; i++)
            {
                Vector3 a = OnBelt(i, Segments), b = OnBelt(i + 1, Segments);
                Vector3 inA = a - OutOf(i, Segments) * Thick, inB = b - OutOf(i + 1, Segments) * Thick, up = Vector3.up * Tall;
                float from = i % 4 / 4f;
                Rect back = Part(BeltBack, from, 0.25f), teeth = Part(BeltTeeth, from, 0.25f);
                mesh.Quad(b, a, a + up, b + up, back);
                mesh.Quad(inA, inB, inB + up, inA + up, teeth);
                mesh.Quad(a + up, inA + up, inB + up, b + up, Black);
                mesh.Quad(b, inB, inA, a, Black);
            }
        }

        private static Vector3 OnBelt(int index, int count)
        {
            float angle = 2f * Mathf.PI * index / count, bend = 1f + 0.07f * Mathf.Sin(angle * 2f + 0.6f) + 0.03f * Mathf.Sin(angle * 3f);
            return OutOf(index, count) * (0.113f * bend);
        }

        private static Vector3 OutOf(int index, int count) => Around(index % count, count);

        private static Rect Part(Rect picture, float from, float length) => new Rect(picture.x + picture.width * from, picture.y, picture.width * length, picture.height);

        // ---- 缶コーヒー ----

        private static void AddCan(AtlasMesh mesh, bool isFrozen)
        {
            const int Sides = 12;
            Rect label = isFrozen ? FrostedLabel : CanLabel, lid = isFrozen ? FrostedLid : CanLid;
            float[] heights = { 0f, 0.004f, 0.1f, 0.105f }, radii = { 0.023f, 0.027f, 0.027f, 0.0235f }, rows = { 0f, 0.05f, 0.95f, 1f };
            for (int ring = 0; ring + 1 < heights.Length; ring++)
                for (int i = 0; i < Sides; i++)
                {
                    var part = new Rect(label.x + label.width * i / Sides, label.y + label.height * rows[ring], label.width / Sides, label.height * (rows[ring + 1] - rows[ring]));
                    mesh.Quad(OnCan(i, Sides, heights[ring], radii[ring]), OnCan(i + 1, Sides, heights[ring], radii[ring]),
                        OnCan(i + 1, Sides, heights[ring + 1], radii[ring + 1]), OnCan(i, Sides, heights[ring + 1], radii[ring + 1]), part);
                }
            mesh.Tube(P(0f, 0.1f, 0f), P(0f, 0.1046f, 0f), 0.0238f, Sides, lid, lid);
            if (!isFrozen) return;

            // 片側に張り付いた氷
            var random = new System.Random(7);
            foreach (Vector4 lump in new[] { new Vector4(0.018f, 0.014f, 0.012f, 0.018f), new Vector4(0.024f, 0.036f, 0.006f, 0.012f), new Vector4(-0.02f, 0.01f, 0.014f, 0.015f), new Vector4(-0.006f, 0.1f, 0.012f, 0.013f), new Vector4(0.012f, 0.098f, 0.016f, 0.011f) })
                AddLump(mesh, random, lump, lump.w);
            for (int i = 0; i < 4; i++)
            {
                Vector3 top = OnCan(i * 2 + 1, Sides, 0.098f, 0.0275f);
                float length = Mathf.Lerp(0.018f, 0.042f, (float)random.NextDouble());
                mesh.Loft(new[] { top, top + Vector3.down * (length * 0.5f), top + Vector3.down * length }, new[] { Vector2.one * 0.0042f, Vector2.one * 0.0028f, Vector2.one * 0.0002f }, Vector3.forward, 5, Ice);
            }
        }

        // 角度0が+xで、手前（-z）は4分の3の所に来る。ラベルの絵は、手前と奥で1つずつ
        private static Vector3 OnCan(int index, int sides, float y, float radius) => Around(index, sides) * radius + Vector3.up * y;

        private static void AddLump(AtlasMesh mesh, System.Random random, Vector3 center, float size)
        {
            const int Rows = 4, Sides = 6;
            var points = new Vector3[Rows + 1, Sides];
            for (int row = 0; row <= Rows; row++)
                for (int i = 0; i < Sides; i++)
                {
                    float tilt = Mathf.PI * row / Rows, reach = row == 0 || row == Rows ? 1f : Mathf.Lerp(0.78f, 1.15f, (float)random.NextDouble());
                    points[row, i] = center + (Around(i, Sides) * Mathf.Sin(tilt) + Vector3.down * Mathf.Cos(tilt)) * (size * reach);
                }
            for (int row = 0; row < Rows; row++)
                for (int i = 0; i < Sides; i++)
                {
                    int next = (i + 1) % Sides;
                    mesh.Quad(points[row, i], points[row, next], points[row + 1, next], points[row + 1, i], new Rect(Ice.x + Ice.width * i / Sides, Ice.y + Ice.height * row / Rows, Ice.width / Sides, Ice.height / Rows));
                }
        }

        // ---- 部品 ----

        // 前と後ろに同じ絵、ほかの面に別の絵を貼った箱
        private static void Box(AtlasMesh mesh, Vector3 center, Vector3 size, Quaternion turn, Rect face, Rect side)
        {
            Vector3 right = turn * Vector3.right * (size.x / 2f), up = turn * Vector3.up * (size.y / 2f), front = turn * Vector3.forward * (size.z / 2f);
            Face(mesh, center - front, right, up, face);
            Face(mesh, center + front, -right, up, face);
            Face(mesh, center + right, front, up, side);
            Face(mesh, center - right, -front, up, side);
            Face(mesh, center + up, right, front, side);
            Face(mesh, center - up, -right, front, side);
        }

        private static void Face(AtlasMesh mesh, Vector3 center, Vector3 right, Vector3 up, Rect picture) =>
            mesh.Quad(center - right - up, center + right - up, center + right + up, center - right + up, picture);

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static Rect Picture(float x, float y, float width, float height) =>
            new Rect(x / PictureSide, 1f - (y + height) / PictureSide, width / PictureSide, height / PictureSide);
    }
}
