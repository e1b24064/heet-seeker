using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>使い捨てカイロの形。中の粉でふくらんだ、平たい布の袋。原点は床に付く所で、寝かせて置く。</summary>
    internal static class HandWarmerModel
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Items/";
        private const int Columns = 6;
        private const int Rows = 8;
        // まわりの、貼り合わせてあって薄い所
        private const float Seam = 0.09f;

        /// <summary>幅、厚み、長さ（m）。</summary>
        public static readonly Vector3 Size = new Vector3(0.095f, 0.016f, 0.13f);

        public static void Build(GameObject root) =>
            SnowcatMenu.AddPart(root.transform, "Pouch", SnowcatMenu.SaveMeshAt(Folder + "HandWarmer.asset", BuildPouch()),
                PictureMaterial.Load(Folder + "M_HandWarmer.mat", Folder + "HandWarmer.png", hasMipmaps: false));

        internal static AtlasMesh BuildPouch()
        {
            var mesh = new AtlasMesh();
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    float left = column / (float)Columns, right = (column + 1) / (float)Columns;
                    float near = row / (float)Rows, far = (row + 1) / (float)Rows;
                    // 絵は、左半分が表、右半分が裏
                    mesh.Quad(PointAt(left, near, 1), PointAt(right, near, 1), PointAt(right, far, 1), PointAt(left, far, 1),
                        new Rect(left / 2f, near, (right - left) / 2f, far - near));
                    mesh.Quad(PointAt(right, near, -1), PointAt(left, near, -1), PointAt(left, far, -1), PointAt(right, far, -1),
                        new Rect(1f - right / 2f, near, (right - left) / 2f, far - near));
                }
            }
            return mesh;
        }

        private static Vector3 PointAt(float across, float along, int side)
        {
            float edge = Mathf.Min(Mathf.Min(across, 1f - across), Mathf.Min(along, 1f - along));
            float puff = Mathf.Sqrt(Mathf.Clamp01((edge - Seam) / 0.25f));
            // 粉が片寄って、下の方が少し厚い
            float lump = 0.72f + 0.28f * Mathf.Sin(across * 9f + along * 5f) * Mathf.Cos(along * 7f) - 0.2f * (along - 0.5f);
            float height = Size.y / 2f * (1f + side * puff * lump);
            return new Vector3((across - 0.5f) * Size.x, height, (along - 0.5f) * Size.z);
        }
    }
}
