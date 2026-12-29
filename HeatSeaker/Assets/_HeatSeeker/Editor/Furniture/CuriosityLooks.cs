using System.Linq;
using UnityEngine;
using static HeatSeeker.Editor.FurniturePicture;
using Skin = HeatSeeker.Editor.FurnitureSkin;

namespace HeatSeeker.Editor
{
    /// <summary>剥製、時計、ピアノなど、館らしさを出す物の見た目。</summary>
    internal static class CuriosityLooks
    {
        /// <summary>コートと帽子の掛かった、帽子掛け。暗いと人影に見える。</summary>
        public static void CoatStand(FurnitureMesh mesh)
        {
            mesh.Turned(Skin.Mahogany, 0f, 0f, 7, V(0.16f, 0.04f), V(0.24f, 0.045f), V(0.3f, 0.024f), V(1f, 0.022f), V(1.5f, 0.026f), V(1.56f, 0.036f), V(1.62f, 0.022f), V(1.74f, 0.026f), V(1.78f, 0.012f));
            for (int i = 0; i < 4; i++)
            {
                Vector3 out1 = Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward;
                mesh.Limb(Skin.Mahogany, 5, Vector3.up, Ring(out1 * 0.02f + Vector3.up * 0.24f, 0.026f), Ring(out1 * 0.13f + Vector3.up * 0.17f, 0.022f), Ring(out1 * 0.22f + Vector3.up * 0.03f, 0.022f), Ring(out1 * 0.25f + Vector3.up * 0.02f, 0.02f), Ring(out1 * 0.251f + Vector3.up * 0.02f, 0.001f));
                mesh.Limb(Skin.Brass, 5, Vector3.right + Vector3.forward * 0.1f, Ring(out1 * 0.02f + Vector3.up * 1.58f, 0.011f), Ring(out1 * 0.11f + Vector3.up * 1.57f, 0.01f), Ring(out1 * 0.15f + Vector3.up * 1.64f, 0.01f), Ring(out1 * 0.15f + Vector3.up * 1.65f, 0.015f), Ring(out1 * 0.15f + Vector3.up * 1.66f, 0.001f));
            }
            // 肩から裾まで、人が着ているような厚みを残す
            Vector3[] coat = { P(0f, 1.6f, 0.03f), P(0f, 1.56f, 0.03f), P(0f, 1.48f, 0.03f), P(0f, 1.2f, 0.04f), P(0f, 0.95f, 0.03f), P(0f, 0.62f, 0.04f), P(0f, 0.55f, 0.04f), P(0f, 0.56f, 0.04f) };
            Vector2[] sizes = { S(0.06f, 0.05f), S(0.13f, 0.08f), S(0.21f, 0.105f), S(0.19f, 0.12f), S(0.18f, 0.11f), S(0.23f, 0.15f), S(0.235f, 0.155f), S(0.01f, 0.01f) };
            mesh.Round(Skin.Wool, 9, coat.Reverse().ToArray(), sizes.Reverse().ToArray());
            foreach (int side in new[] { -1, 1 })
                mesh.Limb(Skin.Wool, 6, Vector3.forward, new Vector4(side * 0.17f, 1.5f, 0.03f, 0.06f), new Vector4(side * 0.225f, 1.4f, 0.04f, 0.06f), new Vector4(side * 0.24f, 1.1f, 0.06f, 0.05f), new Vector4(side * 0.225f, 0.86f, 0.09f, 0.052f), new Vector4(side * 0.225f, 0.861f, 0.09f, 0.001f));
            mesh.Block(Skin.Wool, new Vector3(0f, 1.53f, 0.1f), new Vector3(0.2f, 0.1f, 0.04f), Quaternion.Euler(-20f, 0f, 0f));
            // 帽子
            mesh.Round(Skin.Wool, 10, new[] { P(0f, 1.72f, 0.02f), P(0f, 1.725f, 0.02f), P(0f, 1.735f, 0.02f), P(0f, 1.74f, 0.02f), P(0f, 1.84f, 0.02f), P(0f, 1.86f, 0.01f), P(0f, 1.84f, 0.01f) },
                new[] { S(0.02f, 0.02f), S(0.15f, 0.17f), S(0.15f, 0.17f), S(0.092f, 0.11f), S(0.082f, 0.095f), S(0.06f, 0.07f), S(0.01f, 0.01f) });
        }

