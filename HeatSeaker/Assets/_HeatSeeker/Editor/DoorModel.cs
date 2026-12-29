using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 館の扉の見た目。動きと当たり判定には触らず、見た目だけを付け替えるので、何度やり直してもよい。
    /// 絵は1枚に詰めてあり、80ドットが1m。
    /// </summary>
    internal static class DoorModel
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Doors/";
        private const string ModelName = "Model";
        private const string ColliderName = "Panel";
        private const string IceName = "Ice";
        private const float Width = 1.2f;
        private const float Height = 2.1f;
        // 枠にこすれないように、まわりを少し空ける
        private const float Gap = 0.01f;
        private const float KnobX = 1.1f;
        private const float KnobY = 1f;
        private const float FrameDepth = 0.025f;
        private const float PanelDepth = 0.011f;

        private const float PictureWidth = 256f;
        private const float PictureHeight = 384f;
        private static readonly Rect Plain = Picture(0f, 0f, 96f, 168f);
        private static readonly Rect Frosted = Picture(0f, 200f, 96f, 168f);
        private static readonly Rect BrassPlate = Picture(104f, 72f, 16f, 40f);
        private static readonly Rect Brass = Picture(128f, 72f, 16f, 16f);
        private static readonly Rect IronLock = Picture(152f, 72f, 32f, 40f);
        private static readonly Rect Iron = Picture(192f, 72f, 8f, 8f);
        private static readonly Rect Ice = Picture(104f, 120f, 64f, 56f);
        private static readonly Rect Upright = Picture(232f, 0f, 16f, 168f);
        private static readonly Rect Level = Picture(0f, 176f, 104f, 16f);

        // 縦の框、横の框、真ん中の縦桟。左、下、右、上（m）。絵の境目と合わせてある
        private static readonly Rect[] Frames =
        {
            Rect.MinMaxRect(Gap, Gap, 0.15f, Height - Gap), Rect.MinMaxRect(1.05f, Gap, Width - Gap, Height - Gap),
            Rect.MinMaxRect(0.15f, 1.9625f, 1.05f, Height - Gap), Rect.MinMaxRect(0.15f, 0.95f, 1.05f, 1.15f), Rect.MinMaxRect(0.15f, Gap, 1.05f, 0.225f),
            Rect.MinMaxRect(0.55f, 1.15f, 0.65f, 1.9625f), Rect.MinMaxRect(0.55f, 0.225f, 0.65f, 0.95f),
        };

        /// <summary>開く扉の見た目を付け替える。</summary>
        public static void DressDoor(GameObject root, bool isFrozen, bool isLocked)
        {
            Transform hinge = root.transform.Find("Hinge");
            foreach (Transform old in hinge.Cast<Transform>().Where(child => child.name != ColliderName && child.name != IceName).ToList())
                Object.DestroyImmediate(old.gameObject);
            Transform panel = hinge.Find(ColliderName);
            Object.DestroyImmediate(panel.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(panel.GetComponent<MeshFilter>());

            Add(hinge, isFrozen ? "FrozenDoor" : isLocked ? "LockedDoor" : "Door", BuildLeaf(isFrozen, isLocked));
            Transform ice = hinge.Find(IceName);
            if (ice == null) return;

            Transform visual = ice.Find("Visual");
            Clear(visual);
            Add(visual, "Ice", BuildIce());
        }

        /// <summary>打ち付けた扉の見た目を付け替える。</summary>
        public static void DressBoarded(GameObject root)
        {
            Clear(root.transform);
            Add(root.transform, "BoardedDoor", BuildBoarded());
        }

        private static void Clear(Transform parent)
        {
            foreach (Transform old in parent.Cast<Transform>().ToList()) Object.DestroyImmediate(old.gameObject);
        }

        private static void Add(Transform parent, string file, AtlasMesh mesh) =>
            SnowcatMenu.AddPart(parent, ModelName, SnowcatMenu.SaveMeshAt($"{Folder}{file}.asset", mesh), PictureMaterial.Load(Folder + "M_Doors.mat", Folder + "Doors.png", hasMipmaps: false));

        // ---- 開く扉。原点は蝶番の下で、+xへ伸びる ----

        internal static AtlasMesh BuildLeaf(bool isFrozen, bool isLocked)
        {
            var mesh = new AtlasMesh();
            Rect picture = isFrozen ? Frosted : Plain;
            AddSlab(mesh, picture, Rect.MinMaxRect(0.1f, 0.1f, 1.1f, 2f), 0f, PanelDepth);
            foreach (Rect frame in Frames) AddSlab(mesh, picture, frame, 0f, FrameDepth);
            foreach (int side in new[] { 1, -1 })
            {
                AddPlate(mesh, new Vector3(KnobX, KnobY, side * FrameDepth), side, isLocked);
                AddKnob(mesh, new Vector3(KnobX, KnobY + 0.03f, side * FrameDepth), side);
            }
            foreach (float y in new[] { 0.3f, 1.05f, 1.8f }) mesh.Box(new Vector3(0.012f, y, 0f), new Vector3(0.022f, 0.12f, 0.07f), Brass);
            return mesh;
        }

        // 両面に、扉の絵の同じ所を貼った板
        private static void AddSlab(AtlasMesh mesh, Rect picture, Rect area, float z, float depth)
        {
            float left = area.xMin, right = area.xMax, bottom = area.yMin, top = area.yMax, front = z + depth, back = z - depth;
            var part = new Rect(picture.x + left / Width * picture.width, picture.y + bottom / Height * picture.height,
                area.width / Width * picture.width, area.height / Height * picture.height);
            var mirrored = new Rect(part.xMax, part.y, -part.width, part.height);
            mesh.Quad(P(right, bottom, front), P(left, bottom, front), P(left, top, front), P(right, top, front), mirrored);
            mesh.Quad(P(left, bottom, back), P(right, bottom, back), P(right, top, back), P(left, top, back), part);
            mesh.Quad(P(left, bottom, front), P(left, bottom, back), P(left, top, back), P(left, top, front), Upright);
            mesh.Quad(P(right, bottom, back), P(right, bottom, front), P(right, top, front), P(right, top, back), Upright);
            mesh.Quad(P(right, top, front), P(left, top, front), P(left, top, back), P(right, top, back), Level);
            mesh.Quad(P(right, bottom, back), P(left, bottom, back), P(left, bottom, front), P(right, bottom, front), Level);
        }

        // ノブの後ろの板。鍵のかかる扉だけ、大きな鉄の錠が付く
        private static void AddPlate(AtlasMesh mesh, Vector3 place, int side, bool isLocked)
        {
            Vector3 size = isLocked ? new Vector3(0.17f, 0.22f, 0.036f) : new Vector3(0.07f, 0.2f, 0.012f);
            // 扉の端から、はみ出さないようにする
            Vector3 center = place + new Vector3(isLocked ? -0.01f : 0f, isLocked ? -0.07f : -0.01f, side * size.z / 2f);
            mesh.Box(center, size, isLocked ? Iron : Brass);
            AddFront(mesh, center + Vector3.forward * (side * (size.z / 2f + 0.001f)), size, side, isLocked ? IronLock : BrassPlate);
        }

        private static void AddFront(AtlasMesh mesh, Vector3 center, Vector3 size, int side, Rect area)
        {
            Vector3 right = Vector3.left * (side * size.x / 2f), up = Vector3.up * (size.y / 2f);
            mesh.Quad(center - right - up, center + right - up, center + right + up, center - right + up, area);
        }

        private static void AddKnob(AtlasMesh mesh, Vector3 place, int side)
        {
            float[] reaches = { 0.01f, 0.045f, 0.052f, 0.075f, 0.09f, 0.093f };
            float[] radii = { 0.014f, 0.014f, 0.034f, 0.038f, 0.023f, 0.001f };
            mesh.Loft(reaches.Select(reach => place + Vector3.forward * (side * reach)).ToArray(),
                radii.Select(radius => Vector2.one * radius).ToArray(), Vector3.up, 7, Brass);
        }

        // ---- 氷。原点はノブの少し内側 ----

        internal static AtlasMesh BuildIce()
        {
            // 作り直しても同じ形になるように、種を決めておく
            var random = new System.Random(1990);
            var mesh = new AtlasMesh();
            AddLump(mesh, random, new Vector3(0.02f, 0.02f, 0f), new Vector3(0.125f, 0.13f, 0.135f));
            AddLump(mesh, random, new Vector3(-0.07f, 0.09f, 0f), new Vector3(0.09f, 0.08f, 0.075f));
            AddLump(mesh, random, new Vector3(0.01f, -0.12f, 0f), new Vector3(0.08f, 0.1f, 0.08f));
            foreach (int side in new[] { 1, -1 })
            {
                for (int i = 0; i < 6; i++)
                {
                    float x = -0.075f + i * 0.032f, length = Range(random, 0.09f, 0.24f), thick = Range(random, 0.011f, 0.019f);
                    var top = new Vector3(x, -0.05f - 0.03f * (i % 2), side * Range(random, 0.05f, 0.095f));
                    mesh.Loft(new[] { top, top + Vector3.down * (length * 0.55f), top + Vector3.down * length },
                        new[] { Vector2.one * thick, Vector2.one * (thick * 0.6f), Vector2.one * 0.001f }, Vector3.forward, 5, Ice);
                }
            }
            return mesh;
        }

        // 角ばった、いびつなかたまり
        private static void AddLump(AtlasMesh mesh, System.Random random, Vector3 center, Vector3 size)
        {
            const int Rows = 5, Sides = 8;
            var points = new Vector3[Rows + 1, Sides];
            for (int row = 0; row <= Rows; row++)
            {
                float tilt = Mathf.PI * row / Rows;
                for (int i = 0; i < Sides; i++)
                {
                    // 上と下の端は、1点に集める
                    float turn = 2f * Mathf.PI * i / Sides, reach = row == 0 || row == Rows ? 1f : Range(random, 0.8f, 1.12f);
                    var outward = new Vector3(Mathf.Sin(tilt) * Mathf.Cos(turn), -Mathf.Cos(tilt), Mathf.Sin(tilt) * Mathf.Sin(turn));
                    points[row, i] = center + Vector3.Scale(outward, size) * reach;
                }
            }
            for (int row = 0; row < Rows; row++)
            {
                for (int i = 0; i < Sides; i++)
                {
                    int next = (i + 1) % Sides;
                    var part = new Rect(Ice.x + Ice.width * i / Sides, Ice.y + Ice.height * row / Rows, Ice.width / Sides, Ice.height / Rows);
                    mesh.Quad(points[row, i], points[row, next], points[row + 1, next], points[row + 1, i], part);
                }
            }
        }

        // ---- 打ち付けた扉。原点は壁の中心の床の高さで、壁の表面は0.05の所にある ----

        internal static AtlasMesh BuildBoarded()
        {
            const float Wall = 0.05f;
            const float Casing = 0.1f;
            var mesh = new AtlasMesh();
            // 開く扉と同じ枠を付け、扉は枠より少し奥に見せる
            foreach (int side in new[] { 1, -1 })
                mesh.Box(P(side * (Width + Casing) / 2f, (Height + Casing) / 2f, Wall + 0.02f), P(Casing, Height + Casing, 0.045f), Upright);
            mesh.Box(P(0f, Height + Casing / 2f, Wall + 0.02f), P(Width, Casing, 0.045f), Level);

            var leaf = new AtlasMesh();
            AddSlab(leaf, Plain, new Rect(0f, 0f, Width, Height), Wall, 0.008f);
            foreach (Rect frame in Frames) AddSlab(leaf, Plain, frame, Wall, 0.02f);
            AddPlate(leaf, new Vector3(KnobX, KnobY, Wall + 0.02f), 1, false);
            Append(mesh, leaf, Quaternion.identity, new Vector3(-Width / 2f, 0f, 0f));

            // 慌てて打ち付けたように、傾きと高さをそろえない
            AddBoard(mesh, 0, 0.42f, 7f, 0f, 0.086f);
            AddBoard(mesh, 1, 0.98f, -5f, 0.03f, 0.086f);
            AddBoard(mesh, 2, 1.45f, 12f, -0.02f, 0.086f);
            AddBoard(mesh, 3, 1.52f, -14f, 0.02f, 0.112f);
            return mesh;
        }

        private static void AddBoard(AtlasMesh mesh, int kind, float height, float angle, float shift, float z)
        {
            const float Length = 1.42f, Tall = 0.17f, Thick = 0.026f;
            var board = new AtlasMesh();
            Rect picture = Picture(104f, kind * 16f, 128f, 16f);
            board.Box(Vector3.zero, new Vector3(Length, Tall, Thick), new Rect(picture.x, picture.y + picture.height * 0.3f, picture.width, picture.height * 0.3f));
            AddFront(board, Vector3.forward * (Thick / 2f + 0.001f), new Vector3(Length, Tall, 0f), 1, picture);
            foreach (int side in new[] { 1, -1 })
                foreach (int row in new[] { 1, -1 })
                    board.Box(new Vector3(side * 0.61f, row * 0.04f, Thick / 2f + 0.003f), new Vector3(0.022f, 0.022f, 0.01f), Iron);
            Append(mesh, board, Quaternion.Euler(0f, 0f, angle), new Vector3(shift, height, z));
        }

        private static void Append(AtlasMesh mesh, AtlasMesh part, Quaternion turn, Vector3 move)
        {
            int first = mesh.Vertices.Count;
            mesh.Vertices.AddRange(part.Vertices.Select(point => turn * point + move));
            mesh.Uvs.AddRange(part.Uvs);
            mesh.Triangles.AddRange(part.Triangles.Select(index => first + index));
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static float Range(System.Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

        // 絵の左上から数えたドットを、絵の中の範囲に直す
        private static Rect Picture(float x, float y, float width, float height) =>
            new Rect(x / PictureWidth, 1f - (y + height) / PictureHeight, width / PictureWidth, height / PictureHeight);
    }
}
