using System.Linq;
using HeatSeeker.Mansion;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// ガレージの内装を作り、館で使うプレハブ（シャッター、作業台、棚）の仮の箱と入れ替える。
    /// もう一度実行すると、形と絵を作り直す。当たり判定と、物を置く場所は変えない。
    /// </summary>
    public static class GarageRoomMenu
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Garage/";
        private const string PrefabFolder = "Assets/_HeatSeeker/Prefabs/Rooms/";
        private const string ShutterPath = PrefabFolder + "BrokenShutter.prefab";

        [MenuItem("HeatSeeker/ガレージの内装を作る")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // プレハブの中身だけを入れ替えて、館のシーンからの参照を残す
            GameObject shutter = PrefabUtility.LoadPrefabContents(ShutterPath);
            Clear(shutter.transform);
            FillShutter(shutter.transform);
            PrefabUtility.SaveAsPrefabAsset(shutter, ShutterPath);
            PrefabUtility.UnloadPrefabContents(shutter);

            Vector2 bench = FurnitureCatalog.SizeOf(FurnitureKind.Workbench), shelf = FurnitureCatalog.SizeOf(FurnitureKind.Shelf);
            Redress(FurnitureKind.Workbench, GarageModel.BuildWorkbench(bench.x, bench.y));
            Redress(FurnitureKind.Shelf, GarageModel.BuildShelf(shelf.x, shelf.y));

            Scene scene = EditorSceneManager.OpenScene(IntroSceneMenu.MansionScene);
            var builder = Object.FindObjectOfType<MansionBuilder>();
            if (builder == null)
            {
                Debug.LogError("館のシーンに、MansionBuilderがない");
                return;
            }
            UiParts.Assign(builder, "_parts.GarageWall", LoadWall());
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("ガレージの内装ができた。館を再生して、F1でガレージへ行くと見られる");
        }

        /// <summary>館に置く、壊れたシャッターと内装を作る。</summary>
        internal static GameObject BuildShutter()
        {
            var root = new GameObject("BrokenShutter");
            FillShutter(root.transform);
            return root;
        }

        // 館では後ろの壁に穴が開いていないので、真っ暗な板で外の夜に見せる
        private static void FillShutter(Transform root)
        {
            AddRoom(root);
            Material night = DoorMenu.LoadOrCreate("M_TempNight", new Color(0.008f, 0.01f, 0.018f));
            DoorMenu.Decorate(root, "Night", night, new Vector3(0f, 1.2f, 0.056f), new Vector3(3f, 2.4f, 0.01f));
            AddShutterAndSnow(root);
        }

        /// <summary>シャッターの板と雪の山のほかの、内装の全部。原点は、シャッターの付いた壁の中心の床。</summary>
        internal static void AddRoom(Transform root)
        {
            Add(root, "Floor", GarageModel.BuildFloor(), LoadMaterial("M_GarageFloor", "GarageFloor"));
            Add(root, "Ceiling", GarageModel.BuildCeiling(), LoadMaterial("M_GarageCeiling", "GarageCeiling"));
            Add(root, "ShutterWall", GarageModel.BuildShutterWall(), LoadWall());
            Add(root, "Fixtures", GarageModel.BuildFixtures(), LoadProps());
            Add(root, "ShutterFrame", GarageModel.BuildShutterFrame(), SnowcatMenu.LoadMaterial());
        }

        /// <summary>壊れたシャッターの板、その前に積もった雪、破れた所から吹き込む雪。</summary>
        internal static void AddShutterAndSnow(Transform root)
        {
            Add(root, "Shutter", GarageModel.BuildShutter(), SnowcatMenu.LoadMaterial());
            MeshRenderer snow = Add(root, "Snow", GarageModel.BuildSnow(), LoadSnow());
            Mesh mesh = snow.GetComponent<MeshFilter>().sharedMesh;
            MansionExteriorMenu.SmoothNormals(mesh);
            EditorUtility.SetDirty(mesh);
            ShutterModel.AddBlowingSnow(root, new Vector3(0.1f, 0.5f, 0.15f), new Vector3(2.4f, 0.8f, 0.05f), 200f, 3.5f);
        }

        /// <summary>ガレージの壁の、内側の見た目。</summary>
        internal static Material LoadWall() => LoadMaterial("M_GarageWall", "GarageWall");

        private static Material LoadProps() => LoadMaterial("M_GarageProps", "GarageProps", hasMipmaps: false);

        private static Material LoadSnow()
        {
            Material material = LoadOrCreate("M_GarageSnow");
            material.mainTexture = MansionExteriorMenu.LoadTexture(ExteriorSurface.Snow);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static MeshRenderer Add(Transform root, string name, AtlasMesh model, Material material) =>
            SnowcatMenu.AddPart(root, name, SnowcatMenu.SaveMeshAt($"{ArtFolder}Garage{name}.asset", model), material);

        // 当たり判定と物を置く場所は残し、箱の見た目だけを消して、作った形を付ける
        private static void Redress(FurnitureKind kind, AtlasMesh look)
        {
            string path = $"{PrefabFolder}Furniture/{kind}.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            foreach (MeshRenderer old in root.GetComponentsInChildren<MeshRenderer>(true).Where(part => part.gameObject != root).ToArray())
                Object.DestroyImmediate(old.gameObject);
            Add(root.transform, kind.ToString(), look, LoadProps());
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void Clear(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.GetChild(i).gameObject);
        }

        private static Material LoadMaterial(string name, string texture, bool hasMipmaps = true)
        {
            string path = $"{ArtFolder}{texture}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // 遠くのちらつきを抑える。1枚にいろいろな絵を詰めた物は、縮めると隣の絵がにじむので使わない
            importer.mipmapEnabled = hasMipmaps;
            // 壁の絵は、2の累乗ではない。大きさを変えられると、にじむ
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();

            Material material = LoadOrCreate(name);
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadOrCreate(string name)
        {
            string path = $"{ArtFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit"));
            // 大きな面が多く、歪ませると絵が激しく曲がる
            material.SetFloat("_TextureWarp", 0f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
