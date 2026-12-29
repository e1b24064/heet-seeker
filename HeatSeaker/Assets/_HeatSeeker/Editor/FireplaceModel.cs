using System.Linq;
using UnityEditor;
using UnityEngine;
using static HeatSeeker.Editor.FurniturePicture;
using Skin = HeatSeeker.Editor.FurnitureSkin;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 暖炉の見た目。原点は壁の表面の床の高さで、前が部屋の内側を向く。
    /// 炎は、赤い外側と黄色い内側を重ねた舌を並べ、1枚ずつ揺らす。
    /// </summary>
    internal static class FireplaceModel
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Furniture/";
        private const string ModelName = "Model";
        private const string FlameName = "Flame";

        // 炉の口の、左右の端までの長さと高さ
        private const float MouthSide = 0.53f;
        private const float MouthTop = 0.9f;
        private const float Depth = 0.5f;
        private const float MantelTop = 1.2f;
        private const float CeilingHeight = 3f;

        // 横の場所、奥行き、高さ、太さ
        private static readonly Vector4[] Tongues =
        {
            new Vector4(-0.25f, 0.02f, 0.2f, 0.06f), new Vector4(-0.13f, -0.03f, 0.36f, 0.075f), new Vector4(0.01f, 0.03f, 0.46f, 0.085f),
            new Vector4(0.14f, -0.03f, 0.33f, 0.07f), new Vector4(0.26f, 0.02f, 0.22f, 0.06f), new Vector4(-0.05f, 0.08f, 0.24f, 0.055f), new Vector4(0.1f, 0.08f, 0.2f, 0.05f),
        };

        /// <summary>見た目だけを付け替える。当たり判定、光、燃え方には触らない。</summary>
        public static void Dress(GameObject root)
        {
            Transform old = root.transform.Find(ModelName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            foreach (Collider hit in root.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(hit.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(hit.GetComponent<MeshFilter>());
            }
            SnowcatMenu.AddPart(root.transform, ModelName, SnowcatMenu.SaveMeshAt(Folder + "Fireplace.asset", BuildStone()), FurnitureModels.LoadMaterial());
            DressFlame(root.transform.Find(FlameName));
        }

        private static void DressFlame(Transform flame)
        {
            foreach (Transform old in flame.Cast<Transform>().ToList()) Object.DestroyImmediate(old.gameObject);
            foreach (Vector4 place in Tongues)
            {
                Transform part = new GameObject("Tongue").transform;
                part.SetParent(flame, false);
                part.localPosition = new Vector3(place.x, 0f, place.y);
                part.localScale = new Vector3(place.w, place.z, place.w * 0.7f);
                AddTongue(part, forward: 1f);
                part.gameObject.AddComponent<Fire.FlameTongue>();
            }
        }

        /// <summary>赤い外側と黄色い内側を重ねた、炎の舌を1枚付ける。高さも太さも1で作る。</summary>
        /// <param name="forward">見る側。1なら+z、-1なら-z。内側を、そちらへ少し出す</param>
        public static void AddTongue(Transform parent, float forward)
        {
            Mesh tongue = SnowcatMenu.SaveMeshAt(Folder + "FlameTongue.asset", BuildTongue());
            AddFlame(parent, "Outer", tongue, LoadGlow("M_FlameOuter", new Color(1f, 0.3f, 0.05f, 1f)));
            Transform core = AddFlame(parent, "Inner", tongue, LoadGlow("M_FlameInner", new Color(1f, 0.74f, 0.26f, 1f)));
            core.localPosition = new Vector3(0f, 0f, 0.5f * forward);
            core.localScale = new Vector3(0.6f, 0.62f, 0.75f);
        }

        private static Transform AddFlame(Transform parent, string name, Mesh mesh, Material material)
        {
            MeshRenderer placed = SnowcatMenu.AddPart(parent, name, mesh, material);
            // 光の邪魔をしないよう、影は落とさない
            placed.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return placed.transform;
        }

        private static Material LoadGlow(string name, Color glow)
        {
            string path = $"{Folder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit")) { color = Color.black };
            material.SetTexture("_EmissiveTex", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_HeatSeeker/Art/Guest/Frost/White.png"));
            material.SetColor("_EmissionColor", glow);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        /// <summary>高さ1、太さ1の、先のとがった炎の舌。</summary>
        internal static AtlasMesh BuildTongue()
        {
            var mesh = new FurnitureMesh();
            mesh.Limb(Skin.Brass, 5, Vector3.forward, new Vector4(0f, 0f, 0f, 0.5f), new Vector4(0.1f, 0.16f, 0f, 0.95f), new Vector4(-0.1f, 0.36f, 0f, 0.8f),
                new Vector4(0.15f, 0.62f, 0f, 0.42f), new Vector4(-0.05f, 0.82f, 0f, 0.18f), new Vector4(0.1f, 1f, 0f, 0.005f));
            return mesh.Mesh;
        }

        internal static AtlasMesh BuildStone()
        {
            var mesh = new FurnitureMesh();
            AddFirebox(mesh);
            AddSurround(mesh);
            AddFuel(mesh);
            AddMantel(mesh);
            return mesh.Mesh;
        }

        // すすけたレンガの、炉の中
        private static void AddFirebox(FurnitureMesh mesh)
        {
            mesh.Box(Skin.FireBrick, 0f, MouthTop / 2f, 0.05f, MouthSide * 2f, MouthTop, 0.08f);
            foreach (int side in new[] { -1, 1 })
                mesh.Block(Skin.FireBrick, new Vector3(side * (MouthSide - 0.03f), MouthTop / 2f, 0.24f), new Vector3(0.06f, MouthTop, 0.42f), Quaternion.Euler(0f, -side * 9f, 0f));
            mesh.Box(Skin.FireBrick, 0f, MouthTop - 0.01f, 0.25f, MouthSide * 2f, 0.04f, 0.42f);
            mesh.Box(Skin.Ash, 0f, 0.012f, 0.26f, MouthSide * 2f, 0.024f, 0.46f);
        }

        private static void AddSurround(FurnitureMesh mesh)
        {
            // 床に敷いた、火の粉よけの石
            mesh.Box(Skin.Marble, 0f, 0.015f, 0.62f, 1.7f, 0.03f, 0.36f);
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * 0.68f;
                mesh.Box(Skin.Stone, x, 0.45f, Depth / 2f, 0.3f, 0.9f, Depth);
                mesh.Box(Skin.Marble, x, 0.06f, Depth / 2f + 0.02f, 0.33f, 0.12f, Depth + 0.02f);
                mesh.Box(Skin.Marble, x, 0.88f, Depth / 2f + 0.02f, 0.33f, 0.05f, Depth + 0.02f);
                mesh.Turned(Skin.Marble, x, Depth + 0.015f, 8, V(0.12f, 0.06f), V(0.15f, 0.06f), V(0.17f, 0.044f), V(0.5f, 0.05f), V(0.8f, 0.042f), V(0.82f, 0.058f), V(0.86f, 0.062f));
            }
            mesh.Box(Skin.Stone, 0f, 1.0f, Depth / 2f, 1.66f, 0.2f, Depth);
            // 口の上の、要石
            mesh.Box(Skin.Marble, 0f, 0.98f, Depth + 0.012f, 0.16f, 0.2f, 0.05f);
            // 煙突は天井まで続く
            mesh.Box(Skin.Stone, 0f, (MantelTop + CeilingHeight) / 2f, 0.14f, 1.36f, CeilingHeight - MantelTop, 0.28f);
        }

        private static void AddFuel(FurnitureMesh mesh)
        {
            foreach (int side in new[] { -1, 1 })
            {
                // 薪を載せる、鉄の台
                float x = side * 0.27f;
                mesh.Box(Skin.Steel, x, 0.07f, 0.27f, 0.022f, 0.022f, 0.34f);
                mesh.Turned(Skin.Steel, x, 0.45f, 6, V(0.02f, 0.03f), V(0.05f, 0.016f), V(0.22f, 0.014f), V(0.24f, 0.028f), V(0.28f, 0.03f), V(0.3f, 0.012f));
                mesh.Box(Skin.Steel, x, 0.05f, 0.12f, 0.022f, 0.06f, 0.022f);
            }
            Log(mesh, new Vector3(-0.36f, 0.12f, 0.36f), new Vector3(0.34f, 0.12f, 0.34f), 0.05f);
            Log(mesh, new Vector3(-0.32f, 0.12f, 0.19f), new Vector3(0.36f, 0.115f, 0.2f), 0.055f);
            Log(mesh, new Vector3(-0.27f, 0.195f, 0.23f), new Vector3(0.29f, 0.22f, 0.31f), 0.042f);
        }

        private static void Log(FurnitureMesh mesh, Vector3 from, Vector3 to, float r) =>
            mesh.Mesh.Tube(from, to, r, 7, Cut(Skin.Bark, 0.7f, 0.12f, from), LogEnd);

        private static void AddMantel(FurnitureMesh mesh)
        {
            mesh.Box(Skin.Mahogany, 0f, 1.115f, 0.28f, 1.72f, 0.05f, 0.55f);
            mesh.Box(Skin.Mahogany, 0f, 1.17f, 0.29f, 1.84f, 0.06f, 0.58f);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Box(Skin.Mahogany, side * 0.7f, 1.05f, Depth + 0.02f, 0.09f, 0.09f, 0.05f);
                ComfortLooks.Candlestick(mesh, side * 0.72f, MantelTop, 0.42f);
            }
            // 止まった置き時計
            mesh.Box(Skin.Mahogany, 0f, MantelTop + 0.02f, 0.42f, 0.3f, 0.04f, 0.14f);
            mesh.Box(Skin.Mahogany, 0f, MantelTop + 0.14f, 0.42f, 0.23f, 0.22f, 0.11f);
            mesh.Box(Skin.Mahogany, 0f, MantelTop + 0.262f, 0.42f, 0.27f, 0.025f, 0.14f);
            mesh.Front(ClockFace, 0f, MantelTop + 0.145f, 0.4765f, 0.18f, 0.18f);
            // 雪山の絵
            const float X = 0f, Y = 2.08f, Z = 0.29f;
            mesh.Box(Skin.DarkWood, X, Y, Z, 1.02f, 0.78f, 0.02f);
            mesh.Front(Painting, X, Y, Z + 0.012f, 0.96f, 0.72f);
            StorageLooks.Frame(mesh, Skin.Brass, X, Y, Z + 0.008f, 1.06f, 0.82f, 0.055f);
        }

        private static Vector2 V(float height, float radius) => new Vector2(height, radius);
    }
}
