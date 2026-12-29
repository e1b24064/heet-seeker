using UnityEngine;
using static HeatSeeker.Editor.FurniturePicture;
using Skin = HeatSeeker.Editor.FurnitureSkin;

namespace HeatSeeker.Editor
{
    /// <summary>棚、箪笥、机など、木で作った家具の見た目。</summary>
    internal static class StorageLooks
    {
        public static void ConsoleTable(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.8f;
            mesh.Box(Skin.Mahogany, 0f, H - 0.018f, 0f, w, 0.036f, d);
            mesh.Box(Skin.Mahogany, 0f, H - 0.1f, 0f, w - 0.09f, 0.13f, d - 0.07f);
            foreach (int side in new[] { -1, 1 }) Drawer(mesh, MahoganyDrawer, side * 0.26f, H - 0.1f, (d - 0.07f) / 2f, 0.46f, 0.1f);
            Legs(mesh, Skin.Mahogany, w / 2f - 0.07f, d / 2f - 0.06f, H - 0.16f, 0.03f);
            mesh.Box(Skin.Mahogany, 0f, 0.16f, 0f, w - 0.18f, 0.025f, d - 0.12f);
        }

        public static void Sideboard(FurnitureMesh mesh, float w, float d)
        {
            const float H = 1f;
            Case(mesh, Skin.Mahogany, w, d, 0.09f, H);
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 0.5f;
                Drawer(mesh, MahoganyDrawer, x, 0.84f, d / 2f - 0.02f, 0.46f, 0.15f);
                Door(mesh, Skin.Mahogany, MahoganyPanel, x, 0.43f, d / 2f - 0.02f, 0.46f, 0.6f, i == 2 ? -1 : 1);
            }
            foreach (int side in new[] { -1, 1 }) Column(mesh, side * (w / 2f - 0.025f), 0.1f, 0.95f, d / 2f - 0.01f);
            Feet(mesh, w, d);
            mesh.Box(Skin.Mahogany, 0f, H + 0.05f, -d / 2f + 0.015f, w * 0.92f, 0.1f, 0.03f);
        }

        /// <summary>上は、皿の見えるガラス戸。</summary>
        public static void Cabinet(FurnitureMesh mesh, float w, float d)
        {
            const float H = 2f;
            mesh.Box(Skin.Mahogany, 0f, 0.05f, 0f, w, 0.1f, d);
            mesh.Box(Skin.Mahogany, 0f, 0.43f, 0f, w - 0.03f, 0.68f, d - 0.03f);
            mesh.Box(Skin.Mahogany, 0f, 0.79f, 0f, w, 0.04f, d);
            mesh.Box(Skin.Mahogany, 0f, 1.35f, -0.02f, w - 0.06f, 1.1f, d - 0.09f);
            Cornice(mesh, w, d, H);
            float front = (d - 0.09f) / 2f - 0.02f;
            foreach (int side in new[] { -1, 1 })
            {
                Door(mesh, Skin.Mahogany, MahoganyPanel, side * 0.28f, 0.44f, d / 2f - 0.015f, 0.54f, 0.62f, -side);
                float x = side * 0.275f;
                mesh.Front(Dishes, x, 1.36f, front + 0.002f, 0.46f, 0.96f);
                Frame(mesh, Skin.Mahogany, x, 1.36f, front, 0.54f, 1.04f, 0.045f);
                mesh.Box(Skin.Mahogany, x, 1.36f, front + 0.012f, 0.016f, 0.96f, 0.014f);
                foreach (float y in new[] { 1.2f, 1.52f }) mesh.Box(Skin.Mahogany, x, y, front + 0.012f, 0.46f, 0.016f, 0.014f);
                mesh.Knob(side * 0.03f, 1.3f, front + 0.025f);
            }
        }

