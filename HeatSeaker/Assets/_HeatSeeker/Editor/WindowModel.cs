using System.Linq;
using HeatSeeker.Mansion;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 窓。後ろの壁に穴は開けず、外の吹雪を描く板（Blizzard Window）を、壁の表面に貼る。
    /// 原点は壁の中心の床の高さで、前（青い矢印）が部屋の内側を向く。
    /// </summary>
    internal static class WindowModel
    {
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Rooms/";
        private const string TextureFolder = "Assets/_HeatSeeker/Art/Windows/";
        private const float CasingWidth = 0.09f;
        private const float SashWidth = 0.035f;
        private const float BarWidth = 0.028f;
        // 壁の表面は、中心から0.05の所にある
        private const float PaneZ = 0.056f;
        private const float CasingZ = 0.07f;
        private const float SashZ = 0.072f;
        private const float ShardZ = 0.068f;

        // 枠に残った破片。始まりと終わり（辺の長さに対する割合）、長さ（m）、先のずれ（m）
        private static readonly Vector4[] BottomShards =
        {
            new Vector4(0f, 0.1f, 0.34f, -0.02f), new Vector4(0.09f, 0.2f, 0.16f, 0.03f), new Vector4(0.24f, 0.36f, 0.1f, -0.03f),
            new Vector4(0.62f, 0.7f, 0.08f, 0.02f), new Vector4(0.74f, 0.88f, 0.15f, 0.04f), new Vector4(0.87f, 1f, 0.29f, 0.03f),
        };
        private static readonly Vector4[] TopShards =
        {
            new Vector4(0f, 0.13f, 0.3f, 0.01f), new Vector4(0.12f, 0.24f, 0.17f, -0.03f), new Vector4(0.3f, 0.4f, 0.09f, 0.02f),
            new Vector4(0.6f, 0.72f, 0.12f, 0.03f), new Vector4(0.82f, 1f, 0.4f, 0.02f),
        };
        private static readonly Vector4[] SideShards =
        {
            new Vector4(0.24f, 0.34f, 0.12f, 0.05f), new Vector4(0.42f, 0.5f, 0.17f, -0.06f), new Vector4(0.62f, 0.72f, 0.1f, 0.04f),
        };

        // 床に落ちた破片。x、z、向き（度）、大きさ
        private static readonly Vector4[] FallenShards =
        {
            new Vector4(-0.42f, 0.78f, 20f, 0.09f), new Vector4(-0.2f, 0.9f, 75f, 0.06f), new Vector4(0.02f, 0.8f, 140f, 0.07f),
            new Vector4(0.16f, 1.02f, 200f, 0.045f), new Vector4(0.34f, 0.84f, 260f, 0.1f), new Vector4(0.5f, 0.74f, 310f, 0.05f),
        };

        /// <param name="isTall">サンルームの、床の近くから天井まである窓か</param>
        public static GameObject Build(string name, bool isTall, bool isBroken)
        {
            var root = new GameObject(name);
            var window = root.AddComponent<MansionWindow>();
            if (isBroken) SetSound(window);
            Dress(root, isTall, isBroken);
            return root;
        }

        /// <summary>見た目を付け替える。風の聞こえ方は変えない。</summary>
        public static void Dress(GameObject root, bool isTall, bool isBroken)
        {
            Transform body = root.transform;
            foreach (Transform old in body.Cast<Transform>().ToList()) Object.DestroyImmediate(old.gameObject);

            Rect pane = PaneOf(isTall);
            DoorMenu.Decorate(body, "Outside", LoadOrCreateView(isBroken), new Vector3(0f, pane.center.y, PaneZ), new Vector3(pane.width, pane.height, 0.008f));

            string file = TextureFolder + (isBroken ? "Broken" : "") + (isTall ? "TallWindow" : "Window");
            SnowcatMenu.AddPart(body, "Frame", SnowcatMenu.SaveMeshAt(file + "Frame.asset", BuildFrame(isTall, isBroken)), FurnitureModels.LoadMaterial());
            if (!isBroken) return;

            PropParts.Add(body, "Shards", isTall ? "TallWindowShards" : "WindowShards", BuildShards(pane));
            SnowcatMenu.AddPart(body, "Snow", SnowcatMenu.SaveMeshAt(file + "Snow.asset", BuildSnow(pane)), EntranceModel.LoadSnow());
            ShutterModel.AddBlowingSnow(body, new Vector3(0f, pane.center.y, 0.12f), new Vector3(pane.width * 0.8f, pane.height * 0.7f, 0.05f), 90f, 2.6f);
        }

        // ガラスの範囲（m）
        internal static Rect PaneOf(bool isTall) =>
            isTall ? Rect.MinMaxRect(-0.67f, 0.3f, 0.67f, 2.7f) : Rect.MinMaxRect(-0.55f, 0.85f, 0.55f, 2.2f);

        // ---- 木の枠 ----

        internal static AtlasMesh BuildFrame(bool isTall, bool isBroken)
        {
            Rect pane = PaneOf(isTall);
            var mesh = new FurnitureMesh();
            AddCasing(mesh, pane);

            foreach (int side in new[] { -1, 1 })
                Wood(mesh, side * (pane.width - SashWidth) / 2f, pane.center.y, SashZ, SashWidth, pane.height, 0.028f);
            Wood(mesh, 0f, pane.yMax - SashWidth / 2f, SashZ, pane.width, SashWidth, 0.026f);
            Wood(mesh, 0f, pane.yMin + SashWidth / 2f, SashZ, pane.width, SashWidth, 0.026f);

            // 上下の窓が重なる、太い桟の高さ
            float rail = pane.yMin + pane.height * (isTall ? 0.72f : 0.55f);
            if (isBroken) AddBrokenBars(mesh, pane, rail);
            else
            {
                Wood(mesh, 0f, pane.center.y, SashZ - 0.002f, BarWidth, pane.height, 0.02f);
                Wood(mesh, 0f, rail, SashZ + 0.004f, pane.width, 0.045f, 0.034f);
                // 真鍮の留め金
                mesh.Box(FurnitureSkin.Brass, 0f, rail + 0.006f, SashZ + 0.026f, 0.05f, 0.016f, 0.012f);
                mesh.Box(FurnitureSkin.Brass, 0.014f, rail + 0.016f, SashZ + 0.034f, 0.034f, 0.009f, 0.012f);
            }
            return mesh.Mesh;
        }

        // 壁に付いた、飾りのある縁
        private static void AddCasing(FurnitureMesh mesh, Rect pane)
        {
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * (pane.width + CasingWidth) / 2f;
                Wood(mesh, x, pane.center.y, CasingZ, CasingWidth, pane.height, 0.05f);
                // 縦に通った、2本の盛り上がり
                foreach (int edge in new[] { -1, 1 }) Wood(mesh, x + edge * 0.034f, pane.center.y, CasingZ + 0.006f, 0.016f, pane.height, 0.05f);
                // 上の角の、四角い飾り
                Wood(mesh, x, pane.yMax + 0.05f, CasingZ + 0.008f, 0.112f, 0.112f, 0.064f);
                Wood(mesh, x, pane.yMax + 0.05f, CasingZ + 0.014f, 0.062f, 0.062f, 0.064f);
            }
            Wood(mesh, 0f, pane.yMax + 0.045f, CasingZ, pane.width, CasingWidth, 0.05f);
            Wood(mesh, 0f, pane.yMax + 0.011f, CasingZ + 0.006f, pane.width, 0.016f, 0.05f);
            Wood(mesh, 0f, pane.yMax + 0.12f, CasingZ + 0.02f, pane.width + 0.3f, 0.028f, 0.09f);
            Wood(mesh, 0f, pane.yMin - 0.022f, 0.115f, pane.width + 0.28f, 0.044f, 0.14f);
            Wood(mesh, 0f, pane.yMin - 0.085f, 0.064f, pane.width + 0.18f, 0.082f, 0.038f);
        }

        // 縦の桟は上だけ残り、横の桟は途中で折れて、右の切れ端がぶら下がっている
        private static void AddBrokenBars(FurnitureMesh mesh, Rect pane, float rail)
        {
            Wood(mesh, 0f, (rail + pane.yMax) / 2f, SashZ - 0.002f, BarWidth, pane.yMax - rail, 0.02f);
            float end = pane.xMin + pane.width * 0.56f;
            Wood(mesh, (pane.xMin + end) / 2f, rail, SashZ + 0.004f, end - pane.xMin, 0.045f, 0.034f);
            Splinter(mesh, new Vector3(end, rail, SashZ + 0.004f), 0f);

            Quaternion hanging = Quaternion.Euler(0f, 0f, 16f);
            var center = new Vector3(pane.xMax - 0.13f, rail - 0.035f, SashZ + 0.008f);
            mesh.Block(FurnitureSkin.Mahogany, center, new Vector3(0.24f, 0.045f, 0.034f), hanging);
            Splinter(mesh, center + hanging * Vector3.left * 0.12f, 196f);

            Quaternion leaning = Quaternion.Euler(0f, 0f, 9f);
            var lower = new Vector3(0.02f, pane.yMin + 0.1f, SashZ + 0.004f);
            mesh.Block(FurnitureSkin.Mahogany, lower, new Vector3(BarWidth, 0.2f, 0.02f), leaning);
            Splinter(mesh, lower + leaning * Vector3.up * 0.1f, 99f);
        }

        // 折れ口の、白っぽいささくれ
        private static void Splinter(FurnitureMesh mesh, Vector3 end, float angle)
        {
            Quaternion turn = Quaternion.Euler(0f, 0f, angle);
            float[] lengths = { 0.03f, 0.062f, 0.02f, 0.045f };
            for (int i = 0; i < lengths.Length; i++)
                mesh.Block(FurnitureSkin.Oak, end + turn * new Vector3(lengths[i] / 2f - 0.004f, (i - 1.5f) * 0.0075f, 0f), new Vector3(lengths[i], 0.006f, 0.014f), turn);
        }

        private static void Wood(FurnitureMesh mesh, float x, float y, float z, float w, float h, float d) =>
            mesh.Box(FurnitureSkin.Mahogany, x, y, z, w, h, d);

        // ---- 割れたガラス ----

        internal static AtlasMesh BuildShards(Rect pane)
        {
            var mesh = new AtlasMesh();
            AddShards(mesh, BottomShards, new Vector2(pane.xMin, pane.yMin), Vector2.right, pane.width, Vector2.up);
            AddShards(mesh, TopShards, new Vector2(pane.xMin, pane.yMax), Vector2.right, pane.width, Vector2.down);
            AddShards(mesh, SideShards, new Vector2(pane.xMin, pane.yMin), Vector2.up, pane.height, Vector2.right);
            AddShards(mesh, SideShards, new Vector2(pane.xMax, pane.yMax), Vector2.down, pane.height, Vector2.left);
            foreach (Vector4 fallen in FallenShards) AddFallenShard(mesh, fallen);
            return mesh;
        }

        /// <param name="inward">枠から、ガラスの内側への向き</param>
        private static void AddShards(AtlasMesh mesh, Vector4[] shards, Vector2 corner, Vector2 along, float length, Vector2 inward)
        {
            // 枠の下に少し隠れた所から生やす
            Vector2 start = corner + inward * (SashWidth - 0.006f);
            foreach (Vector4 shard in shards)
            {
                Vector2 tip = start + along * ((shard.x + shard.y) / 2f * length + shard.w) + inward * shard.z;
                PropParts.AddShard(mesh, OnPane(start + along * (shard.x * length)), OnPane(start + along * (shard.y * length)), OnPane(tip), Vector3.forward, 0.004f);
            }
        }

        private static Vector3 OnPane(Vector2 point) => new Vector3(point.x, point.y, ShardZ);

        /// <summary>床に寝ている破片。x、z、向き（度）、大きさ。</summary>
        internal static void AddFallenShard(AtlasMesh mesh, Vector4 shard)
        {
            Quaternion turn = Quaternion.Euler(4f, shard.z, 3f);
            var center = new Vector3(shard.x, 0.009f, shard.y);
            PropParts.AddShard(mesh, center + turn * new Vector3(-0.32f, 0f, -0.3f) * shard.w, center + turn * new Vector3(0.38f, 0f, -0.18f) * shard.w,
                center + turn * new Vector3(0.05f, 0f, 0.6f) * shard.w, turn * Vector3.up, shard.w * 0.05f);
        }

        // ---- 吹き込んだ雪 ----

        // 窓の台の上と、その下の床に積もっている
        internal static AtlasMesh BuildSnow(Rect pane)
        {
            var mesh = new AtlasMesh();
            AddDrift(mesh, pane.width * 0.94f, pane.yMin - 0.004f, 0.07f, 0.1f, 0.055f, 5);
            AddDrift(mesh, pane.width + 0.3f, -0.004f, 0.05f, 0.72f, 0.16f, 8);
            return mesh;
        }

        /// <summary>奥が高く、手前と左右へなだらかに消える、雪の山。</summary>
        /// <param name="back">奥の端のz</param>
        private static void AddDrift(AtlasMesh mesh, float width, float y, float back, float depth, float height, int seed)
        {
            const int Columns = 12, Rows = 5;
            var random = new System.Random(seed);
            var points = new Vector3[Columns + 1, Rows + 1];
            for (int column = 0; column <= Columns; column++)
            {
                float across = column / (float)Columns, middle = Mathf.Sin(across * Mathf.PI);
                // 端を丸くする
                float round = (middle + Mathf.Sqrt(Mathf.Max(0f, middle))) / 2f;
                float reach = depth * round * Mathf.Lerp(0.7f, 1f, (float)random.NextDouble());
                float peak = height * middle * Mathf.Lerp(0.65f, 1f, (float)random.NextDouble());
                for (int row = 0; row <= Rows; row++)
                {
                    float out01 = row / (float)Rows, slope = (1f - out01) * (1f - out01) * (1f + 0.8f * out01);
                    float bump = row == 0 || row == Rows ? 1f : Mathf.Lerp(0.8f, 1.2f, (float)random.NextDouble());
                    points[column, row] = new Vector3((0.5f - across) * width, y + peak * slope * bump, back + reach * out01);
                }
            }
            for (int column = 0; column < Columns; column++)
                for (int row = 0; row < Rows; row++)
                    mesh.Quad(points[column, row + 1], points[column + 1, row + 1], points[column + 1, row], points[column, row],
                        new Rect(column / (float)Columns, 1f - (row + 1) / (float)Rows * depth, 1f / Columns, depth / Rows));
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
