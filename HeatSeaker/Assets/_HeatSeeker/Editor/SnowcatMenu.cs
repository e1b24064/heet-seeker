using System.Collections.Generic;
using HeatSeeker.Escape;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 除雪車のプレハブの、仮の箱の見た目を、作った形に入れ替える。もう一度実行すると、形と絵を作り直す。
    /// 当たり判定と、調整した値は変えない。
    /// </summary>
    public static class SnowcatMenu
    {
        private const string PrefabPath = "Assets/_HeatSeeker/Prefabs/Rooms/Snowcat.prefab";
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Snowcat/";
        private const string BodyName = "Body";
        private const string TracksName = "Tracks";
        private const float CleatHalfWidth = 0.21f;
        private const float WheelWidth = 0.34f;
        internal const float SteeringTilt = 35f;

        [MenuItem("HeatSeeker/除雪車の見た目を作る")]
        private static void Create()
        {
            // 中身だけを入れ替えて、館のシーンからの参照を残す
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            Dress(root);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            AssetDatabase.SaveAssets();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Debug.Log($"除雪車の見た目を作った：{PrefabPath}");
        }

        /// <summary>見た目の中で、外から動かす部品。</summary>
        internal struct Look
        {
            public Transform Body;
            public Transform SteeringWheel;
            public List<Object> Lenses;
            public List<Object> Lamps;
            public SnowcatTracks Tracks;
        }

        /// <summary>館に置く除雪車に、見た目を付ける。前の見た目は消す。</summary>
        internal static void Dress(GameObject root)
        {
            Look look = Build(root);
            var snowcat = root.GetComponent<Snowcat>();
            UiParts.Assign(snowcat, "_body", look.Body);
            AssignList(snowcat, "_lamps", look.Lamps);
            AssignList(snowcat, "_lenses", look.Lenses);
        }

        /// <summary>見た目だけを作る。</summary>
        internal static Look Build(GameObject root)
        {
            Transform body = Empty(root.transform, BodyName);
            Transform tracks = Empty(root.transform, TracksName);
            Material paint = LoadMaterial();
            Material dark = DoorMenu.LoadOrCreate("M_TempRubber", new Color(0.08f, 0.08f, 0.08f));

            var glass = new AtlasMesh();
            AddPart(body, "Hull", SnowcatModel.BuildBody(glass), paint);
            AddPart(body, "Glass", glass, LoadGlass());
            AddPart(body, "Blade", SnowcatModel.BuildBlade(), paint);
            Transform steering = AddPart(body, "SteeringWheel", SnowcatModel.BuildSteeringWheel(), paint).transform;
            steering.localPosition = SnowcatModel.SteeringPoint;
            steering.localRotation = Quaternion.Euler(SteeringTilt, 0f, 0f);

            var lenses = new List<Object>();
            Mesh lens = SaveMesh("Lens", SnowcatModel.BuildLens());
            foreach (int side in new[] { -1, 1 })
            {
                MeshRenderer placed = AddPart(body, "Lens", lens, paint);
                placed.transform.localPosition = SnowcatModel.LightPoint(side);
                lenses.Add(placed);
            }

            var lamps = new List<Object>();
            Mesh lamp = SaveMesh("Lamp", SnowcatModel.BuildLamp());
            for (int i = 0; i < 4; i++)
            {
                MeshRenderer placed = AddPart(body, "Lamp", lamp, dark);
                placed.transform.localPosition = SnowcatModel.LampPoint(i);
                lamps.Add(placed);
            }

            return new Look { Body = body, SteeringWheel = steering, Lenses = lenses, Lamps = lamps, Tracks = AddTracks(root, tracks, paint) };
        }

        private static SnowcatTracks AddTracks(GameObject root, Transform parent, Material paint)
        {
            Mesh belt = SaveMesh("Belt", SnowcatModel.BuildBelt());
            Mesh cleat = SaveMesh("Cleats", SnowcatModel.BuildCleats(CleatHalfWidth));
            Mesh wheel = SaveMesh("Wheel", SnowcatModel.BuildWheel());
            var cleats = new List<Object>();
            var wheels = new List<Object>();
            foreach (int side in new[] { -1, 1 })
            {
                Transform track = Empty(parent, side < 0 ? "Left" : "Right");
                track.localPosition = new Vector3(side * SnowcatModel.TrackSide, 0f, 0f);
                AddPart(track, "Belt", belt, paint);
                cleats.Add(AddPart(track, "Cleats", cleat, paint).GetComponent<MeshFilter>());
                foreach (Vector3 place in SnowcatModel.Wheels)
                {
                    Transform placed = AddPart(track, "Wheel", wheel, paint).transform;
                    placed.localPosition = new Vector3(0f, place.y, place.x);
                    placed.localScale = new Vector3(WheelWidth, place.z, place.z);
                    wheels.Add(placed);
                }
            }

            var rolling = root.GetComponent<SnowcatTracks>();
            if (rolling == null) rolling = root.AddComponent<SnowcatTracks>();
            AssignList(rolling, "_cleats", cleats);
            AssignList(rolling, "_wheels", wheels);
            return rolling;
        }

        // 同じ名前の子があれば中を空にし、なければ作る
        private static Transform Empty(Transform parent, string name)
        {
            Transform found = parent.Find(name);
            if (found == null)
            {
                found = new GameObject(name).transform;
                found.SetParent(parent, false);
            }
            for (int i = found.childCount - 1; i >= 0; i--) Object.DestroyImmediate(found.GetChild(i).gameObject);
            return found;
        }

        private static MeshRenderer AddPart(Transform parent, string name, AtlasMesh model, Material material) =>
            AddPart(parent, name, SaveMesh(name, model), material);

        internal static MeshRenderer AddPart(Transform parent, string name, Mesh mesh, Material material)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var placed = part.AddComponent<MeshRenderer>();
            placed.sharedMaterial = material;
            return placed;
        }

        // 前に作った物があれば中身だけを入れ替えて、参照を残す
        private static Mesh SaveMesh(string name, AtlasMesh model) => SaveMeshAt($"{ArtFolder}Snowcat{name}.asset", model);

        internal static Mesh SaveMeshAt(string path, AtlasMesh model)
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();

            mesh.Clear();
            mesh.SetVertices(model.Vertices);
            mesh.SetUVs(0, model.Uvs);
            mesh.SetTriangles(model.Triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            if (isNew) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        internal static Material LoadMaterial()
        {
            const string TexturePath = ArtFolder + "Snowcat.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // 1枚にいろいろな絵を詰めているので、縮めると隣の絵がにじむ
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();

            Material material = LoadOrCreate("M_Snowcat", "HeatSeeker/Retro Lit");
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
            material.SetFloat("_TextureWarp", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadGlass() => LoadOrCreate("M_SnowcatGlass", "HeatSeeker/Cab Glass");

        private static Material LoadOrCreate(string name, string shader)
        {
            string path = $"{ArtFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        internal static void AssignList(Object target, string field, List<Object> values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
