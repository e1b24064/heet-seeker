using HeatSeeker.Mansion;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 仮の窓。後ろの壁に穴は開けず、外の吹雪を描く板（Blizzard Window）を、壁の表面に貼る。
    /// 原点は壁の中心の床の高さで、前（青い矢印）が部屋の内側を向く。
    /// </summary>
    internal static class WindowModel
    {
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Rooms/";
        private const string TextureFolder = "Assets/_HeatSeeker/Art/Windows/";
        private const float FrameWidth = 0.09f;
        // 壁の表面は、中心から0.05の所にある
        private const float PaneZ = 0.056f;
        private const float FrameZ = 0.075f;

        /// <param name="isTall">サンルームの、床の近くから天井まである窓か</param>
        public static GameObject Build(string name, bool isTall, bool isBroken)
        {
            Material wood = DoorMenu.LoadOrCreate("M_TempWindowFrame", new Color(0.16f, 0.1f, 0.07f));
            float width = isTall ? 1.34f : 1.1f;
            float bottom = isTall ? 0.3f : 0.85f;
            float top = isTall ? 2.7f : 2.2f;
            float middle = (bottom + top) / 2f;
            float height = top - bottom;

            var root = new GameObject(name);
            var window = root.AddComponent<MansionWindow>();
            Transform body = root.transform;

            Box(body, "Outside", LoadOrCreateView(isBroken), 0f, middle, PaneZ, width, height, 0.008f, 0f);
            for (int side = -1; side <= 1; side += 2)
                Box(body, "Frame", wood, side * (width + FrameWidth) / 2f, middle, FrameZ, FrameWidth, height + FrameWidth * 2f, 0.06f, 0f);
            Box(body, "Frame", wood, 0f, top + FrameWidth / 2f, FrameZ, width, FrameWidth, 0.06f, 0f);
            Box(body, "Sill", wood, 0f, bottom - FrameWidth / 2f, FrameZ + 0.03f, width + 0.22f, FrameWidth * 0.7f, 0.13f, 0f);

            float bar = bottom + height * (isTall ? 0.72f : 0.55f);
            if (isBroken) AddBrokenPanes(body, wood, width, bottom, top, bar);
            else
            {
                Box(body, "Bar", wood, 0f, middle, FrameZ, 0.04f, height, 0.03f, 0f);
                Box(body, "Bar", wood, 0f, bar, FrameZ, width, 0.04f, 0.03f, 0f);
            }

            if (isBroken) SetSound(window);
            return root;
        }

        // 桟は折れ、枠にガラスの破片が残り、床に雪が積もっている
        private static void AddBrokenPanes(Transform body, Material wood, float width, float bottom, float top, float bar)
        {
            Material glass = DoorMenu.LoadOrCreate("M_TempShard", new Color(0.3f, 0.38f, 0.42f));
            Material snow = DoorMenu.LoadOrCreate("M_TempSnow", new Color(0.62f, 0.68f, 0.75f));
            float left = -width / 2f;
            float right = width / 2f;

            Box(body, "Bar", wood, 0f, (bar + top) / 2f, FrameZ, 0.04f, top - bar, 0.03f, 0f);
            Box(body, "Bar", wood, left + width * 0.27f, bar, FrameZ, width * 0.54f, 0.04f, 0.03f, 0f);
            Box(body, "Bar", wood, right - 0.1f, bar - 0.03f, FrameZ + 0.01f, 0.22f, 0.04f, 0.03f, -14f);
            Box(body, "Bar", wood, 0.03f, bar - 0.12f, FrameZ + 0.01f, 0.04f, 0.24f, 0.03f, 11f);

            // 枠から内側へ、とがって残る
            Shard(body, glass, left + 0.05f, bottom + 0.14f, 0.3f, -16f);
            Shard(body, glass, left + 0.16f, bottom + 0.07f, 0.17f, 9f);
            Shard(body, glass, left + 0.33f, bottom + 0.05f, 0.12f, -22f);
            Shard(body, glass, right - 0.06f, bottom + 0.12f, 0.26f, 19f);
            Shard(body, glass, right - 0.2f, bottom + 0.05f, 0.13f, -8f);
            Shard(body, glass, left + 0.07f, top - 0.14f, 0.3f, 14f);
            Shard(body, glass, left + 0.22f, top - 0.07f, 0.16f, -12f);
            Shard(body, glass, right - 0.08f, top - 0.18f, 0.36f, -11f);
            Shard(body, glass, right - 0.03f, bar + 0.2f, 0.2f, 48f);
            Shard(body, glass, left + 0.04f, bar - 0.16f, 0.2f, -52f);

            Box(body, "Snow", snow, 0f, bottom + 0.02f, 0.11f, width * 0.92f, 0.06f, 0.12f, 1f);
            Box(body, "Snow", snow, 0.05f, 0.025f, 0.4f, width + 0.15f, 0.05f, 0.62f, 0f);
            Box(body, "Snow", snow, -0.08f, 0.08f, 0.26f, width * 0.75f, 0.1f, 0.36f, 0f);

            ShutterModel.AddBlowingSnow(body, new Vector3(0f, (bottom + top) / 2f, 0.12f),
                new Vector3(width * 0.8f, (top - bottom) * 0.7f, 0.05f), 90f, 2.6f);
        }

        private static void Shard(Transform body, Material glass, float x, float y, float length, float angle) =>
            Box(body, "Shard", glass, x, y, FrameZ - 0.006f, 0.035f, length, 0.006f, angle);

        private static void Box(Transform parent, string name, Material material, float x, float y, float z,
            float width, float height, float depth, float angle)
        {
            GameObject box = DoorMenu.Decorate(parent, name, material, new Vector3(x, y, z), new Vector3(width, height, depth));
            box.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        // 割れた窓は、離れていても聞こえる
        private static void SetSound(MansionWindow window)
        {
            var serialized = new SerializedObject(window);
            serialized.FindProperty("_isBroken").boolValue = true;
            serialized.FindProperty("_near").floatValue = 1.5f;
            serialized.FindProperty("_far").floatValue = 7f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Texture2D LoadTexture(string file, TextureWrapMode wrap)
        {
            string path = TextureFolder + file;
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            // 値をそのまま計算に使うので、色として扱わせない
            importer.sRGBTexture = false;
            importer.wrapModeU = wrap;
            importer.wrapModeV = TextureWrapMode.Clamp;
            // 遠い木がちらつかないように、小さい絵も用意させる
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material LoadOrCreateView(bool isBroken)
        {
            string path = MaterialFolder + (isBroken ? "M_BlizzardBroken.mat" : "M_Blizzard.mat");
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Blizzard Window"));
            // ガラスがなければ、火は映らず、いつでも外が見える
            material.SetFloat("_Glass", isBroken ? 0f : 1f);
            material.SetTexture("_Trees", LoadTexture("WindowTrees.png", TextureWrapMode.Clamp));
            // 山はぐるっと一周つながっている
            material.SetTexture("_Mountains", LoadTexture("WindowMountains.png", TextureWrapMode.Repeat));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
