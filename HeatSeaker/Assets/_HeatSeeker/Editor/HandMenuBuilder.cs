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

        private static readonly Color Faint = new Color(0.55f, 0.57f, 0.6f);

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
            InventoryPresenter presenter = BuildCanvas(HudMenu.LoadOrCreateTexts());
            UiParts.Assign(presenter, "_hand", hand);
            UiParts.Assign(presenter, "_browsing", browsing);
            UiParts.Assign(presenter, "_items", items);
            UiParts.Assign(presenter, "_temperature", player.GetComponent<PlayerTemperature>());

            EditorSceneManager.MarkSceneDirty(player.scene);
            EditorSceneManager.SaveScene(player.scene);
            Selection.activeGameObject = hand.gameObject;
            Debug.Log("手のメニューを付けた。再生して、Tabで開く");
        }

        private static MenuHand PlaceHand(Transform eyes, Lighter lighter, PlayerChill chill)
        {
            Transform old = eyes.Find(HandName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var placed = (GameObject)PrefabUtility.InstantiatePrefab(LoadOrCreateHand(), eyes);
            placed.name = HandName;
            // 画面の下の真ん中。手のひらが見えるように、指先を上げる
            placed.transform.localPosition = new Vector3(0.01f, -0.085f, 0.27f);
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

            // 肌の色はMenuHandが塗るので、材質は白にしておく
            GameObject root = HandModel.Build(
                DoorMenu.LoadOrCreate("M_TempSkin", Color.white),
                DoorMenu.LoadOrCreate("M_TempSleeve", new Color(0.16f, 0.14f, 0.17f)));
            AddLight(root.transform.Find("Mover"));
            prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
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

        private static InventoryPresenter BuildCanvas(TextTable texts)
        {
            GameObject old = GameObject.Find(CanvasName);
            if (old != null) Object.DestroyImmediate(old);

            GameObject canvas = UiParts.CreateCanvas(CanvasName);
            RectTransform root = UiParts.CreateFull(canvas.transform, "Texts");
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            var view = canvas.AddComponent<InventoryView>();
            UiParts.Assign(view, "_group", group);
            // 左に体、右に持ち物。真ん中は手のために空けておく
            UiParts.Assign(view, "_temperature", AddLabel(root, "Temperature", 64, new Vector2(-560f, -170f), UiParts.Pale));
            UiParts.Assign(view, "_feeling", AddLabel(root, "Feeling", 24, new Vector2(-560f, -260f), UiParts.Pale));
            UiParts.Assign(view, "_itemName", AddLabel(root, "ItemName", 32, new Vector2(560f, -170f), UiParts.Pale));
            AddSlots(root, view);

            Text hint = UiParts.AddText(root, texts, TextKeys.InventoryHint, 16, new Vector2(560f, -330f), Faint);
            hint.rectTransform.sizeDelta = new Vector2(600f, 60f);
            AddShadow(hint);

            var presenter = canvas.AddComponent<InventoryPresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_texts", texts);
            return presenter;
        }

        private static void AddSlots(Transform root, InventoryView view)
        {
            const float Spacing = 70f;

            var serialized = new SerializedObject(view);
            SerializedProperty slots = serialized.FindProperty("_slots");
            slots.arraySize = Inventory.SlotCount;
            for (int i = 0; i < Inventory.SlotCount; i++)
            {
                float x = 560f + (i - (Inventory.SlotCount - 1) / 2f) * Spacing;
                Text number = AddLabel(root, $"Slot{i + 1}", 24, new Vector2(x, -255f), Color.white);
                number.text = $"{i + 1}";
                slots.GetArrayElementAtIndex(i).objectReferenceValue = number;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Text AddLabel(Transform parent, string name, int size, Vector2 position, Color color)
        {
            Text text = UiParts.AddPlainText(parent, name, size, position, new Vector2(620f, 120f), color);
            AddShadow(text);
            return text;
        }

        // 暖炉の前など、明るい所でも読めるようにする
        private static void AddShadow(Text text)
        {
            var shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(2f, -2f);
        }
    }
}
