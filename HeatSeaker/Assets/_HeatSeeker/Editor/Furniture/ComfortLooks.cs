using System.Linq;
using UnityEngine;
using static HeatSeeker.Editor.FurniturePicture;
using Skin = HeatSeeker.Editor.FurnitureSkin;

namespace HeatSeeker.Editor
{
    /// <summary>座る、寝る、洗う、食べるための家具の見た目。</summary>
    internal static class ComfortLooks
    {
        private const float SeatHeight = 0.45f;

        /// <summary>背と肘が、同じ太さで巻いているソファ。</summary>
        public static void Sofa(FurnitureMesh mesh, float w, float d, float h)
        {
            mesh.Box(Skin.Cloth, 0f, 0.2f, 0f, w - 0.1f, 0.18f, d - 0.08f);
            mesh.Box(Skin.Mahogany, 0f, 0.115f, d / 2f - 0.05f, w - 0.08f, 0.035f, 0.03f);
            const int Cushions = 3;
            float inner = w - 0.42f;
            for (int i = 0; i < Cushions; i++)
            {
                float x = (i - (Cushions - 1) / 2f) * inner / Cushions;
                mesh.Soft(Skin.Cloth, x, SeatHeight - 0.08f, 0.08f, inner / Cushions - 0.006f, 0.16f, d - 0.3f, 0.035f);
                mesh.Soft(Skin.Cloth, x, 0.7f, -d / 2f + 0.23f, inner / Cushions - 0.01f, 0.46f, 0.14f, 0.05f);
            }
            mesh.Box(Skin.Cloth, 0f, 0.55f, -d / 2f + 0.1f, w - 0.1f, 0.8f, 0.16f);
            Roll(mesh, new Vector3(-w / 2f + 0.03f, h - 0.09f, -d / 2f + 0.1f), new Vector3(w / 2f - 0.03f, h - 0.09f, -d / 2f + 0.1f), 0.085f);
            foreach (int side in new[] { -1, 1 }) Arm(mesh, side * (w / 2f - 0.12f), d, 0.66f, side);
            Feet(mesh, w - 0.1f, d - 0.1f);
        }

        /// <summary>頭の横に、耳の付いた1人掛け。</summary>
        public static void Armchair(FurnitureMesh mesh, float w, float d, float h)
        {
            mesh.Box(Skin.Cloth, 0f, 0.2f, 0f, w - 0.1f, 0.18f, d - 0.08f);
            mesh.Box(Skin.Mahogany, 0f, 0.115f, d / 2f - 0.05f, w - 0.08f, 0.035f, 0.03f);
            mesh.Soft(Skin.Cloth, 0f, SeatHeight - 0.08f, 0.07f, w - 0.4f, 0.17f, d - 0.26f, 0.045f);
            mesh.Soft(Skin.Cloth, 0f, 0.63f, -d / 2f + 0.13f, w - 0.14f, h - 0.17f, 0.2f, 0.06f);
            mesh.Soft(Skin.Cloth, 0f, 0.72f, -d / 2f + 0.25f, w - 0.42f, 0.52f, 0.09f, 0.04f);
            foreach (int side in new[] { -1, 1 })
            {
                Arm(mesh, side * (w / 2f - 0.12f), d, 0.64f, side);
                mesh.Soft(Skin.Cloth, side * (w / 2f - 0.13f), 0.84f, -d / 2f + 0.24f, 0.09f, 0.44f, 0.3f, 0.04f);
            }
            Feet(mesh, w - 0.1f, d - 0.1f);
        }

        private static void Arm(FurnitureMesh mesh, float x, float d, float top, int side)
        {
            mesh.Box(Skin.Cloth, x, 0.34f, 0.01f, 0.15f, 0.46f, d - 0.05f);
            Roll(mesh, new Vector3(x + side * 0.015f, top - 0.09f, -d / 2f + 0.06f), new Vector3(x + side * 0.015f, top - 0.09f, d / 2f - 0.005f), 0.095f);
            mesh.Limb(Skin.Brass, 6, Vector3.up, new Vector4(x + side * 0.015f, top - 0.09f, d / 2f - 0.004f, 0.02f), new Vector4(x + side * 0.015f, top - 0.09f, d / 2f + 0.004f, 0.014f), new Vector4(x + side * 0.015f, top - 0.09f, d / 2f + 0.005f, 0.001f));
        }

        private static void Roll(FurnitureMesh mesh, Vector3 from, Vector3 to, float r)
        {
            Vector3 step = (to - from).normalized;
            var rings = new[] { from, from + step * 0.001f, from + step * 0.02f, to - step * 0.02f, to - step * 0.001f, to };
            mesh.Body(Skin.Cloth, 9, Vector3.up, rings, new[] { 0.001f, r * 0.86f, r, r, r * 0.86f, 0.001f }.Select(size => Vector2.one * size).ToArray());
        }