        public static void GrandfatherClock(FurnitureMesh mesh, float w, float d)
        {
            mesh.Box(Skin.Mahogany, 0f, 0.04f, 0f, w, 0.08f, d);
            mesh.Box(Skin.Mahogany, 0f, 0.23f, 0f, w - 0.05f, 0.32f, d - 0.05f);
            mesh.Front(MahoganyDrawer, 0f, 0.23f, d / 2f - 0.024f, w - 0.13f, 0.24f);
            mesh.Box(Skin.Mahogany, 0f, 0.405f, 0f, w - 0.02f, 0.035f, d - 0.02f);
            // 胴の中は暗く、振り子だけが光る
            float trunk = w * 0.72f, front = d * 0.3f;
            mesh.Box(Skin.Mahogany, 0f, 0.99f, -d * 0.05f, trunk, 1.14f, d * 0.7f);
            mesh.Box(Skin.Lacquer, 0f, 0.99f, front + 0.002f, trunk - 0.1f, 1.0f, 0.006f);
            StorageLooks.Frame(mesh, Skin.Mahogany, 0f, 0.99f, front + 0.003f, trunk, 1.12f, 0.055f);
            mesh.Box(Skin.Brass, 0.03f, 1.12f, front + 0.009f, 0.012f, 0.72f, 0.006f);
            mesh.Limb(Skin.Brass, 10, Vector3.up, new Vector4(0.03f, 0.72f, front + 0.006f, 0.001f), new Vector4(0.03f, 0.72f, front + 0.007f, 0.072f), new Vector4(0.03f, 0.72f, front + 0.017f, 0.062f), new Vector4(0.03f, 0.72f, front + 0.018f, 0.001f));
            foreach (float x in new[] { -0.075f, 0.105f }) mesh.Turned(Skin.Brass, x, front + 0.022f, 7, V(0.86f + x, 0.018f), V(1.06f + x, 0.018f));
            foreach (int side in new[] { -1, 1 })
            {
                Pillar(mesh, side * (trunk / 2f + 0.012f), 0.43f, 1.54f, front + 0.012f, 0.022f);
                Pillar(mesh, side * (w / 2f - 0.045f), 1.62f, 1.98f, d / 2f - 0.04f, 0.018f);
            }
            mesh.Box(Skin.Mahogany, 0f, 1.58f, 0f, w, 0.05f, d);
            mesh.Box(Skin.Mahogany, 0f, 1.8f, -0.02f, w - 0.06f, 0.4f, d - 0.07f);
            mesh.Front(ClockFace, 0f, 1.8f, d / 2f - 0.053f, 0.36f, 0.36f);
            StorageLooks.Frame(mesh, Skin.Mahogany, 0f, 1.8f, d / 2f - 0.058f, 0.42f, 0.4f, 0.03f);
            mesh.Box(Skin.Mahogany, 0f, 2.005f, 0f, w + 0.02f, 0.035f, d + 0.02f);
            // 上の、割れた破風と玉飾り
            foreach (int side in new[] { -1, 1 })
                mesh.Block(Skin.Mahogany, new Vector3(side * 0.16f, 2.065f, d / 2f - 0.05f), new Vector3(0.25f, 0.05f, 0.05f), Quaternion.Euler(0f, 0f, -side * 17f));
            mesh.Turned(Skin.Brass, 0f, d / 2f - 0.05f, 8, V(2.02f, 0.02f), V(2.06f, 0.012f), V(2.08f, 0.03f), V(2.11f, 0.034f), V(2.14f, 0.02f), V(2.18f, 0.003f));
        }

