using HeatSeeker.Core;
using HeatSeeker.Fire;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 館のシーンに、Tabで開く手のメニューを付ける。もう一度実行すると、シーンの方は作り直す。
    /// 手のプレハブは作り直さないので、きれいな手に差し替えた後も残る。
    /// </summary>
    public static class HandMenuBuilder
    {
        private const string MansionScene = "Assets/_HeatSeeker/Scenes/Mansion.unity";
        private const string PrefabPath = "Assets/_HeatSeeker/Prefabs/UI/MenuHand.prefab";
        private const string HandName = "MenuHand";
        private const string CanvasName = "Inventory";

        // 画面の真ん中から測った、線の高さと、左右の端までの長さ
        private const float LineHeight = -230f;
        private const float Side = 740f;
        private const float HeatCenter = 550f;
        private const float HeatWidth = 380f;

        private static readonly Color Faint = new Color(0.46f, 0.48f, 0.51f);
        private static readonly Color LineColor = new Color(0.35f, 0.37f, 0.4f);

        [MenuItem("HeatSeeker/手のメニューを付ける")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EditorSceneManager.OpenScene(MansionScene);
            var items = Object.FindObjectOfType<PlayerItems>();
            var held = Object.FindObjectOfType<HeldItem>();
            var lighter = Object.FindObjectOfType<Lighter>();
            if (items == null || held == null || lighter == null)
            {
                Debug.LogError("館のシーンに、手とライターの付いたPlayerがない");
                return;
            }

            GameObject player = items.gameObject;
            var browsing = player.GetComponent<PlayerBrowsing>();
            if (browsing == null) browsing = player.AddComponent<PlayerBrowsing>();

            MenuHand hand = PlaceHand(held.transform.parent, lighter, player.GetComponent<PlayerChill>());
            InventoryPresenter presenter = BuildCanvas(HudMenu.LoadOrCreateTexts(), player.GetComponent<PlayerTemperature>());
            UiParts.Assign(presenter, "_hand", hand);
            UiParts.Assign(presenter, "_stage", PlaceStage(held.transform.parent.gameObject, presenter.GetComponent<Canvas>()));
            UiParts.Assign(presenter, "_browsing", browsing);
            UiParts.Assign(presenter, "_items", items);
            UiParts.Assign(presenter, "_temperature", player.GetComponent<PlayerTemperature>());

            EditorSceneManager.MarkSceneDirty(player.scene);
            EditorSceneManager.SaveScene(player.scene);
            Selection.activeGameObject = hand.gameObject;
            Debug.Log("手のメニューを付けた。再生して、Tabで開く");
        }

        private static InventoryStage PlaceStage(GameObject camera, Canvas menu)
        {
            var stage = camera.GetComponent<InventoryStage>();
            if (stage == null) stage = camera.AddComponent<InventoryStage>();
            UiParts.Assign(stage, "_menu", menu);
            return stage;
        }

        private static MenuHand PlaceHand(Transform eyes, Lighter lighter, PlayerChill chill)
        {
            Transform old = eyes.Find(HandName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var placed = (GameObject)PrefabUtility.InstantiatePrefab(LoadOrCreateHand(), eyes);
            placed.name = HandName;
            foreach (Transform part in placed.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = InventoryStage.HandLayer;
            // 画面の真ん中。手首は下の線に隠れて、線の向こうから出てくるように見える。手のひらが見えるように、指先を上げる
            placed.transform.localPosition = new Vector3(0f, -0.024f, 0.27f);
            placed.transform.localRotation = Quaternion.Euler(-42f, -10f, 4f);

            // 冷えた時の震え方は、普段の手とそろえる
            UiParts.Assign(placed.AddComponent<HandTremble>(), "_chill", chill);
            var hand = placed.GetComponent<MenuHand>();
            UiParts.Assign(hand, "_lighter", lighter);
            return hand;
        }

        private static GameObject LoadOrCreateHand()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab != null) return prefab;

            GameObject root = HandModel.Build();
            AddLight(root.transform.Find("Mover"));
            prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>前に作った手の、見た目だけを新しくする。シーンに置いた手にも、そのまま反映される。</summary>
        internal static void DressHand()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null) return;

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            HandModel.Dress(root);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // 真っ暗な所でも手が見えるように、手だけに届く小さな光を当てる
        private static void AddLight(Transform parent)
        {
            var lamp = new GameObject("Light").AddComponent<Light>();
            lamp.transform.SetParent(parent, false);
            lamp.transform.localPosition = new Vector3(-0.12f, 0.24f, -0.06f);
            lamp.type = LightType.Point;
            lamp.range = 0.6f;
            lamp.intensity = 1.8f;
            lamp.color = new Color(0.95f, 0.97f, 1f);
            lamp.renderMode = LightRenderMode.ForcePixel;
        }

        private static InventoryPresenter BuildCanvas(TextTable texts, PlayerTemperature temperature)
        {
            GameObject old = GameObject.Find(CanvasName);
            if (old != null) Object.DestroyImmediate(old);

            GameObject canvas = UiParts.CreateCanvas(CanvasName);
            RectTransform root = UiParts.CreateFull(canvas.transform, "Texts");
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            var view = canvas.AddComponent<InventoryView>();
            UiParts.Assign(view, "_group", group);
            // 手首を隠す黒い板。物の説明は、この上に書く
            AddPlate(root, "Floor", new Vector2(0f, LineHeight - 400f), new Vector2(4000f, 800f), Color.black);
            AddPlate(root, "Line", new Vector2(0f, LineHeight), new Vector2(Side * 2f, 4f), LineColor);

            AddControl(root, texts, "[A] [D]", TextKeys.SwitchItem, 80f);
            AddControl(root, texts, "[Tab]", TextKeys.CloseInventory, 10f);

            StatusMenu.BuildMenuThermometer(root, new Vector2(HeatCenter, 80f), HeatWidth, temperature);
            UiParts.Assign(view, "_feeling", UiParts.AddPlainText(root, "Feeling", 16, new Vector2(HeatCenter, 10f), new Vector2(500f, 60f), UiParts.Pale));

            UiParts.Assign(view, "_itemName", AddLeft(root, "ItemName", 32, new Vector2(-Side, LineHeight - 55f), UiParts.Pale));
            UiParts.Assign(view, "_itemAbout", AddLeft(root, "ItemAbout", 24, new Vector2(-Side, LineHeight - 115f), Faint));
            AddSlots(root, view);

            var presenter = canvas.AddComponent<InventoryPresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_texts", texts);
            return presenter;
        }

        private static void AddPlate(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            var plate = UiParts.CreateRect(parent, name, position, size).gameObject.AddComponent<Image>();
            plate.color = color;
            plate.raycastTarget = false;
        }

        private static void AddControl(Transform parent, TextTable texts, string keys, string action, float y)
        {
            const float ActionLeft = 220f;
            AddLeft(parent, keys, 24, new Vector2(-Side, y), UiParts.Pale).text = keys;
            Text label = UiParts.AddText(parent, texts, action, 24, Vector2.zero, Faint);
            AlignLeft(label, new Vector2(-Side + ActionLeft, y));
        }

        /// <param name="position">左の端の場所</param>
        private static Text AddLeft(Transform parent, string name, int size, Vector2 position, Color color)
        {
            Text text = UiParts.AddPlainText(parent, name, size, position, new Vector2(1300f, 60f), color);
            AlignLeft(text, position);
            return text;
        }

        private static void AlignLeft(Text text, Vector2 position)
        {
            text.alignment = TextAnchor.MiddleLeft;
            text.rectTransform.pivot = new Vector2(0f, 0.5f);
            text.rectTransform.anchoredPosition = position;
        }

        // 線の下の、右の端に並べる
        private static void AddSlots(Transform root, InventoryView view)
        {
            const float Spacing = 50f;

            var serialized = new SerializedObject(view);
            SerializedProperty slots = serialized.FindProperty("_slots");
            slots.arraySize = Inventory.SlotCount;
            for (int i = 0; i < Inventory.SlotCount; i++)
            {
                float x = Side - 12f - (Inventory.SlotCount - 1 - i) * Spacing;
                Text number = UiParts.AddPlainText(root, $"Slot{i + 1}", 24, new Vector2(x, LineHeight - 55f), new Vector2(Spacing, 50f), Color.white);
                number.text = $"{i + 1}";
                slots.GetArrayElementAtIndex(i).objectReferenceValue = number;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
