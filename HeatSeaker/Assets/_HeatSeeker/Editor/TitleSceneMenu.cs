using System.IO;
using HeatSeeker.Audio;
using HeatSeeker.Ending;
using HeatSeeker.Title;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// タイトルのシーンを作る。白い吹雪の中の館を斜めから見上げ、手前に木、左上に血の題名を置く。
    /// 一緒に、GameFlowプレハブのメニューも作り直す。もう一度実行すると、全部を作り直す。
    /// </summary>
    public static class TitleSceneMenu
    {
        private const string TitleScene = "Assets/_HeatSeeker/Scenes/Title.unity";
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Title/";
        private const int FlakeCount = 7000;

        // 吹雪の色。空も、遠くの物も、この色に消えていく
        private static readonly Color Whiteout = new Color(0.7f, 0.735f, 0.79f);
        private static readonly Vector3 Eye = new Vector3(-8.6f, 1.4f, 16.6f);
        private static readonly Vector3 LookPoint = new Vector3(5f, 4.8f, 4f);
        private static readonly Vector3 TreeFoot = new Vector3(-7.8f, 0f, 11.4f);
        private const float FieldOfView = 54f;
        private const float TreeTurn = 120f;

        [MenuItem("HeatSeeker/タイトルのシーンを作る")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!PauseMenuBuilder.Build()) return;

            Scene scene = EditorSceneManager.OpenScene(TitleScene, OpenSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);
            SetWeather();

            var root = new GameObject("Scenery");
            var mansion = (GameObject)PrefabUtility.InstantiatePrefab(MansionExteriorMenu.LoadOrCreate(), root.transform);
            mansion.transform.localPosition = Vector3.zero;
            Transform land = IntroArrival.AddSnowfield(root.transform);
            AddTree(land);
            AddBlizzard(land);
            AddSkyLight(root.transform);

            GameObject camera = AddCamera(root.transform);
            UiParts.Assign(root.AddComponent<TitleScenery>(), "_camera", camera.transform);
            AddWind(root.transform);
            AddLogo();
            IntroSceneMenu.CopyRetroCamera(scene, camera, null);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = root;
            Debug.Log("タイトルのシーンができた。このまま再生すると確かめられる");
        }

        private static void SetWeather()
        {
            RenderSettings.skybox = null;
            RenderSettings.reflectionIntensity = 0f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.8f, 0.84f, 0.92f);
            RenderSettings.ambientEquatorColor = new Color(0.36f, 0.4f, 0.47f);
            RenderSettings.ambientGroundColor = new Color(0.2f, 0.22f, 0.27f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Whiteout;
            RenderSettings.fogStartDistance = 7f;
            RenderSettings.fogEndDistance = 28f;
        }

        private static void AddTree(Transform land)
        {
            Material bark = LoadOrCreate("M_Bark", "HeatSeeker/Retro Lit");
            bark.mainTexture = LoadPicture("Bark");
            // すぐ手前の太い幹は、歪ませると絵が激しく曲がる
            bark.SetFloat("_TextureWarp", 0f);
            EditorUtility.SetDirty(bark);
            Transform tree = SnowcatMenu.AddPart(land, "Tree", SnowcatMenu.SaveMeshAt(ArtFolder + "Tree.asset", TitleTreeModel.Build()), bark).transform;
            tree.localPosition = TreeFoot;
            tree.localRotation = Quaternion.Euler(0f, TreeTurn, 0f);
        }

        // 白い景色の前でも見えるように、導入より多く、明るく、大きくする
        private static void AddBlizzard(Transform land)
        {
            Material flakes = LoadOrCreate("M_TitleBlizzard", "HeatSeeker/Blizzard");
            flakes.SetFloat("_Strength", 2.2f);
            flakes.SetFloat("_FlakeSize", 1.2f);
            EditorUtility.SetDirty(flakes);
            IntroRoad.AddRenderer(land, "Blizzard", IntroRoad.CreateFlakes("TitleBlizzard", FlakeCount), flakes);
        }

        // 雲の向こうの弱い光。壁の向きごとに明るさを変えて、館の角を分かるようにする
        private static void AddSkyLight(Transform root)
        {
            var sky = IntroSceneMenu.AddChild(root, "SkyLight", Vector3.zero).gameObject.AddComponent<Light>();
            sky.transform.localRotation = Quaternion.LookRotation(new Vector3(60f, -50f, -40f));
            sky.type = LightType.Directional;
            sky.color = new Color(0.92f, 0.95f, 1f);
            sky.intensity = 0.3f;
            sky.shadows = LightShadows.None;
        }

        private static GameObject AddCamera(Transform root)
        {
            GameObject target = IntroArrival.AddCamera(root, "Main Camera", Eye, FieldOfView);
            target.transform.localRotation = Quaternion.LookRotation(LookPoint - Eye);
            target.GetComponent<Camera>().backgroundColor = Whiteout;
            return target;
        }

        // 曲の後ろで、小さく吹雪を鳴らす
        private static void AddWind(Transform root)
        {
            var values = new SerializedObject(IntroSceneMenu.AddChild(root, "Wind", Vector3.zero).gameObject.AddComponent<SoundCue>());
            values.FindProperty("_sound").stringValue = SoundNames.OutsideBlizzard;
            values.FindProperty("_level").floatValue = 0.4f;
            values.FindProperty("_isLoop").boolValue = true;
            values.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddLogo()
        {
            // 絵の1ドットの、画面での大きさ
            const float Dot = 3f;
            Texture2D picture = LoadPicture("Logo");
            RectTransform logo = PauseMenuBuilder.AddPicture(UiParts.CreateCanvas("Screen").transform, "Logo", picture, new Rect(0f, 0f, 1f, 1f)).rectTransform;
            logo.anchorMin = logo.anchorMax = logo.pivot = new Vector2(0f, 1f);
            logo.anchoredPosition = new Vector2(96f, -72f);
            logo.sizeDelta = new Vector2(picture.width, picture.height) * Dot;
        }

        /// <summary>タイトルの絵を、ドットのまま読み込む。</summary>
        internal static Texture2D LoadPicture(string name)
        {
            string path = $"{ArtFolder}{name}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            // 木の皮だけは、縦にくり返して使う
            importer.wrapMode = name == "Bark" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material LoadOrCreate(string name, string shader)
        {
            string path = $"{ArtFolder}{name}.mat";
            if (!File.Exists(path)) AssetDatabase.CreateAsset(new Material(Shader.Find(shader)), path);
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }
    }
}