        private static void Feet(FurnitureMesh mesh, float w, float d)
        {
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Turned(Skin.Mahogany, x * (w / 2f - 0.05f), z * (d / 2f - 0.05f), 6, V(0f, 0.02f), V(0.04f, 0.036f), V(0.08f, 0.036f), V(0.12f, 0.028f));
        }

        public static void Bed(FurnitureMesh mesh, float w, float d)
        {
            float head = -d / 2f + 0.05f, foot = d / 2f - 0.05f;
            foreach (int side in new[] { -1, 1 })
            {
                Post(mesh, side * (w / 2f - 0.045f), head, 1.26f);
                Post(mesh, side * (w / 2f - 0.045f), foot, 0.72f);
                mesh.Box(Skin.Mahogany, side * (w / 2f - 0.04f), 0.27f, 0f, 0.035f, 0.17f, d - 0.14f);
            }
            mesh.Box(Skin.Mahogany, 0f, 0.7f, head, w - 0.1f, 0.84f, 0.045f);
            mesh.Box(Skin.Mahogany, 0f, 1.14f, head, w - 0.06f, 0.06f, 0.07f);
            int panels = w > 1.5f ? 3 : 2;
            for (int i = 0; i < panels; i++)
                mesh.Front(MahoganyPanel, (i - (panels - 1) / 2f) * (w - 0.14f) / panels, 0.88f, head + 0.024f, (w - 0.16f) / panels, 0.44f);
            mesh.Box(Skin.Mahogany, 0f, 0.42f, foot, w - 0.1f, 0.36f, 0.04f);
            mesh.Box(Skin.Mahogany, 0f, 0.61f, foot, w - 0.06f, 0.045f, 0.06f);

            mesh.Soft(Skin.Linen, 0f, 0.44f, 0f, w - 0.1f, 0.24f, d - 0.16f, 0.05f);
            // 掛け布は、足元の側を覆って、横に少し垂れる
            float from = -d * 0.16f, to = foot - 0.03f, middle = (from + to) / 2f;
            mesh.Soft(Skin.Quilt, 0f, 0.5f, middle, w - 0.02f, 0.195f, to - from, 0.03f);
            mesh.Soft(Skin.Linen, 0f, 0.585f, from + 0.05f, w - 0.03f, 0.05f, 0.2f, 0.02f);
            int pillows = w > 1.5f ? 2 : 1;
            for (int i = 0; i < pillows; i++)
                mesh.Soft(Skin.Linen, (i - (pillows - 1) / 2f) * 0.78f, 0.62f, head + 0.3f, 0.68f, 0.15f, 0.4f, 0.06f);
        }

        private static void Post(FurnitureMesh mesh, float x, float z, float h) => mesh.Turned(Skin.Mahogany, x, z, 7,
            V(0f, 0.032f), V(0.05f, 0.045f), V(h - 0.22f, 0.045f), V(h - 0.2f, 0.028f), V(h - 0.12f, 0.036f), V(h - 0.09f, 0.022f), V(h - 0.05f, 0.044f), V(h - 0.02f, 0.034f), V(h, 0.012f));

        /// <summary>猫足の浴槽。</summary>
        public static void Bathtub(FurnitureMesh mesh, float w, float d)
        {
            const int Sides = 14;
            float[] heights = { 0.13f, 0.17f, 0.32f, 0.54f, 0.585f, 0.6f, 0.6f, 0.585f };
            float[] shrinks = { 0.45f, 0.72f, 0.88f, 0.94f, 1f, 0.985f, 0.94f, 0.92f };
            float[] insideHeights = { 0.585f, 0.5f, 0.3f, 0.2f, 0.185f };
            float[] insideShrinks = { 0.92f, 0.88f, 0.8f, 0.62f, 0.01f };
            Bowl(mesh, Skin.Enamel, Sides, w, d, heights, shrinks);
            Bowl(mesh, Skin.Enamel, Sides, w, d, insideHeights, insideShrinks);
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                    mesh.Limb(Skin.Brass, 6, Vector3.forward, new Vector4(x * w * 0.33f, 0f, z * d * 0.36f, 0.035f), new Vector4(x * w * 0.33f, 0.04f, z * d * 0.36f, 0.04f), new Vector4(x * w * 0.35f, 0.1f, z * d * 0.38f, 0.022f), new Vector4(x * w * 0.23f, 0.22f, z * d * 0.2f, 0.05f));
            // 端に立つ蛇口
            float end = w / 2f - 0.05f;
            mesh.Limb(Skin.Brass, 6, Vector3.forward, new Vector4(end, 0.55f, 0f, 0.02f), new Vector4(end, 0.78f, 0f, 0.017f), new Vector4(end - 0.05f, 0.84f, 0f, 0.016f), new Vector4(end - 0.14f, 0.82f, 0f, 0.016f), new Vector4(end - 0.16f, 0.76f, 0f, 0.018f), new Vector4(end - 0.161f, 0.758f, 0f, 0.001f));
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Turned(Skin.Brass, end, side * 0.1f, 6, V(0.55f, 0.016f), V(0.7f, 0.014f));
                mesh.Box(Skin.Ivory, end, 0.71f, side * 0.1f, 0.016f, 0.018f, 0.075f);
                mesh.Box(Skin.Ivory, end, 0.71f, side * 0.1f, 0.075f, 0.018f, 0.016f);
            }
            // 縁に掛けたままの布
            mesh.Box(Skin.Linen, -0.25f, 0.44f, d / 2f - 0.003f, 0.32f, 0.34f, 0.014f);
        }