        public static void Piano(FurnitureMesh mesh, float w, float d)
        {
            float back = -d / 2f, body = d * 0.56f;
            mesh.Box(Skin.Lacquer, 0f, 0.62f, back + body / 2f, w - 0.05f, 1.2f, body - 0.02f);
            mesh.Box(Skin.Lacquer, 0f, 1.235f, back + body / 2f, w, 0.03f, body + 0.02f);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Box(Skin.Lacquer, side * (w / 2f - 0.03f), 0.6f, back + body / 2f, 0.06f, 1.2f, body);
                mesh.Box(Skin.Lacquer, side * (w / 2f - 0.045f), 0.72f, d * 0.2f, 0.09f, 0.16f, d * 0.56f);
                mesh.Turned(Skin.Lacquer, side * (w / 2f - 0.06f), d * 0.41f, 8, V(0f, 0.03f), V(0.05f, 0.045f), V(0.1f, 0.028f), V(0.42f, 0.05f), V(0.56f, 0.05f), V(0.6f, 0.03f), V(0.64f, 0.05f));
                // 燭台の腕
                mesh.Limb(Skin.Brass, 5, Vector3.up, new Vector4(side * 0.5f, 1.0f, back + body, 0.012f), new Vector4(side * 0.5f, 0.98f, back + body + 0.08f, 0.01f), new Vector4(side * 0.5f, 1.01f, back + body + 0.11f, 0.01f));
                mesh.Turned(Skin.Brass, side * 0.5f, back + body + 0.11f, 7, V(1.0f, 0.012f), V(1.015f, 0.03f), V(1.025f, 0.028f));
                mesh.Turned(Skin.Wax, side * 0.5f, back + body + 0.11f, 6, V(1.02f, 0.012f), V(1.1f, 0.011f));
                mesh.Panel(Skin.Lacquer, Black, side * 0.35f, 0.33f, back + body - 0.01f, 0.62f, 0.42f);
            }
            mesh.Box(Skin.Lacquer, 0f, 0.655f, d * 0.2f, w - 0.1f, 0.07f, d * 0.52f);
            mesh.Box(Skin.Ivory, 0f, 0.705f, d * 0.29f, w - 0.2f, 0.03f, 0.16f);
            mesh.Top(PianoKeys, 0f, 0.7215f, d * 0.29f, w - 0.2f, 0.16f);
            mesh.Block(Skin.Lacquer, new Vector3(0f, 0.8f, d * 0.13f), new Vector3(w - 0.12f, 0.16f, 0.018f), Quaternion.Euler(-14f, 0f, 0f));
            // 開いたままの譜面
            mesh.Box(Skin.Lacquer, 0f, 0.93f, back + body + 0.02f, 0.7f, 0.02f, 0.05f);
            foreach (int side in new[] { -1, 1 }) mesh.Block(Skin.Ivory, new Vector3(side * 0.11f, 1.06f, back + body + 0.02f), new Vector3(0.21f, 0.26f, 0.004f), Quaternion.Euler(-9f, side * 5f, 0f));
            foreach (float x in new[] { -0.08f, 0f, 0.08f }) mesh.Box(Skin.Brass, x, 0.06f, back + body + 0.05f, 0.03f, 0.014f, 0.12f);
            Pile(mesh, -0.5f);
        }

        // 上に積んだ楽譜。真ん中は、アイテムを置くので空ける
        private static void Pile(FurnitureMesh mesh, float x)
        {
            mesh.Block(Skin.Leather, new Vector3(x, 1.265f, -0.13f), new Vector3(0.24f, 0.03f, 0.3f), Quaternion.Euler(0f, 8f, 0f));
            mesh.Block(Skin.Ivory, new Vector3(x + 0.01f, 1.287f, -0.13f), new Vector3(0.22f, 0.014f, 0.29f), Quaternion.Euler(0f, -5f, 0f));
        }

        private static Rect Black => Cut(Skin.Lacquer, 0.6f, 0.4f, Vector3.zero);