        /// <summary>流しの付いた、台所の台。</summary>
        public static void Counter(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.95f;
            mesh.Box(Skin.DarkWood, 0f, 0.05f, -0.03f, w - 0.02f, 0.1f, d - 0.08f);
            mesh.Box(Skin.Enamel, 0f, 0.5f, -0.01f, w - 0.02f, 0.8f, d - 0.04f);
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 0.54f;
                Door(mesh, Skin.Enamel, WhitePanel, x, 0.43f, d / 2f - 0.03f, 0.5f, 0.62f, i % 2 == 0 ? 1 : -1);
                mesh.Panel(Skin.Enamel, WhitePanel, x, 0.83f, d / 2f - 0.03f, 0.5f, 0.13f);
                mesh.Knob(x, 0.83f, d / 2f - 0.012f);
            }
            // 天板は、流しの所だけ空ける
            const float Left = 0.24f, Right = 0.78f, Back = -0.2f, Front = 0.2f, Thick = 0.04f, Y = H - Thick / 2f;
            mesh.Box(Skin.Marble, (-w / 2f + Left) / 2f, Y, 0f, Left + w / 2f, Thick, d);
            mesh.Box(Skin.Marble, (w / 2f + Right) / 2f, Y, 0f, w / 2f - Right, Thick, d);
            mesh.Box(Skin.Marble, (Left + Right) / 2f, Y, (-d / 2f + Back) / 2f, Right - Left, Thick, d / 2f + Back);
            mesh.Box(Skin.Marble, (Left + Right) / 2f, Y, (d / 2f + Front) / 2f, Right - Left, Thick, d / 2f - Front);
            mesh.Box(Skin.Steel, (Left + Right) / 2f, H - 0.03f, 0f, Right - Left, 0.012f, Front - Back);
            mesh.Box(Skin.Marble, 0f, H + 0.05f, -d / 2f + 0.01f, w, 0.1f, 0.02f);
            Tap(mesh, (Left + Right) / 2f, H, Back - 0.05f, 0.16f);
            // 使いかけの鍋
            mesh.Turned(Skin.Steel, -1.0f + 0.0f, -0.18f, 9, V(H, 0.085f), V(H + 0.1f, 0.095f), V(H + 0.105f, 0.1f), V(H + 0.115f, 0.06f), V(H + 0.13f, 0.012f));
        }

        public static void KitchenIsland(FurnitureMesh mesh, float w, float d)
        {
            const float H = 1.05f;
            mesh.Box(Skin.Oak, 0f, H - 0.035f, 0f, w, 0.07f, d);
            mesh.Box(Skin.Oak, 0f, H - 0.17f, 0f, w - 0.1f, 0.2f, d - 0.1f);
            for (int i = 0; i < 3; i++)
                foreach (int side in new[] { 1, -1 })
                {
                    if (side > 0) Drawer(mesh, OakDrawer, (i - 1) * 0.46f, H - 0.17f, (d - 0.1f) / 2f, 0.42f, 0.16f);
                    if (side < 0 || i != 1) Pan(mesh, (i - 1) * 0.42f + side * 0.03f, side * 0.14f, 0.2525f, 0.105f + 0.008f * i, 0.09f + 0.03f * i);
                }
            Legs(mesh, Skin.Oak, w / 2f - 0.08f, d / 2f - 0.08f, H - 0.27f, 0.042f);
            mesh.Box(Skin.Oak, 0f, 0.235f, 0f, w - 0.1f, 0.035f, d - 0.1f);
        }

        public static void Shelf(FurnitureMesh mesh, float w, float d, float h, int shelves)
        {
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Box(Skin.Steel, x * (w / 2f - 0.02f), h / 2f, z * (d / 2f - 0.02f), 0.035f, h, 0.035f);
            foreach (int side in new[] { -1, 1 })
            {
                // 後ろの筋交い
                Quaternion lean = Quaternion.Euler(0f, 0f, side * 32f);
                mesh.Block(Skin.Steel, new Vector3(0f, h * 0.5f, -d / 2f + 0.012f - side * 0.004f), new Vector3(0.025f, 2.1f, 0.006f), lean);
            }
            for (int i = 0; i < shelves; i++)
            {
                float y = Mathf.Clamp(h * i / (shelves - 1), 0.02f, h - 0.02f);
                mesh.Box(Skin.Steel, 0f, y, 0f, w, 0.04f, d);
            }
            // アイテムを置く所（左の3段目、右の2段目）は空けておく
            float second = h / (shelves - 1) + 0.02f, third = second * 2f - 0.02f;
            mesh.Turned(Skin.Steel, -0.42f, -0.02f, 8, V(second, 0.08f), V(second + 0.2f, 0.08f));
            Jar(mesh, LabelRed, -0.24f, second, 0.02f, 0.055f, 0.15f);
            Jar(mesh, LabelYellow, -0.1f, second, -0.06f, 0.05f, 0.18f);
            Jar(mesh, LabelGreen, 0.46f, third, 0f, 0.06f, 0.2f);
            Jar(mesh, LabelBlue, 0.3f, third, -0.05f, 0.05f, 0.14f);
            Jar(mesh, LabelRed, 0.18f, third, 0.03f, 0.045f, 0.12f);
            mesh.Box(Skin.Oak, -0.25f, 0.19f, 0f, 0.46f, 0.3f, 0.32f);
            mesh.Front(CrateSide, -0.25f, 0.19f, 0.161f, 0.46f, 0.3f);
            mesh.Soft(Skin.Linen, 0.28f, 0.15f, 0f, 0.42f, 0.22f, 0.3f, 0.07f);
        }

        public static void Crates(FurnitureMesh mesh, float w, float d)
        {
            Crate(mesh, 0f, 0.3f, 0f, w, 0.6f, d, 0f);
            Crate(mesh, 0.05f, 0.85f, 0f, w * 0.75f, 0.5f, d * 0.8f, 4f);
        }

        private static void Crate(FurnitureMesh mesh, float x, float y, float z, float w, float h, float d, float angle)
        {
            Quaternion turn = Quaternion.Euler(0f, angle, 0f);
            var center = new Vector3(x, y, z);
            mesh.Block(Skin.Oak, center, new Vector3(w - 0.04f, h - 0.01f, d - 0.04f), turn);
            foreach (int side in new[] { 1, -1 })
            {
                foreach (float at in new[] { 0f, 90f })
                {
                    Quaternion face = turn * Quaternion.Euler(0f, at + (side > 0 ? 0f : 180f), 0f);
                    float width = at == 0f ? w : d, depth = at == 0f ? d : w;
                    Vector3 front = face * Vector3.forward * (depth / 2f - 0.018f), right = face * Vector3.left * (width / 2f - 0.02f), up = Vector3.up * (h / 2f - 0.005f);
                    mesh.Mesh.Quad(center + front - right - up, center + front + right - up, center + front + right + up, center + front - right + up, CrateSide);
                    foreach (int end in new[] { 1, -1 })
                        mesh.Block(Skin.Oak, center + front + Vector3.up * (end * (h / 2f - 0.04f)), new Vector3(width - 0.03f, 0.075f, 0.026f), face);
                }
            }
            mesh.Block(Skin.Oak, center + Vector3.up * (h / 2f - 0.01f), new Vector3(w, 0.02f, d), turn);
        }

        public static void Bookshelf(FurnitureMesh mesh, float w, float d, float h, int shelves)
        {
            mesh.Box(Skin.Mahogany, 0f, 0.04f, 0f, w, 0.08f, d);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Box(Skin.Mahogany, side * (w / 2f - 0.02f), h / 2f, 0f, 0.04f, h - 0.02f, d - 0.02f);
                Column(mesh, side * (w / 2f - 0.025f), 0.09f, h - 0.1f, d / 2f - 0.02f);
            }
            mesh.Box(Skin.DarkWood, 0f, h / 2f, -d / 2f + 0.01f, w - 0.04f, h - 0.04f, 0.02f);
            Cornice(mesh, w, d, h);
            float step = (h - 0.14f) / (shelves - 1);
            for (int i = 0; i < shelves - 1; i++)
            {
                float y = 0.08f + i * step;
                mesh.Box(Skin.Mahogany, 0f, y, -0.005f, w - 0.08f, 0.03f, d - 0.03f);
                Rect books = i % 2 == 0 ? BooksA : BooksB;
                float tall = step * 0.8f, width = w - 0.09f, front = d * 0.16f;
                // 段ごとに、奥へ押し込まれた所を作る
                float split = 0.38f + 0.1f * (i * 3 % 4);
                Row(mesh, books, -width / 2f, width * split, y + 0.015f, tall, front, 0f, split);
                Row(mesh, books, -width / 2f + width * split, width * (1f - split), y + 0.015f, tall, front - 0.045f, split, 1f);
                mesh.Box(Skin.DarkWood, 0f, y + 0.015f + tall * 0.35f, (front - 0.05f - d / 2f) / 2f, width, tall * 0.7f, d / 2f + front - 0.06f);
            }
        }

        private static void Row(FurnitureMesh mesh, Rect books, float left, float width, float y, float tall, float front, float from, float to)
        {
            // 前から見ると+xが左なので、絵の左右も合わせる
            var part = new Rect(books.x + books.width * (1f - to), books.y, books.width * (to - from), books.height);
            mesh.Front(part, left + width / 2f, y + tall / 2f, front, width, tall);
        }

        public static void Desk(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.78f;
            mesh.Box(Skin.Mahogany, 0f, H - 0.022f, 0f, w, 0.044f, d);
            mesh.Top(LeatherTop, 0f, H + 0.0015f, 0f, w - 0.16f, d - 0.16f);
            float wide = w * 0.26f;
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * w * 0.36f;
                mesh.Box(Skin.Mahogany, x, 0.41f, 0f, wide, 0.69f, d * 0.88f);
                mesh.Box(Skin.Mahogany, x, 0.035f, 0f, wide + 0.03f, 0.07f, d * 0.92f);
                // 椅子に座る側は後ろ。前からは、羽目板が見える
                Door(mesh, Skin.Mahogany, MahoganyPanel, x, 0.41f, d * 0.44f, wide - 0.05f, 0.6f, 0);
            }
            mesh.Box(Skin.Mahogany, 0f, 0.46f, d * 0.38f, w * 0.47f, 0.56f, 0.03f);
            mesh.Front(MahoganyDrawer, 0f, 0.46f, d * 0.38f + 0.017f, w * 0.45f, 0.48f);
            // 緑の笠の、消えたランプ
            const float Z = -0.2f;
            mesh.Turned(Skin.Brass, 0f, Z, 10, V(H, 0.075f), V(H + 0.02f, 0.07f), V(H + 0.03f, 0.014f), V(H + 0.27f, 0.011f));
            mesh.Body(Skin.GreenGlass, 8, Vector3.up, new[] { new Vector3(-0.15f, H + 0.29f, Z + 0.03f), new Vector3(-0.149f, H + 0.29f, Z + 0.03f), new Vector3(0.149f, H + 0.29f, Z + 0.03f), new Vector3(0.15f, H + 0.29f, Z + 0.03f) },
                new[] { Vector2.one * 0.001f, new Vector2(0.06f, 0.045f), new Vector2(0.06f, 0.045f), Vector2.one * 0.001f });
            Book(mesh, 0.16f, H, -0.22f, LabelRed, Skin.Leather);
            Book(mesh, 0.165f, H + 0.035f, -0.215f, LabelBlue, Skin.Mahogany);
        }

        private static void Book(FurnitureMesh mesh, float x, float y, float z, Rect label, Skin cover)
        {
            mesh.Box(Skin.Ivory, x, y + 0.0175f, z, 0.15f, 0.025f, 0.2f);
            foreach (float at in new[] { 0.0025f, 0.0325f }) mesh.Box(cover, x, y + at, z, 0.16f, 0.005f, 0.21f);
            mesh.Box(cover, x + 0.078f, y + 0.0175f, z, 0.006f, 0.035f, 0.21f);
        }

        public static void Wardrobe(FurnitureMesh mesh, float w, float d)
        {
            const float H = 2.1f;
            mesh.Box(Skin.Mahogany, 0f, 0.05f, 0f, w, 0.1f, d);
            mesh.Box(Skin.Mahogany, 0f, 1.04f, -0.01f, w - 0.04f, 1.92f, d - 0.04f);
            Cornice(mesh, w, d, H);
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * w * 0.238f;
                mesh.Panel(Skin.Mahogany, MahoganyPanel, x, 1.45f, d / 2f - 0.03f, 0.63f, 0.98f);
                mesh.Panel(Skin.Mahogany, MahoganyPanel, x, 0.68f, d / 2f - 0.03f, 0.63f, 0.54f);
                mesh.Knob(side * 0.045f, 1.05f, d / 2f - 0.012f);
                Column(mesh, side * (w / 2f - 0.03f), 0.11f, H - 0.12f, d / 2f - 0.02f);
                Drawer(mesh, MahoganyDrawer, x, 0.25f, d / 2f - 0.03f, 0.63f, 0.24f);
            }
        }

        public static void Dresser(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.85f;
            Case(mesh, Skin.Mahogany, w, d, 0.09f, H);
            for (int row = 0; row < 3; row++)
                foreach (int side in new[] { -1, 1 })
                    Drawer(mesh, MahoganyDrawer, side * 0.255f, 0.21f + row * 0.235f, d / 2f - 0.02f, 0.48f, 0.21f);
            Feet(mesh, w, d);
            MirrorFrame(mesh, 0f, 1.27f, -d / 2f + 0.03f, 0.68f, 0.76f);
            foreach (int side in new[] { -1, 1 })
                mesh.Turned(Skin.Mahogany, side * 0.4f, -d / 2f + 0.045f, 6, V(H, 0.026f), V(H + 0.1f, 0.018f), V(H + 0.4f, 0.024f), V(H + 0.7f, 0.015f), V(H + 0.74f, 0.024f), V(H + 0.78f, 0.01f));
            // 香水の瓶
            mesh.Turned(Skin.GreenGlass, -0.3f, -0.05f, 7, V(H, 0.03f), V(H + 0.06f, 0.034f), V(H + 0.08f, 0.012f), V(H + 0.1f, 0.012f), V(H + 0.105f, 0.02f), V(H + 0.13f, 0.012f));
            mesh.Turned(Skin.Brass, -0.38f, 0.04f, 7, V(H, 0.022f), V(H + 0.05f, 0.026f), V(H + 0.06f, 0.01f), V(H + 0.09f, 0.012f));
        }

        public static void Workbench(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.9f;
            mesh.Box(Skin.Oak, 0f, H - 0.035f, 0f, w, 0.07f, d);
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Box(Skin.Oak, x * (w / 2f - 0.07f), (H - 0.07f) / 2f, z * (d / 2f - 0.07f), 0.09f, H - 0.07f, 0.09f);
            mesh.Box(Skin.Oak, 0f, 0.2f, 0f, w - 0.1f, 0.04f, d - 0.1f);
            mesh.Box(Skin.Oak, 0f, H - 0.13f, d / 2f - 0.05f, w - 0.2f, 0.12f, 0.03f);
            // 万力
            float vise = -w * 0.38f;
            mesh.Box(Skin.Steel, vise, H + 0.03f, d * 0.2f, 0.12f, 0.06f, 0.14f);
            foreach (float z in new[] { d * 0.2f - 0.04f, d * 0.2f + 0.07f }) mesh.Box(Skin.Steel, vise, H + 0.1f, z, 0.16f, 0.09f, 0.04f);
            mesh.Limb(Skin.Steel, 6, Vector3.up, new Vector4(vise, H + 0.06f, d * 0.2f + 0.08f, 0.014f), new Vector4(vise, H + 0.06f, d / 2f + 0.04f, 0.014f), new Vector4(vise, H + 0.06f, d / 2f + 0.041f, 0.001f));
            mesh.Box(Skin.Steel, vise, H + 0.06f, d / 2f + 0.03f, 0.18f, 0.014f, 0.014f);
            // 下の段の、缶と木箱
            Jar(mesh, LabelYellow, -0.5f, 0.22f, 0f, 0.09f, 0.22f);
            Jar(mesh, LabelRed, -0.28f, 0.22f, 0.05f, 0.075f, 0.17f);
            Crate(mesh, 0.38f, 0.39f, 0f, 0.6f, 0.33f, 0.4f, 0f);
            // 出したままの金づち
            mesh.Block(Skin.Oak, new Vector3(-0.32f, H + 0.014f, -0.12f), new Vector3(0.26f, 0.024f, 0.028f), Quaternion.Euler(0f, 24f, 0f));
            mesh.Block(Skin.Steel, new Vector3(-0.44f, H + 0.02f, -0.067f), new Vector3(0.036f, 0.036f, 0.11f), Quaternion.Euler(0f, 24f, 0f));
        }

        // ---- 部品 ----

        /// <summary>鏡と、木の縁。</summary>
        public static void MirrorFrame(FurnitureMesh mesh, float x, float y, float z, float w, float h)
        {
            mesh.Box(Skin.Mahogany, x, y, z - 0.012f, w, h, 0.02f);
            mesh.Front(Mirror, x, y, z, w - 0.06f, h - 0.06f);
            Frame(mesh, Skin.Mahogany, x, y, z - 0.008f, w, h, 0.045f);
        }

        /// <summary>四角い縁。</summary>
        public static void Frame(FurnitureMesh mesh, Skin skin, float x, float y, float z, float w, float h, float thick)
        {
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Box(skin, x + side * (w - thick) / 2f, y, z + 0.012f, thick, h, 0.028f);
                mesh.Box(skin, x, y + side * (h - thick) / 2f, z + 0.012f, w - thick * 2f, thick, 0.028f);
            }
        }

        /// <summary>蛇口。前へ曲がって、水の出る口が下を向く。</summary>
        public static void Tap(FurnitureMesh mesh, float x, float y, float z, float reach)
        {
            mesh.Limb(Skin.Brass, 6, Vector3.right, new Vector4(x, y, z, 0.02f), new Vector4(x, y + 0.14f, z, 0.014f), new Vector4(x, y + 0.2f, z + reach * 0.35f, 0.013f), new Vector4(x, y + 0.19f, z + reach * 0.8f, 0.013f), new Vector4(x, y + 0.14f, z + reach, 0.013f), new Vector4(x, y + 0.139f, z + reach, 0.001f));
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Turned(Skin.Brass, x + side * 0.09f, z, 6, V(y, 0.018f), V(y + 0.05f, 0.012f));
                mesh.Box(Skin.Ivory, x + side * 0.09f, y + 0.06f, z, 0.07f, 0.016f, 0.016f);
                mesh.Box(Skin.Ivory, x + side * 0.09f, y + 0.06f, z, 0.016f, 0.016f, 0.07f);
            }
        }

        private static void Case(FurnitureMesh mesh, Skin skin, float w, float d, float bottom, float h)
        {
            mesh.Box(skin, 0f, (bottom + h) / 2f - 0.01f, -0.01f, w - 0.03f, h - bottom - 0.04f, d - 0.04f);
            mesh.Box(skin, 0f, h - 0.018f, 0f, w, 0.036f, d);
            mesh.Box(skin, 0f, bottom + 0.02f, 0f, w - 0.01f, 0.04f, d - 0.01f);
        }

        private static void Cornice(FurnitureMesh mesh, float w, float d, float h)
        {
            mesh.Box(Skin.Mahogany, 0f, h - 0.085f, -0.005f, w - 0.02f, 0.05f, d - 0.02f);
            mesh.Box(Skin.Mahogany, 0f, h - 0.045f, 0f, w + 0.02f, 0.035f, d + 0.01f);
            mesh.Box(Skin.Mahogany, 0f, h - 0.014f, 0f, w + 0.05f, 0.028f, d + 0.03f);
        }

        private static void Drawer(FurnitureMesh mesh, Rect picture, float x, float y, float z, float w, float h)
        {
            mesh.Panel(Skin.Mahogany, picture, x, y, z, w, h);
            if (w < 0.4f) mesh.Knob(x, y, z + 0.018f);
            else foreach (int side in new[] { -1, 1 }) mesh.Knob(x + side * w * 0.27f, y, z + 0.018f);
        }

        /// <param name="knobSide">つまみの付く側。0なら付けない</param>
        private static void Door(FurnitureMesh mesh, Skin edge, Rect picture, float x, float y, float z, float w, float h, int knobSide)
        {
            mesh.Panel(edge, picture, x, y, z, w, h);
            if (knobSide != 0) mesh.Knob(x + knobSide * (w / 2f - 0.035f), y + h * 0.12f, z + 0.018f);
        }

        // 角に付ける、ろくろの半柱
        private static void Column(FurnitureMesh mesh, float x, float bottom, float top, float z)
        {
            float h = top - bottom;
            mesh.Turned(Skin.Mahogany, x, z, 6, V(bottom, 0.026f), V(bottom + 0.05f, 0.026f), V(bottom + 0.07f, 0.016f), V(bottom + h * 0.5f, 0.021f), V(top - 0.07f, 0.016f), V(top - 0.05f, 0.026f), V(top, 0.026f));
        }

        private static void Feet(FurnitureMesh mesh, float w, float d)
        {
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Turned(Skin.Mahogany, x * (w / 2f - 0.07f), z * (d / 2f - 0.07f), 7, V(0f, 0.022f), V(0.03f, 0.044f), V(0.07f, 0.044f), V(0.1f, 0.026f));
        }

        private static void Legs(FurnitureMesh mesh, Skin skin, float x, float z, float h, float r)
        {
            foreach (int sideX in new[] { -1, 1 })
                foreach (int sideZ in new[] { -1, 1 })
                    mesh.Turned(skin, sideX * x, sideZ * z, 6, V(0f, r * 0.7f), V(h * 0.06f, r * 1.05f), V(h * 0.12f, r * 0.6f), V(h * 0.45f, r * 0.85f), V(h * 0.72f, r * 1.15f), V(h * 0.76f, r * 0.7f), V(h * 0.8f, r * 1.3f), V(h, r * 1.3f));
        }

        private static void Jar(FurnitureMesh mesh, Rect label, float x, float y, float z, float r, float h)
        {
            const int Sides = 8;
            Vector3 low = new Vector3(x, y, z), high = new Vector3(x, y + h, z);
            mesh.Mesh.Loft(new[] { low, high, high + Vector3.up * 0.0005f }, new[] { Vector2.one * r, Vector2.one * r, Vector2.one * 0.001f }, Vector3.forward, Sides, new Rect(label.x, label.y, label.width, label.height * 3f));
            mesh.Turned(Skin.Steel, x, z, Sides, V(y + h, r * 0.86f), V(y + h + 0.014f, r * 0.86f));
        }

        // ふたのない、深い鍋
        private static void Pan(FurnitureMesh mesh, float x, float z, float y, float r, float h)
        {
            mesh.Turned(Skin.Steel, x, z, 9, V(y, r * 0.92f), V(y + h, r), V(y + h, r + 0.008f), V(y + h + 0.006f, r + 0.008f), V(y + h + 0.006f, r - 0.006f), V(y + 0.012f, r * 0.9f));
            foreach (int side in new[] { -1, 1 }) mesh.Box(Skin.Steel, x + side * (r + 0.018f), y + h * 0.8f, z, 0.036f, 0.012f, 0.05f);
        }

        private static Vector2 V(float height, float radius) => new Vector2(height, radius);
    }
}
