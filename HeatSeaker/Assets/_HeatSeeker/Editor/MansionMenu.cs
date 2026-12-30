using System.Collections.Generic;
using System.IO;
using System.Linq;
using HeatSeeker.Core;
using HeatSeeker.Escape;
using HeatSeeker.Fire;
using HeatSeeker.Flow;
using HeatSeeker.Guest;
using HeatSeeker.Items;
using HeatSeeker.Mansion;
using HeatSeeker.Player;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// DarkRoomを写して、毎回変わる館のシーンを作る。扉、暖炉、家具、除雪車などのプレハブも、なければ作る。
    /// もう一度実行すると、シーンは残したまま、足りない物だけを足す。
    /// </summary>
    public static class MansionMenu
    {
        private const string SceneFolder = "Assets/_HeatSeeker/Scenes/";
        private const string TestScene = SceneFolder + "DarkRoom.unity";
        private const string MansionScene = SceneFolder + "Mansion.unity";
        private const string PrefabFolder = "Assets/_HeatSeeker/Prefabs/Rooms/";
        private const string FlowPrefab = "Assets/_HeatSeeker/Resources/GameFlow.prefab";
        internal const string ProfilePath = "Assets/_HeatSeeker/Data/DarknessProfile.asset";
        private const string TestRoomName = "DarkRoom";
        private const string RootName = "Mansion";

        [MenuItem("HeatSeeker/館のシーンを作る")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            bool isNew = !File.Exists(MansionScene);
            if (isNew && !AssetDatabase.CopyAsset(TestScene, MansionScene))
            {
                Debug.LogError($"{TestScene}がないので、館のシーンを作れない");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(MansionScene);
            GameObject testRoom = GameObject.Find(TestRoomName);
            if (testRoom != null) Object.DestroyImmediate(testRoom);

            var player = Object.FindObjectOfType<PlayerMovement>();
            var guest = Object.FindObjectOfType<GuestMover>();
            if (player == null || guest == null)
            {
                Debug.LogError("シーンに、PlayerかGuestがない");
                return;
            }

            GameObject root = GameObject.Find(RootName);
            if (root == null) root = CreateRoot();
            SetUp(root.GetComponent<MansionBuilder>(), player.transform, guest.transform);
            HudMenu.LoadOrCreateTexts();
            HudMenu.EnsureRing();
            FontMenu.Restyle(scene);
            HandMenuBuilder.DressHand();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            UseInGame();
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = root;
            Debug.Log("館のシーンができた。再生するたびに間取りが変わる");
        }

        [MenuItem("HeatSeeker/ヴォスの遺体を置く")]
        private static void AddVoss()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.OpenScene(MansionScene);
            var builder = Object.FindObjectOfType<MansionBuilder>();
            if (builder == null)
            {
                Debug.LogError($"{MansionScene}に、館を組み立てる物がない");
                return;
            }

            AssignVoss(builder);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("ヴォスの遺体を用意した。再生するたびに、どこかの部屋に1体倒れている");
        }

        [MenuItem("HeatSeeker/ブランデーを足す")]
        private static void AddBrandy()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.OpenScene(MansionScene);
            var builder = Object.FindObjectOfType<MansionBuilder>();
            if (builder == null)
            {
                Debug.LogError($"{MansionScene}に、館を組み立てる物がない");
                return;
            }

            AssignItems(builder, ItemSetupMenu.EnsureItems().Values);
            SoundMenu.UpdateCatalog();
            var stamina = Object.FindObjectOfType<StaminaView>(true);
            if (stamina != null) StatusMenu.AddBrandy(stamina);
            else Debug.LogError("館のシーンに、スタミナゲージがない");
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("ブランデーを足した。再生するたびに、どこかの部屋に1つ置かれる");
        }

        private static void AssignVoss(MansionBuilder builder)
        {
            Assign(builder, "_parts.Voss", LoadOrCreatePrefab("Voss", VossModel.Build));
            Redress("Voss", VossModel.Dress);
        }

        private static GameObject CreateRoot()
        {
            var root = new GameObject(RootName);
            // 歩ける範囲を作る部品も、一緒に付く
            root.AddComponent<MansionBuilder>();
            Assign(root.AddComponent<Darkness>(), "_profile", AssetDatabase.LoadAssetAtPath<DarknessProfile>(ProfilePath));
            return root;
        }

        private static void SetUp(MansionBuilder builder, Transform player, Transform guest)
        {
            Assign(builder, "_player", player);
            Assign(builder, "_guest", guest);

            Assign(builder, "_parts.Wall", DoorMenu.LoadOrCreate("M_TempWall", new Color(0.35f, 0.33f, 0.30f)));
            Assign(builder, "_parts.Floor", DoorMenu.LoadOrCreate("M_TempFloor", new Color(0.22f, 0.15f, 0.10f)));
            InteriorMenu.AssignMaterials(builder);
            Assign(builder, "_parts.Concrete", DoorMenu.LoadOrCreate("M_TempConcrete", new Color(0.24f, 0.24f, 0.25f)));

            Dictionary<ItemKind, ItemData> items = ItemSetupMenu.EnsureItems();
            ItemData key = items[ItemKind.Key];
            Assign(builder, "_parts.Door", LoadOrCreatePrefab("Door", () => BuildDoor("Door", false, null)));
            Assign(builder, "_parts.FrozenDoor", LoadOrCreatePrefab("FrozenDoor", () => BuildDoor("FrozenDoor", true, null)));
            Assign(builder, "_parts.LockedDoor", LoadOrCreatePrefab("LockedDoor", () => BuildDoor("LockedDoor", false, key)));
            Assign(builder, "_parts.BoardedDoor", LoadOrCreatePrefab("BoardedDoor", BuildBoardedDoor));
            DressDoors();
            Assign(builder, "_parts.Fireplace", LoadOrCreatePrefab("Fireplace", BuildFireplace).GetComponent<Fireplace>());
            Redress("Fireplace", FireplaceModel.Dress);
            Assign(builder, "_parts.Snowcat", LoadOrCreatePrefab("Snowcat", BuildSnowcat).GetComponent<EscapeEnding>());
            Assign(builder, "_parts.Shutter", LoadOrCreatePrefab("BrokenShutter", GarageRoomMenu.BuildShutter));
            Assign(builder, "_parts.GarageWall", GarageRoomMenu.LoadWall());
            Assign(builder, "_parts.FrontDoor", LoadOrCreatePrefab("FrontDoor", EntranceModel.BuildFrontDoor));
            Assign(builder, "_parts.Flashlight", LoadOrCreatePrefab("BrokenFlashlight", EntranceModel.BuildFlashlight));
            Redress("BrokenFlashlight", EntranceModel.DressDebris);
            Assign(builder, "_parts.LightSwitch", LoadOrCreatePrefab("LightSwitch", EntranceModel.BuildSwitch));
            Redress("LightSwitch", EntranceModel.DressSwitch);
            AssignWindow(builder, "Window", isTall: false, isBroken: false);
            AssignWindow(builder, "BrokenWindow", isTall: false, isBroken: true);
            AssignWindow(builder, "TallWindow", isTall: true, isBroken: false);
            AssignWindow(builder, "BrokenTallWindow", isTall: true, isBroken: true);
            AddFlameReflection(player);
            AssignFurniture(builder);
            AssignVoss(builder);
            AssignItems(builder, items.Values);
            Assign(builder, "_parts.Note", NoteMenu.LoadOrCreatePrefab());
            Assign(builder, "_notes", NoteMenu.LoadJapanese());
        }

        private static void AssignWindow(MansionBuilder builder, string name, bool isTall, bool isBroken)
        {
            Assign(builder, "_parts." + name, LoadOrCreatePrefab(name, () => WindowModel.Build(name, isTall, isBroken)).GetComponent<MansionWindow>());
            Redress(name, root => WindowModel.Dress(root, isTall, isBroken));
        }

        // 窓ガラスに、ライターの火を映す
        private static void AddFlameReflection(Transform player)
        {
            var lighter = player.GetComponentInChildren<Lighter>(true);
            if (lighter != null && lighter.GetComponent<FlameReflection>() == null) lighter.gameObject.AddComponent<FlameReflection>();
        }

        private static GameObject BuildSnowcat()
        {
            GameObject root = GarageMenu.BuildSnowcat(null);
            root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            root.AddComponent<EscapeEnding>();
            return root;
        }

        private static void AssignItems(MansionBuilder builder, IEnumerable<ItemData> items)
        {
            var serialized = new SerializedObject(builder);
            SerializedProperty list = serialized.FindProperty("_parts.Items");
            list.arraySize = 0;
            foreach (ItemData item in items)
            {
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = item;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // 初めに作った棚は全体が塞がっていて、置いた物を拾えなかった。同じ場所に作り直す
        private static void RebuildClosedShelf()
        {
            string path = $"{PrefabFolder}Furniture/{FurnitureKind.Shelf}.prefab";
            var shelf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (shelf == null || shelf.GetComponents<BoxCollider>().Length > 1) return;

            GameObject root = FurnitureModels.Build(FurnitureKind.Shelf);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private static void AssignFurniture(MansionBuilder builder)
        {
            if (!AssetDatabase.IsValidFolder(PrefabFolder + "Furniture"))
                AssetDatabase.CreateFolder(PrefabFolder.TrimEnd('/'), "Furniture");

            RebuildClosedShelf();
            var kinds = (FurnitureKind[])System.Enum.GetValues(typeof(FurnitureKind));
            var serialized = new SerializedObject(builder);
            SerializedProperty furniture = serialized.FindProperty("_parts.Furniture");
            furniture.arraySize = kinds.Length;
            foreach (FurnitureKind kind in kinds)
            {
                furniture.GetArrayElementAtIndex((int)kind).objectReferenceValue =
                    LoadOrCreatePrefab($"Furniture/{kind}", () => FurnitureModels.Build(kind));
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            foreach (FurnitureKind kind in kinds) Redress($"Furniture/{kind}", root => FurnitureModels.Dress(root, kind));
        }

        private static GameObject LoadOrCreatePrefab(string name, System.Func<GameObject> build)
        {
            string path = $"{PrefabFolder}{name}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) return prefab;

            GameObject root = build();
            prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject BuildDoor(string name, bool isFrozen, ItemData key) =>
            DoorMenu.Build(null, name, Vector3.zero, 0f, isFrozen, key);

        private static GameObject BuildFireplace()
        {
            var root = new GameObject("Fireplace");
            FireplaceMenu.Build(root);
            return root;
        }

        // 壁の表面は、中心から0.05の所にある
        private static GameObject BuildBoardedDoor()
        {
            var root = new GameObject("BoardedDoor");
            root.AddComponent<BoardedDoor>();
            var hit = root.AddComponent<BoxCollider>();
            hit.center = new Vector3(0f, 1.05f, 0.08f);
            hit.size = new Vector3(1.2f, 2.1f, 0.06f);

            DoorModel.DressBoarded(root);
            return root;
        }

        // 前に作ったプレハブの、動きと数字は残して、見た目だけを新しくする
        private static void DressDoors()
        {
            Redress("Door", root => DoorModel.DressDoor(root, isFrozen: false, isLocked: false));
            Redress("FrozenDoor", root => DoorModel.DressDoor(root, isFrozen: true, isLocked: false));
            Redress("LockedDoor", root => DoorModel.DressDoor(root, isFrozen: false, isLocked: true));
            Redress("BoardedDoor", DoorModel.DressBoarded);
        }

        private static void Redress(string name, System.Action<GameObject> dress)
        {
            string path = $"{PrefabFolder}{name}.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            dress(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // タイトルから始めた時も、この館で遊べるようにする
        private static void UseInGame()
        {
            GameObject flow = PrefabUtility.LoadPrefabContents(FlowPrefab);
            var serialized = new SerializedObject(flow.GetComponent<GameFlowRunner>());
            serialized.FindProperty("_mansionScene").stringValue = RootName;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);

            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes
                .Where(scene => scene.path != TestScene && scene.path != MansionScene).ToList();
            scenes.Add(new EditorBuildSettingsScene(MansionScene, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
