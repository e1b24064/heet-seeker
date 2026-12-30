using System.Linq;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 凍え死んだヴォス。スーツを着た太った老人が、仰向けに倒れている。原点は床の真ん中で、+zに足を向ける。
    /// 左手は胸の上で何かを握った形、右手は頭の上へ伸ばした形にする。
    /// </summary>
    internal static class VossModel
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Voss/";
        private const float PictureSide = 256f;
        private const int BodySides = 16;

        // 上着は、絵の左右の端が体の正面になる
        private static readonly Rect Jacket = Picture(0f, 0f, 128f, 128f);
        private static readonly Rect Face = Picture(128f, 0f, 128f, 96f);
        private static readonly Rect Cloth = Picture(0f, 128f, 64f, 128f);
        private static readonly Rect Skin = Picture(128f, 96f, 32f, 32f);
        private static readonly Rect Cuff = Picture(160f, 96f, 16f, 16f);
        private static readonly Rect Leather = Picture(176f, 96f, 32f, 32f);
        private static readonly Rect Hair = Picture(224f, 96f, 32f, 32f);

        /// <summary>プレハブの中身。踏み抜けないように、胴だけに当たり判定を付ける。</summary>
        public static GameObject Build()
        {
            var root = new GameObject("Voss");
            var hit = root.AddComponent<BoxCollider>();
            hit.center = new Vector3(0f, 0.22f, 0f);
            hit.size = new Vector3(0.75f, 0.44f, 1.7f);
            Dress(root);
            return root;
        }

        /// <summary>見た目だけを付け替える。</summary>
        public static void Dress(GameObject root)
        {
            foreach (Transform part in root.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(part.gameObject);
            SnowcatMenu.AddPart(root.transform, "Model", SnowcatMenu.SaveMeshAt(Folder + "Voss.asset", BuildLook()),
                PictureMaterial.Load(Folder + "M_Voss.mat", Folder + "Voss.png", hasMipmaps: false));
        }

        internal static AtlasMesh BuildLook()
        {
            var mesh = new AtlasMesh();
            AddTorso(mesh);
            AddHead(mesh);
            AddLegs(mesh);
            AddArms(mesh);
            return mesh;
        }

        // 仰向けなので、腹が一番高い
        private static void AddTorso(AtlasMesh mesh) => mesh.Loft(
            new[] { P(0f, 0.16f, -0.601f), P(0f, 0.16f, -0.6f), P(0f, 0.155f, -0.55f), P(0f, 0.17f, -0.44f), P(0f, 0.205f, -0.27f), P(0f, 0.245f, -0.08f), P(0f, 0.23f, 0.08f), P(0f, 0.17f, 0.2f), P(0f, 0.12f, 0.27f), P(0f, 0.12f, 0.271f) },
            new[] { S(0.001f, 0.001f), S(0.13f, 0.08f), S(0.255f, 0.125f), S(0.305f, 0.165f), S(0.335f, 0.205f), S(0.375f, 0.25f), S(0.36f, 0.232f), S(0.31f, 0.17f), S(0.22f, 0.11f), S(0.001f, 0.001f) },
            Vector3.up, BodySides, Jacket);

        // 顔は上を向き、少し右へ倒れている。顎の下に肉がたまる
        private static void AddHead(AtlasMesh mesh)
        {
            int first = mesh.Vertices.Count;
            mesh.Loft(
                new[] { P(0f, 0.14f, -0.56f), P(0f, 0.155f, -0.6f), P(0f, 0.165f, -0.64f), P(0f, 0.16f, -0.69f), P(0f, 0.155f, -0.74f), P(0f, 0.15f, -0.79f), P(0f, 0.145f, -0.835f), P(0f, 0.14f, -0.862f), P(0f, 0.14f, -0.872f) },
                new[] { S(0.115f, 0.1f), S(0.128f, 0.118f), S(0.126f, 0.128f), S(0.121f, 0.13f), S(0.113f, 0.124f), S(0.106f, 0.118f), S(0.085f, 0.095f), S(0.05f, 0.055f), S(0.001f, 0.001f) },
                Vector3.up, 16, Face);
            // 鼻
            mesh.Loft(new[] { P(0f, 0.284f, -0.668f), P(0f, 0.293f, -0.676f), P(0f, 0.286f, -0.7f), P(0f, 0.27f, -0.735f) },
                new[] { S(0.001f, 0.001f), S(0.024f, 0.021f), S(0.017f, 0.02f), S(0.01f, 0.008f) }, Vector3.up, 6, Skin);
            foreach (int side in new[] { -1, 1 })
            {
                // 耳と、横に残った白髪
                mesh.Loft(new[] { P(side * 0.116f, 0.14f, -0.665f), P(side * 0.128f, 0.14f, -0.675f), P(side * 0.126f, 0.142f, -0.72f), P(side * 0.112f, 0.14f, -0.73f) },
                    new[] { S(0.001f, 0.001f), S(0.012f, 0.03f), S(0.013f, 0.036f), S(0.001f, 0.001f) }, Vector3.up, 6, Skin);
                mesh.Loft(new[] { P(side * 0.1f, 0.1f, -0.68f), P(side * 0.1f, 0.115f, -0.72f), P(side * 0.088f, 0.12f, -0.79f), P(side * 0.055f, 0.11f, -0.835f) },
                    new[] { S(0.012f, 0.03f), S(0.028f, 0.062f), S(0.03f, 0.07f), S(0.02f, 0.045f) }, Vector3.up, 7, Hair);
            }
            Turn(mesh, first, P(0f, 0.12f, -0.6f), Quaternion.Euler(-6f, 0f, -24f));
        }

        private static void AddLegs(AtlasMesh mesh)
        {
            // 左は伸ばし、右は膝を外へ開く
            Limb(mesh, Cloth, 8, P(-0.14f, 0.12f, 0.14f), 0.135f, P(-0.19f, 0.115f, 0.36f), 0.115f, P(-0.22f, 0.1f, 0.56f), 0.088f, P(-0.25f, 0.08f, 0.84f), 0.07f);
            Limb(mesh, Cloth, 8, P(0.14f, 0.12f, 0.14f), 0.135f, P(0.26f, 0.13f, 0.34f), 0.115f, P(0.34f, 0.125f, 0.52f), 0.092f, P(0.2f, 0.075f, 0.8f), 0.07f);
            Shoe(mesh, P(-0.25f, 0.06f, 0.83f), P(-0.3f, 0.2f, 0.93f));
            Shoe(mesh, P(0.19f, 0.055f, 0.8f), P(0.28f, 0.13f, 0.94f));
        }

        private static void Shoe(AtlasMesh mesh, Vector3 heel, Vector3 toe)
        {
            Vector3 along = (toe - heel).normalized;
            mesh.Loft(new[] { heel - along * 0.045f, heel - along * 0.04f, heel + along * 0.03f, Vector3.Lerp(heel, toe, 0.7f), toe, toe + along * 0.012f },
                new[] { S(0.001f, 0.001f), S(0.045f, 0.055f), S(0.048f, 0.06f), S(0.052f, 0.042f), S(0.036f, 0.028f), S(0.001f, 0.001f) },
                Vector3.forward, 7, Leather);
        }

        private static void AddArms(AtlasMesh mesh)
        {
            // 右手は、頭の上の誰かに伸ばしたまま
            Limb(mesh, Cloth, 8, P(0.22f, 0.15f, -0.47f), 0.1f, P(0.36f, 0.12f, -0.48f), 0.09f, P(0.52f, 0.085f, -0.52f), 0.072f, P(0.55f, 0.065f, -0.76f), 0.056f);
            Hand(mesh, P(0.55f, 0.065f, -0.76f), P(0.02f, 0.01f, -1f), Vector3.up, 0.5f);

            // 左手は、胸の上で握りしめている
            Limb(mesh, Cloth, 8, P(-0.22f, 0.17f, -0.46f), 0.1f, P(-0.36f, 0.17f, -0.36f), 0.092f, P(-0.46f, 0.21f, -0.2f), 0.075f, P(-0.25f, 0.45f, -0.2f), 0.056f);
            Hand(mesh, P(-0.25f, 0.45f, -0.2f), P(0.9f, 0.32f, -0.18f), P(-0.2f, 1f, 0f), 1.5f);
        }

        /// <param name="wrist">袖の口</param>
        /// <param name="reach">手の先の向き</param>
        /// <param name="back">手の甲の向き</param>
        /// <param name="curl">指の曲げ具合。0で伸び、1.5で握る</param>
        private static void Hand(AtlasMesh mesh, Vector3 wrist, Vector3 reach, Vector3 back, float curl)
        {
            reach = reach.normalized;
            Vector3 side = Vector3.Cross(back, reach).normalized;
            back = Vector3.Cross(reach, side);
            mesh.Loft(new[] { wrist - reach * 0.01f, wrist + reach * 0.03f, wrist + reach * 0.031f }, new[] { S(0.049f, 0.045f), S(0.047f, 0.043f), S(0.001f, 0.001f) }, back, 8, Cuff);
            Vector3 palm = wrist + reach * 0.02f;
            mesh.Loft(new[] { palm, palm + reach * 0.04f, palm + reach * 0.1f, palm + reach * 0.118f }, new[] { S(0.03f, 0.024f), S(0.044f, 0.025f), S(0.046f, 0.02f), S(0.036f, 0.01f) }, back, 8, Skin);
            for (int i = 0; i < 4; i++)
            {
                Vector3 root = palm + reach * 0.1f + side * ((i - 1.5f) * 0.022f);
                float length = i == 0 || i == 3 ? 0.028f : 0.033f;
                Finger(mesh, root, reach, back, length, 0.0115f, curl);
            }
            // 親指
            Finger(mesh, palm + reach * 0.035f + side * 0.036f, (reach + side * 0.8f).normalized, back, 0.03f, 0.013f, curl * 0.7f);
        }

        private static void Finger(AtlasMesh mesh, Vector3 root, Vector3 reach, Vector3 back, float length, float radius, float curl)
        {
            var rings = new Vector3[5];
            rings[0] = root;
            for (int i = 1; i < 4; i++)
            {
                float angle = curl * i * 0.62f;
                rings[i] = rings[i - 1] + (reach * Mathf.Cos(angle) - back * Mathf.Sin(angle)) * length;
            }
            rings[4] = rings[3] + (rings[3] - rings[2]) * 0.15f;
            mesh.Loft(rings, new[] { S(radius, radius), S(radius, radius), S(radius * 0.92f, radius * 0.92f), S(radius * 0.7f, radius * 0.7f), S(0.001f, 0.001f) },
                Vector3.Cross(reach, back), 5, Skin);
        }

        private static void Limb(AtlasMesh mesh, Rect area, int sides, Vector3 a, float ra, Vector3 b, float rb, Vector3 c, float rc, Vector3 d, float rd) =>
            mesh.Loft(new[] { a, b, c, Vector3.Lerp(c, d, 0.5f), d, d + (d - c).normalized * 0.002f },
                new[] { S(ra, ra), S(rb, rb), S(rc, rc), S((rc + rd) / 2f, (rc + rd) / 2f), S(rd, rd), S(0.001f, 0.001f) }, Vector3.up, sides, area);

        // 後から足した分だけを、まとめて回す
        private static void Turn(AtlasMesh mesh, int first, Vector3 pivot, Quaternion turn)
        {
            for (int i = first; i < mesh.Vertices.Count; i++) mesh.Vertices[i] = pivot + turn * (mesh.Vertices[i] - pivot);
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 S(float x, float y) => new Vector2(x, y);

        private static Rect Picture(float x, float y, float width, float height) =>
            new Rect(x / PictureSide, 1f - (y + height) / PictureSide, width / PictureSide, height / PictureSide);
    }
}
