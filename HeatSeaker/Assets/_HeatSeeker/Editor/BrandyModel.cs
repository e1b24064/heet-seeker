using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>ブランデーの小瓶。ポケットに入る平たい瓶に、コルクの栓。原点は底の真ん中で、ラベルは-zを向く。</summary>
    internal static class BrandyModel
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Items/";
        private const int Sides = 12;

        // 絵の上の112ドットが瓶をぐるりと一周した物、下の16ドットが栓
        private const float GlassBottom = 16f / 128f;
        private static readonly Rect Cork = new Rect(0f, 0f, 0.25f, GlassBottom);
        private static readonly Rect CorkTop = new Rect(0.25f, 0f, 0.125f, GlassBottom);
        private static readonly Rect Base = new Rect(0.375f, 0f, 0.125f, GlassBottom);

        // 下から順に、高さ、横幅の半分、厚みの半分（m）
        private static readonly Vector3[] Rings =
        {
            new Vector3(0f, 0.031f, 0.0125f), new Vector3(0.005f, 0.036f, 0.0165f), new Vector3(0.088f, 0.037f, 0.017f),
            new Vector3(0.101f, 0.032f, 0.0155f), new Vector3(0.111f, 0.0145f, 0.0115f), new Vector3(0.118f, 0.0098f, 0.0098f),
            new Vector3(0.131f, 0.0098f, 0.0098f), new Vector3(0.1325f, 0.0118f, 0.0118f), new Vector3(0.138f, 0.0118f, 0.0118f),
        };

        /// <summary>幅、高さ、厚み（m）。</summary>
        public static readonly Vector3 Size = new Vector3(0.074f, 0.152f, 0.034f);

        public static void Build(GameObject root) =>
            SnowcatMenu.AddPart(root.transform, "Bottle", SnowcatMenu.SaveMeshAt(Folder + "Brandy.asset", BuildBottle()),
                PictureMaterial.Load(Folder + "M_Brandy.mat", Folder + "Brandy.png", hasMipmaps: false));

        internal static AtlasMesh BuildBottle()
        {
            var mesh = new AtlasMesh();
            float top = Rings[Rings.Length - 1].x;
            for (int ring = 0; ring + 1 < Rings.Length; ring++)
            {
                float low = Mathf.Lerp(GlassBottom, 1f, Rings[ring].x / top), high = Mathf.Lerp(GlassBottom, 1f, Rings[ring + 1].x / top);
                for (int i = 0; i < Sides; i++)
                    mesh.Quad(PointAt(ring, i), PointAt(ring, i + 1), PointAt(ring + 1, i + 1), PointAt(ring + 1, i),
                        new Rect(i / (float)Sides, low, 1f / Sides, high - low));
            }

            for (int i = 0; i < Sides; i += 2)
            {
                mesh.Quad(Vector3.zero, PointAt(0, i + 2), PointAt(0, i + 1), PointAt(0, i), Base);
                Vector3 center = Vector3.up * top;
                mesh.Quad(center, PointAt(Rings.Length - 1, i), PointAt(Rings.Length - 1, i + 1), PointAt(Rings.Length - 1, i + 2), Base);
            }
            mesh.Tube(Vector3.up * (top - 0.002f), Vector3.up * Size.y, 0.0088f, 8, Cork, CorkTop);
            return mesh;
        }

        // 絵の左端は瓶の裏。真ん中が、手前のラベルに来る
        private static Vector3 PointAt(int ring, int index)
        {
            float angle = (index / (float)Sides - 0.5f) * 2f * Mathf.PI;
            return new Vector3(Mathf.Sin(angle) * Rings[ring].y, Rings[ring].x, -Mathf.Cos(angle) * Rings[ring].z);
        }
    }
}