        /// <summary>蝶の標本を入れた、背の低い飾り棚。ガラスは描かず、真鍮の縁だけを見せる。</summary>
        public static void GlassCase(FurnitureMesh mesh, float w, float d)
        {
            mesh.Box(Skin.Mahogany, 0f, 0.04f, 0f, w, 0.08f, d);
            mesh.Box(Skin.Mahogany, 0f, 0.42f, 0f, w - 0.06f, 0.7f, d - 0.06f);
            mesh.Box(Skin.Mahogany, 0f, 0.79f, 0f, w, 0.04f, d);
            for (int i = 0; i < 2; i++)
                foreach (int side in new[] { -1, 1 })
                    Turn(mesh, side, MahoganyPanel, (i - 0.5f) * 0.6f, 0.42f, d / 2f - 0.028f, 0.56f, 0.62f);
            mesh.Box(Skin.Cloth, 0f, 0.815f, 0f, w - 0.08f, 0.01f, d - 0.08f);
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int z in new[] { -1, 1 }) mesh.Box(Skin.Brass, x * (w / 2f - 0.02f), 0.965f, z * (d / 2f - 0.02f), 0.022f, 0.31f, 0.022f);
                for (int row = 0; row < 2; row++)
                {
                    // 手前と奥のどちらからも見えるように、背中合わせに立てかける
                    int side = row == 0 ? 1 : -1;
                    Quaternion lean = Quaternion.Euler(-38f, side > 0 ? 0f : 180f, 0f);
                    var center = new Vector3(x * 0.29f, 0.93f, side * 0.13f);
                    mesh.Block(Skin.DarkWood, center, new Vector3(0.46f, 0.26f, 0.02f), lean);
                    Vector3 right = lean * Vector3.left * 0.22f, up = lean * Vector3.up * 0.12f, front = center + lean * Vector3.forward * 0.0115f;
                    mesh.Mesh.Quad(front - right - up, front + right - up, front + right + up, front - right + up, Butterflies);
                }
            }
            mesh.Box(Skin.Mahogany, 0f, 1.135f, 0f, w, 0.03f, d);
        }

        // 前と後ろのどちらにも貼る
        private static void Turn(FurnitureMesh mesh, int side, Rect picture, float x, float y, float z, float w, float h)
        {
            if (side > 0) mesh.Front(picture, x, y, z, w, h);
            else mesh.Mesh.Quad(P(x - w / 2f, y - h / 2f, -z), P(x + w / 2f, y - h / 2f, -z), P(x + w / 2f, y + h / 2f, -z), P(x - w / 2f, y + h / 2f, -z), picture);
        }

        /// <summary>立ち上がって襲いかかる、熊の剥製。暗いとGuestと見間違える高さにする。</summary>
        public static void StuffedBear(FurnitureMesh mesh, float w, float d)
        {
            mesh.Box(Skin.Mahogany, 0f, 0.025f, 0f, w, 0.05f, d);
            mesh.Box(Skin.Mahogany, 0f, 0.085f, 0f, w - 0.06f, 0.07f, d - 0.06f);
            mesh.Box(Skin.Brass, 0f, 0.075f, d / 2f - 0.026f, 0.2f, 0.045f, 0.008f);
            const float Floor = 0.12f;
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Body(Skin.Fur, 8, Vector3.forward, new[] { P(side * 0.2f, Floor, 0.02f), P(side * 0.2f, 0.2f, 0.01f), P(side * 0.19f, 0.36f, -0.02f), P(side * 0.17f, 0.6f, 0f), P(side * 0.13f, 0.84f, 0f) },
                    new[] { S(0.1f, 0.11f), S(0.1f, 0.11f), S(0.115f, 0.13f), S(0.155f, 0.18f), S(0.15f, 0.17f) });
                mesh.Soft(Skin.Fur, side * 0.2f, Floor + 0.05f, 0.13f, 0.2f, 0.1f, 0.26f, 0.04f);
                Claws(mesh, new Vector3(side * 0.2f, Floor + 0.045f, 0.25f), Vector3.right * 0.042f, new Vector3(0f, -0.03f, 0.06f), 0.013f);
            }
            mesh.Body(Skin.Fur, 10, Vector3.forward, new[] { P(0f, 0.62f, 0f), P(0f, 0.72f, 0f), P(0f, 0.95f, 0.03f), P(0f, 1.2f, 0.02f), P(0f, 1.4f, -0.01f), P(0f, 1.55f, -0.01f), P(0f, 1.67f, 0.01f), P(0f, 1.8f, 0.02f) },
                new[] { S(0.12f, 0.1f), S(0.26f, 0.2f), S(0.3f, 0.245f), S(0.29f, 0.225f), S(0.285f, 0.21f), S(0.21f, 0.18f), S(0.15f, 0.15f), S(0.11f, 0.09f) });

            // 頭は前を向き、口を大きく開ける
            mesh.Body(Skin.Fur, 9, Vector3.up, new[] { P(0f, 1.78f, -0.11f), P(0f, 1.79f, -0.09f), P(0f, 1.8f, 0f), P(0f, 1.8f, 0.1f), P(0f, 1.79f, 0.165f) },
                new[] { S(0.01f, 0.01f), S(0.11f, 0.1f), S(0.165f, 0.15f), S(0.15f, 0.125f), S(0.095f, 0.075f) });
            mesh.Body(Skin.PaleFur, 8, Vector3.up, new[] { P(0f, 1.79f, 0.14f), P(0f, 1.79f, 0.17f), P(0f, 1.785f, 0.27f), P(0f, 1.785f, 0.3f), P(0f, 1.785f, 0.301f) },
                new[] { S(0.08f, 0.06f), S(0.085f, 0.06f), S(0.062f, 0.045f), S(0.045f, 0.034f), S(0.001f, 0.001f) });
            mesh.Soft(Skin.Lacquer, 0f, 1.805f, 0.3f, 0.055f, 0.036f, 0.03f, 0.012f);
            mesh.Body(Skin.PaleFur, 7, Vector3.up, new[] { P(0f, 1.69f, 0.06f), P(0f, 1.67f, 0.12f), P(0f, 1.64f, 0.23f), P(0f, 1.635f, 0.255f), P(0f, 1.635f, 0.256f) },
                new[] { S(0.09f, 0.05f), S(0.075f, 0.032f), S(0.048f, 0.02f), S(0.035f, 0.014f), S(0.001f, 0.001f) });
            mesh.Block(Skin.Cloth, new Vector3(0f, 1.695f, 0.16f), new Vector3(0.09f, 0.02f, 0.13f), Quaternion.Euler(12f, 0f, 0f));
            foreach (int side in new[] { -1, 1 })
            {
                Tooth(mesh, new Vector3(side * 0.036f, 1.755f, 0.27f), Vector3.down * 0.055f, 0.011f);
                Tooth(mesh, new Vector3(side * 0.03f, 1.65f, 0.235f), Vector3.up * 0.045f, 0.01f);
                foreach (float z in new[] { 0.19f, 0.22f }) Tooth(mesh, new Vector3(side * 0.055f, 1.75f, z), Vector3.down * 0.025f, 0.009f);
                mesh.Soft(Skin.Lacquer, side * 0.074f, 1.842f, 0.158f, 0.04f, 0.034f, 0.034f, 0.013f);
                // ガラスの目に、光の点を入れる
                mesh.Box(Skin.Ivory, side * 0.074f + 0.008f, 1.848f, 0.176f, 0.008f, 0.008f, 0.004f);
                mesh.Block(Skin.Fur, new Vector3(side * 0.076f, 1.874f, 0.146f), new Vector3(0.08f, 0.024f, 0.06f), Quaternion.Euler(0f, 0f, side * 16f));
                mesh.Soft(Skin.Fur, side * 0.13f, 1.935f, -0.01f, 0.085f, 0.095f, 0.045f, 0.03f);
                mesh.Soft(Skin.PaleFur, side * 0.13f, 1.93f, 0.016f, 0.045f, 0.055f, 0.012f, 0.006f);

                // 振り上げた腕
                mesh.Body(Skin.Fur, 8, Vector3.forward, new[] { P(side * 0.2f, 1.42f, -0.01f), P(side * 0.29f, 1.36f, 0.03f), P(side * 0.36f, 1.27f, 0.13f), P(side * 0.36f, 1.33f, 0.27f), P(side * 0.33f, 1.44f, 0.34f), P(side * 0.32f, 1.5f, 0.36f), P(side * 0.32f, 1.501f, 0.361f) },
                    new[] { S(0.12f, 0.13f), S(0.12f, 0.12f), S(0.1f, 0.1f), S(0.082f, 0.085f), S(0.095f, 0.075f), S(0.075f, 0.055f), S(0.001f, 0.001f) });
                Claws(mesh, new Vector3(side * 0.32f, 1.5f, 0.375f), Vector3.right * 0.032f, new Vector3(0f, 0.02f, 0.085f), 0.013f);
            }
        }

        private static void Claws(FurnitureMesh mesh, Vector3 middle, Vector3 step, Vector3 reach, float r)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 root = middle + step * (i - 2);
                mesh.Limb(Skin.Ivory, 4, Vector3.right, Ring(root, r), Ring(root + reach * 0.55f + Vector3.up * 0.012f, r * 0.75f), Ring(root + reach, 0.001f));
            }
        }

        private static void Tooth(FurnitureMesh mesh, Vector3 root, Vector3 reach, float r) =>
            mesh.Limb(Skin.Ivory, 4, Vector3.forward, Ring(root, r), Ring(root + reach, 0.001f));

        private static void Pillar(FurnitureMesh mesh, float x, float bottom, float top, float z, float r) =>
            mesh.Turned(Skin.Mahogany, x, z, 6, V(bottom, r * 1.4f), V(bottom + 0.03f, r * 1.4f), V(bottom + 0.05f, r * 0.8f), V((bottom + top) / 2f, r), V(top - 0.05f, r * 0.8f), V(top - 0.03f, r * 1.4f), V(top, r * 1.4f));

        private static Vector4 Ring(Vector3 center, float r) => new Vector4(center.x, center.y, center.z, r);

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 S(float x, float y) => new Vector2(x, y);

        private static Vector2 V(float height, float radius) => new Vector2(height, radius);
    }
}
