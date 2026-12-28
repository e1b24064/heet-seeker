using System;
using System.Linq;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Fire;
using HeatSeeker.Intro;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 導入の後半、館の前の場面を作る。原点は玄関の真ん中の地面で、zが正面（館から離れる向き）。
    /// </summary>
    internal static class IntroArrival
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Intro/";
        private const string ControlsPath = "Assets/_HeatSeeker/Data/HeatSeekerControls.inputactions";
        private const string ProfilePath = "Assets/_HeatSeeker/Data/OutsideDarkness.asset";
        private const string LighterPath = "Assets/_HeatSeeker/Data/Items/Lighter.asset";
        private const int FlakeCount = 3200;

        /// <param name="addConversation">渡した物に、会話の仕組みを付ける</param>
        public static ArrivalDirector Build(TextTable texts, Curtain curtain, Func<GameObject, ConversationPresenter> addConversation)
        {
            var root = new GameObject("Arrival");
            // 館の中より遠くまで見えるようにして、その先は吹雪に沈める
            SaveDarkness(ProfilePath, new Color(0.24f, 0.28f, 0.38f), new Color(0.15f, 0.16f, 0.21f), new Color(0.07f, 0.07f, 0.08f), 14f, 80f);
            IntroSceneMenu.AddDarkness(root, ProfilePath);
            var mansion = (GameObject)PrefabUtility.InstantiatePrefab(MansionExteriorMenu.LoadOrCreate(), root.transform);
            mansion.transform.localPosition = Vector3.zero;
            AddLand(root.transform);
            // 雪の照り返し。車が去った後も、玄関の場所だけは分かるようにする
            IntroCar.AddLight(root.transform, "PorchGlow", new Vector3(0f, 3.3f, 7.4f), new Color(0.5f, 0.6f, 0.9f), 15f, 0.4f);

            CarDrive car = AddCar(root.transform);
            GameObject overhead = AddCamera(root.transform, "OverheadCamera", new Vector3(12f, 30f, 40f), 46f);
            overhead.AddComponent<OverheadView>();
            PlayerInputReader player = AddPlayer(root.transform, out Transform eyes);
            FrontDoor door = AddDoor(root.transform, player, eyes);
            AddLighter(player, eyes, door);

            var director = root.AddComponent<ArrivalDirector>();
            UiParts.Assign(director, "_conversation", addConversation(root));
            UiParts.Assign(director, "_curtain", curtain);
            UiParts.Assign(director, "_car", car);
            UiParts.Assign(director, "_overhead", overhead);
            UiParts.Assign(director, "_player", player);
            UiParts.Assign(director, "_eyes", eyes);
            UiParts.Assign(director, "_door", door);
            UiParts.Assign(director, "_hud", AddHud(root.transform, texts, door, player.GetComponent<PlayerMovement>()));
            return director;
        }

        /// <summary>場面の暗さを作る。一度作った後は、手で変えた値を残す。</summary>
        /// <param name="fadeStart">ここから先が、だんだん見えなくなる（m）</param>
        /// <param name="fadeEnd">ここから先は、夜の色に沈む（m）</param>
        internal static void SaveDarkness(string path, Color up, Color side, Color down, float fadeStart, float fadeEnd)
        {
            if (AssetDatabase.LoadAssetAtPath<DarknessProfile>(path) != null) return;

            var profile = ScriptableObject.CreateInstance<DarknessProfile>();
            var values = new SerializedObject(profile);
            values.FindProperty("_up").colorValue = up;
            values.FindProperty("_side").colorValue = side;
            values.FindProperty("_down").colorValue = down;
            values.FindProperty("_fadeStart").floatValue = fadeStart;
            values.FindProperty("_fadeEnd").floatValue = fadeEnd;
            values.FindProperty("_fadeColor").colorValue = IntroSceneMenu.NightColor;
            values.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(profile, path);
        }

        private static void AddLand(Transform root)
        {
            Transform land = AddSnowfield(root);
            IntroRoad.AddRenderer(land, "Blizzard", IntroRoad.CreateFlakes("Blizzard", FlakeCount), IntroRoad.LoadOrCreate("M_Blizzard", "HeatSeeker/Blizzard"));

            // 館の前から離れられないようにする、見えない壁
            AddWall(land, new Vector3(-17f, 3f, 12f), new Vector3(1f, 8f, 30f));
            AddWall(land, new Vector3(17f, 3f, 12f), new Vector3(1f, 8f, 30f));
            AddWall(land, new Vector3(0f, 3f, 26f), new Vector3(36f, 8f, 1f));
        }

        /// <summary>館の前の雪の地面と、わだちと、まわりの林を置く。</summary>
        internal static Transform AddSnowfield(Transform root)
        {
            ArrivalModel model = ArrivalModel.Build();
            Transform land = IntroSceneMenu.AddChild(root, "Land", Vector3.zero);
            Texture2D roadside = IntroRoad.LoadTexture();

            Mesh ground = MansionExteriorMenu.SaveMesh(model.Ground, ArtFolder + "ArrivalGround.asset", isSingle: true, isSmooth: true);
            IntroRoad.AddRenderer(land, "Ground", ground, LoadMaterial("M_Snowfield", MansionExteriorMenu.LoadTexture(ExteriorSurface.Snow)))
                .gameObject.AddComponent<MeshCollider>().sharedMesh = ground;
            Material tracks = LoadMaterial("M_SnowTracks", roadside);
            // 道の絵の雪を、まわりの雪の明るさにそろえて、端の境目を目立たなくする
            tracks.color = new Color(1.08f, 1.09f, 1.08f);
            IntroRoad.AddRenderer(land, "Tracks", MansionExteriorMenu.SaveMesh(model.Tracks, ArtFolder + "ArrivalTracks.asset", isSingle: true), tracks);

            Material leaves = LoadMaterial("M_SnowTrees", roadside);
            leaves.SetFloat("_Cutoff", 0.5f);
            Transform trees = IntroRoad.AddRenderer(land, "Trees", MansionExteriorMenu.SaveMesh(model.Trees, ArtFolder + "ArrivalTrees.asset", isSingle: true), leaves);
            // 影は絵の形に切り抜けないので、付けない
            trees.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return land;
        }

        private static void AddWall(Transform parent, Vector3 center, Vector3 size) =>
            IntroSceneMenu.AddChild(parent, "Border", center).gameObject.AddComponent<BoxCollider>().size = size;

        internal static Material LoadMaterial(string name, Texture2D texture)
        {
            Material material = IntroRoad.LoadOrCreate(name, "HeatSeeker/Retro Lit");
            material.mainTexture = texture;
            // 大きな面が多く、歪ませると絵が激しく曲がる
            material.SetFloat("_TextureWarp", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static CarDrive AddCar(Transform root)
        {
            Transform car = IntroSceneMenu.AddChild(root, "Car", ArrivalModel.Approach[0]);
            Transform body = IntroSceneMenu.AddChild(car, "Body", Vector3.up * IntroSceneMenu.CarHeight);
            GameObject model = IntroCar.Build(body);
            Transform[] tires = model.GetComponentsInChildren<Transform>().Where(part => part.name.Contains("Tire")).ToArray();
            IntroSceneMenu.AddDriver(body, IntroSceneMenu.AddWheel(body, model));

            var box = car.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(-0.08f, 0.75f, -0.38f);
            box.size = new Vector3(1.75f, 1.5f, 4.7f);

            Transform lamp = IntroSceneMenu.AddChild(car, "HeadLight", new Vector3(-0.08f, 0.62f, 2.05f));
            lamp.localRotation = Quaternion.Euler(1.5f, 0f, 0f);
            var beam = lamp.gameObject.AddComponent<Light>();
            beam.type = LightType.Spot;
            beam.color = new Color(1f, 0.92f, 0.74f);
            beam.range = 55f;
            beam.spotAngle = 78f;
            beam.intensity = 1.9f;
            // 玄関の柱や窓枠の影が、壁の上を流れる
            beam.shadows = LightShadows.Hard;
            beam.renderMode = LightRenderMode.ForcePixel;
            IntroCar.AddLight(car, "TailLight", new Vector3(-0.08f, 0.62f, -2.95f), new Color(1f, 0.08f, 0.04f), 5.5f, 1f);

            // 車の中の、弱い明かり。止まっている間、上から見ても人がいると分かる
            IntroCar.AddLight(car, "CabinLight", new Vector3(-0.08f, 1.15f, -0.2f), new Color(1f, 0.66f, 0.36f), 1.9f, 0.9f);

            var drive = car.gameObject.AddComponent<CarDrive>();
            SetPath(drive, "_approach", ArrivalModel.Approach);
            SetPath(drive, "_departure", ArrivalModel.Departure);
            UiParts.Assign(drive, "_body", body);
            UiParts.Assign(drive, "_lamp", lamp);
            IntroSceneMenu.AssignAll(drive, "_tires", tires);
            return drive;
        }

        private static void SetPath(CarDrive drive, string field, Vector3[] points)
        {
            var serialized = new SerializedObject(drive);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = points.Length;
            for (int i = 0; i < points.Length; i++) list.GetArrayElementAtIndex(i).vector3Value = points[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static GameObject AddCamera(Transform parent, string name, Vector3 position, float fieldOfView)
        {
            GameObject target = IntroSceneMenu.AddChild(parent, name, position).gameObject;
            target.tag = "MainCamera";
            var camera = target.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = IntroSceneMenu.NightColor;
            camera.fieldOfView = fieldOfView;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 200f;
            target.AddComponent<AudioListener>();
            target.AddComponent<SoundLimiter>();
            return target;
        }

        private static PlayerInputReader AddPlayer(Transform root, out Transform eyes)
        {
            GameObject player = IntroSceneMenu.AddChild(root, "Daniel", new Vector3(0.5f, 0.15f, 17f)).gameObject;
            player.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var input = player.AddComponent<PlayerInputReader>();
            UiParts.Assign(input, "_controls", AssetDatabase.LoadMainAssetAtPath(ControlsPath));
            // 歩きと一緒に、当たり判定も付く
            player.AddComponent<PlayerMovement>();
            eyes = AddCamera(player.transform, "Eyes", new Vector3(0f, 1.6f, 0f), 60f).transform;
            UiParts.Assign(player.AddComponent<PlayerLook>(), "_camera", eyes);

            var steps = new SerializedObject(player.AddComponent<PlayerFootsteps>());
            steps.FindProperty("_isOnSnow").boolValue = true;
            steps.ApplyModifiedPropertiesWithoutUndo();
            player.SetActive(false);
            return input;
        }

        private static FrontDoor AddDoor(Transform root, PlayerInputReader player, Transform eyes)
        {
            GameObject target = IntroSceneMenu.AddChild(root, "FrontDoor", new Vector3(0f, 2.4f, 3.05f)).gameObject;
            target.AddComponent<BoxCollider>().size = new Vector3(2.7f, 3f, 0.3f);
            var door = target.AddComponent<FrontDoor>();
            UiParts.Assign(door, "_input", player);
            UiParts.Assign(door, "_eyes", eyes);
            return door;
        }

        // 手の動きと火の明かりは、館の中と同じ物を使う
        private static void AddLighter(PlayerInputReader player, Transform eyes, FrontDoor door)
        {
            var lighter = IntroSceneMenu.AddChild(eyes, "Lighter", new Vector3(0.1f, -0.2f, 0.1f)).gameObject.AddComponent<Lighter>();
            lighter.gameObject.AddComponent<FlickeringLight>();
            var hand = IntroSceneMenu.AddChild(eyes, "Hand", Vector3.zero).gameObject.AddComponent<HeldItem>();
            UiParts.Assign(hand, "_lighter", lighter);

            var holder = player.gameObject.AddComponent<HandLighter>();
            UiParts.Assign(holder, "_input", player);
            UiParts.Assign(holder, "_lighter", lighter);
            UiParts.Assign(holder, "_hand", hand);
            UiParts.Assign(holder, "_item", AssetDatabase.LoadAssetAtPath<ItemData>(LighterPath));
            UiParts.Assign(holder, "_door", door);
        }

        // 照準と、走った時のスタミナ。体温は、館に入ってから出す
        private static GameObject AddHud(Transform root, TextTable texts, FrontDoor door, PlayerMovement movement)
        {
            GameObject hud = UiParts.CreateCanvas("HUD");
            hud.transform.SetParent(root, false);
            // 暗転の黒い板より後ろに出す
            hud.GetComponent<Canvas>().sortingOrder = -1;
            var presenter = hud.AddComponent<FrontDoorPresenter>();
            UiParts.Assign(presenter, "_view", HudMenu.BuildCrosshair(hud));
            UiParts.Assign(presenter, "_texts", texts);
            UiParts.Assign(presenter, "_door", door);
            StatusMenu.BuildStamina(hud, movement, capture: null);
            hud.SetActive(false);
            return hud;
        }
    }
}