        private static void Bowl(FurnitureMesh mesh, Skin skin, int sides, float w, float d, float[] heights, float[] shrinks) =>
            mesh.Round(skin, sides, heights.Select(height => new Vector3(0f, height, 0f)).ToArray(),
                shrinks.Select(shrink => new Vector2(w / 2f, d / 2f) * shrink).ToArray());

        public static void Washstand(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.85f;
            mesh.Box(Skin.DarkWood, 0f, 0.04f, -0.02f, w - 0.04f, 0.08f, d - 0.06f);
            mesh.Box(Skin.Enamel, 0f, 0.44f, -0.01f, w - 0.02f, 0.74f, d - 0.04f);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Panel(Skin.Enamel, WhitePanel, side * 0.215f, 0.43f, d / 2f - 0.03f, 0.4f, 0.64f);
                mesh.Knob(side * 0.045f, 0.5f, d / 2f - 0.012f);
            }
            mesh.Box(Skin.Marble, 0f, H - 0.02f, 0f, w, 0.04f, d);
            mesh.Box(Skin.Marble, 0f, H + 0.05f, -d / 2f + 0.01f, w, 0.1f, 0.02f);
            // 天板に載った、丸い洗面器
            const float X = -0.12f;
            mesh.Turned(Skin.Enamel, X, 0.02f, 12, V(H, 0.1f), V(H + 0.05f, 0.17f), V(H + 0.09f, 0.185f), V(H + 0.1f, 0.18f), V(H + 0.1f, 0.172f), V(H + 0.06f, 0.155f), V(H + 0.02f, 0.09f));
            StorageLooks.Tap(mesh, X, H, -d / 2f + 0.05f, 0.13f);
            StorageLooks.MirrorFrame(mesh, 0f, 1.5f, -d / 2f + 0.022f, w * 0.75f, 0.8f);
        }

        public static void Refrigerator(FurnitureMesh mesh, float w, float d)
        {
            const float H = 1.8f;
            mesh.Box(Skin.Lacquer, 0f, 0.05f, -0.02f, w - 0.08f, 0.1f, d - 0.1f);
            mesh.Soft(Skin.Enamel, 0f, 0.95f, -0.03f, w, H - 0.1f, d - 0.06f, 0.05f);
            foreach (Vector2 door in new[] { new Vector2(0.67f, 1.06f), new Vector2(1.49f, 0.52f) })
            {
                mesh.Soft(Skin.Enamel, 0f, door.x, d / 2f - 0.045f, w - 0.05f, door.y, 0.075f, 0.025f);
                float y = door.x + (door.x < 1f ? 0.32f : -0.08f);
                mesh.Limb(Skin.Steel, 6, Vector3.right, new Vector4(-w * 0.38f, y - 0.13f, d / 2f - 0.01f, 0.016f), new Vector4(-w * 0.38f, y - 0.11f, d / 2f + 0.035f, 0.018f), new Vector4(-w * 0.38f, y + 0.11f, d / 2f + 0.035f, 0.018f), new Vector4(-w * 0.38f, y + 0.13f, d / 2f - 0.01f, 0.016f));
            }
            mesh.Box(Skin.Steel, 0.12f, 1.66f, d / 2f - 0.004f, 0.22f, 0.04f, 0.008f);
        }

        public static void DiningTable(FurnitureMesh mesh, float w, float d)
        {
            const float H = 0.76f;
            const int ChairsPerSide = 4;
            float depth = d - 0.8f;
            mesh.Box(Skin.Mahogany, 0f, H - 0.025f, 0f, w, 0.05f, depth);
            mesh.Box(Skin.Mahogany, 0f, H - 0.09f, 0f, w - 0.3f, 0.09f, depth - 0.24f);
            mesh.Box(Skin.Cloth, 0f, H + 0.003f, 0f, w * 0.9f, 0.006f, depth * 0.3f);
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * w * 0.34f;
                mesh.Turned(Skin.Mahogany, x, 0f, 8, V(0.06f, 0.13f), V(0.12f, 0.13f), V(0.18f, 0.07f), V(0.34f, 0.11f), V(0.48f, 0.12f), V(0.56f, 0.06f), V(0.62f, 0.13f), V(0.68f, 0.14f));
                foreach (int front in new[] { -1, 1 })
                    mesh.Limb(Skin.Mahogany, 6, Vector3.right, new Vector4(x, 0.2f, front * 0.05f, 0.05f), new Vector4(x, 0.16f, front * 0.24f, 0.042f), new Vector4(x, 0.04f, front * depth * 0.4f, 0.036f), new Vector4(x, 0.03f, front * depth * 0.45f, 0.03f), new Vector4(x, 0.03f, front * depth * 0.451f, 0.001f));
                Candlestick(mesh, side * 0.6f, H + 0.006f, 0f);
                for (int i = 0; i < ChairsPerSide; i++) Chair(mesh, (i - (ChairsPerSide - 1) / 2f) * w / ChairsPerSide, side * (d / 2f - 0.22f), side);
                for (int i = 0; i < ChairsPerSide; i++)
                {
                    // 食べる人の来なかった皿
                    float plate = (i - (ChairsPerSide - 1) / 2f) * w / ChairsPerSide;
                    mesh.Turned(Skin.Enamel, plate, side * (depth / 2f - 0.17f), 10, V(H, 0.07f), V(H + 0.014f, 0.115f), V(H + 0.016f, 0.112f), V(H + 0.007f, 0.075f));
                }
            }
        }

        // backは、背もたれのある側
        private static void Chair(FurnitureMesh mesh, float x, float z, int back)
        {
            const float Seat = 0.45f, Top = 1.02f;
            mesh.Box(Skin.Mahogany, x, Seat - 0.04f, z, 0.43f, 0.05f, 0.41f);
            mesh.Soft(Skin.Cloth, x, Seat + 0.005f, z, 0.4f, 0.06f, 0.37f, 0.025f);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Turned(Skin.Mahogany, x + side * 0.18f, z - back * 0.17f, 6, V(0f, 0.014f), V(0.05f, 0.022f), V(0.32f, 0.026f), V(0.36f, 0.018f), V(0.4f, 0.028f));
                mesh.Limb(Skin.Mahogany, 5, Vector3.right, new Vector4(x + side * 0.18f, 0f, z + back * 0.2f, 0.018f), new Vector4(x + side * 0.18f, Seat, z + back * 0.17f, 0.024f), new Vector4(x + side * 0.18f, Top - 0.03f, z + back * 0.2f, 0.018f));
            }
            mesh.Box(Skin.Mahogany, x, Top - 0.045f, z + back * 0.2f, 0.42f, 0.09f, 0.026f);
            mesh.Box(Skin.Mahogany, x, 0.6f, z + back * 0.18f, 0.36f, 0.035f, 0.022f);
            foreach (float at in new[] { -0.09f, 0f, 0.09f }) mesh.Box(Skin.Mahogany, x + at, 0.78f, z + back * 0.19f, 0.03f, 0.34f, 0.016f);
        }

        /// <summary>燃え残りのろうそくが付いた、真鍮の燭台。</summary>
        public static void Candlestick(FurnitureMesh mesh, float x, float y, float z)
        {
            mesh.Turned(Skin.Brass, x, z, 8, V(y, 0.055f), V(y + 0.012f, 0.05f), V(y + 0.025f, 0.016f), V(y + 0.09f, 0.022f), V(y + 0.12f, 0.012f), V(y + 0.19f, 0.014f), V(y + 0.2f, 0.034f), V(y + 0.212f, 0.032f));
            mesh.Turned(Skin.Wax, x, z, 7, V(y + 0.21f, 0.016f), V(y + 0.225f, 0.013f), V(y + 0.31f, 0.012f), V(y + 0.317f, 0.007f));
            mesh.Box(Skin.Lacquer, x, y + 0.323f, z, 0.003f, 0.014f, 0.003f);
        }

        private static Vector2 V(float height, float radius) => new Vector2(height, radius);
    }
}
