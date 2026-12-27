using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>シーンをまたいで残るGameFlowプレハブに、ポーズ画面と設定画面を付ける。もう一度実行すると作り直す。</summary>
    public static class PauseMenuBuilder
    {
        private const string FlowPrefab = "Assets/_HeatSeeker/Resources/GameFlow.prefab";
        private const string RootName = "Pause";

        private static readonly Color Pale = new Color(0.8f, 0.82f, 0.85f);
        private static readonly Color Dim = new Color(0.5f, 0.52f, 0.56f);
        private static readonly Color Blood = new Color(0.75f, 0.08f, 0.06f);

        [MenuItem("HeatSeeker/ポーズ画面を付ける")]
        private static void Create()
        {
            TextTable texts = HudMenu.LoadOrCreateTexts();
            GameObject flow = PrefabUtility.LoadPrefabContents(FlowPrefab);
            var runner = flow.GetComponent<GameFlowRunner>();

            Transform old = flow.transform.Find(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            // ボタンを押せるようにする
            if (flow.GetComponent<GraphicRaycaster>() == null) flow.AddComponent<GraphicRaycaster>();

            // 親は、閉じている間もEscを待つ。隠すのは中の板だけ
            RectTransform root = CreateRect(flow.transform, RootName, Vector2.zero, Vector2.zero);
            Stretch(root);
            RectTransform board = CreateRect(root, "Board", Vector2.zero, Vector2.zero);
            Stretch(board);
            board.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);

            root.gameObject.AddComponent<EventSystem>();
            var view = root.gameObject.AddComponent<PauseView>();
            Assign(view, "_root", board.gameObject);
            BuildMain(board, view, texts);
            BuildSettings(board, view, texts);
            BuildConfirm(board, view, texts);

            var presenter = root.gameObject.AddComponent<PausePresenter>();
            Assign(presenter, "_view", view);
            Assign(presenter, "_runner", runner);

            PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);
            Debug.Log("ポーズ画面を付けた。遊んでいる時にEscで開く");
        }

        private static void BuildMain(Transform board, PauseView view, TextTable texts)
        {
            Transform page = CreatePage(board, "Main");
            AddText(page, "Heading", texts, TextKeys.PauseTitle, 64, new Vector2(0f, 220f), Pale);
            Assign(view, "_mainPage", page.gameObject);
            Assign(view, "_continue", AddButton(page, texts, TextKeys.Continue, 60f));
            Assign(view, "_settings", AddButton(page, texts, TextKeys.Settings, -30f));
            Assign(view, "_title", AddButton(page, texts, TextKeys.ReturnToTitle, -120f));
        }

        private static void BuildSettings(Transform board, PauseView view, TextTable texts)
        {
            Transform page = CreatePage(board, "Settings");
            AddText(page, "Heading", texts, TextKeys.Settings, 64, new Vector2(0f, 220f), Pale);
            Assign(view, "_settingsPage", page.gameObject);
            Assign(view, "_volume", AddSlider(page, texts, TextKeys.Volume, 80f));
            Assign(view, "_sensitivity", AddSlider(page, texts, TextKeys.Sensitivity, 0f));
            Assign(view, "_brightness", AddSlider(page, texts, TextKeys.Brightness, -80f));
            Assign(view, "_back", AddButton(page, texts, TextKeys.Back, -200f));
        }

        private static void BuildConfirm(Transform board, PauseView view, TextTable texts)
        {
            Transform page = CreatePage(board, "Confirm");
            AddText(page, "Heading", texts, TextKeys.LoseProgress, 44, new Vector2(0f, 150f), Pale);
            Assign(view, "_confirmPage", page.gameObject);
            Assign(view, "_cancel", AddButton(page, texts, TextKeys.Cancel, 20f));
            Assign(view, "_confirm", AddButton(page, texts, TextKeys.ReturnToTitle, -70f));
        }

        private static Transform CreatePage(Transform board, string name)
        {
            RectTransform page = CreateRect(board, name, Vector2.zero, Vector2.zero);
            Stretch(page);
            return page;
        }

        // 文字だけのボタン。選んでいる間は血の色になる
        private static Button AddButton(Transform page, TextTable texts, string key, float y)
        {
            Text label = AddText(page, key, texts, key, 38, new Vector2(0f, y), Color.white);
            label.rectTransform.sizeDelta = new Vector2(560f, 70f);
            label.raycastTarget = true;

            var button = label.gameObject.AddComponent<Button>();
            button.targetGraphic = label;
            button.colors = CreateColors();
            return button;
        }

        private static Slider AddSlider(Transform page, TextTable texts, string key, float y)
        {
            Text label = AddText(page, key, texts, key, 32, new Vector2(-260f, y), Pale);
            label.rectTransform.sizeDelta = new Vector2(440f, 60f);
            label.alignment = TextAnchor.MiddleRight;

            RectTransform root = CreateRect(page, key + "Slider", new Vector2(220f, y), new Vector2(400f, 40f));
            // 線は細いので、周りを押しても動かせるように見えない板を敷く
            root.gameObject.AddComponent<Image>().color = Color.clear;
            RectTransform line = CreateRect(root, "Line", Vector2.zero, new Vector2(400f, 4f));
            line.gameObject.AddComponent<Image>().color = Dim;

            // つまみが端で飛び出さないよう、動く範囲を少し内側にする
            RectTransform area = CreateRect(root, "HandleArea", Vector2.zero, Vector2.zero);
            Stretch(area);
            area.sizeDelta = new Vector2(-16f, 0f);
            RectTransform handle = CreateRect(area, "Handle", Vector2.zero, new Vector2(16f, 0f));
            var image = handle.gameObject.AddComponent<Image>();

            var slider = root.gameObject.AddComponent<Slider>();
            slider.handleRect = handle;
            slider.targetGraphic = image;
            slider.colors = CreateColors();
            return slider;
        }

        private static ColorBlock CreateColors()
        {
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = Dim;
            colors.highlightedColor = Pale;
            colors.selectedColor = Blood;
            colors.pressedColor = Color.white;
            colors.fadeDuration = 0.08f;
            return colors;
        }

        private static Text AddText(Transform parent, string name, TextTable texts, string key, int size, Vector2 position, Color color)
        {
            RectTransform rect = CreateRect(parent, name, position, new Vector2(1400f, 120f));
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.raycastTarget = false;

            var localized = rect.gameObject.AddComponent<LocalizedText>();
            var serialized = new SerializedObject(localized);
            serialized.FindProperty("_texts").objectReferenceValue = texts;
            serialized.FindProperty("_key").stringValue = key;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return text;
        }

        // 位置は、親の真ん中から測る
        private static RectTransform CreateRect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
