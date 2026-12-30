using HeatSeeker.Core;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>画面の文字、ボタン、つまみを作る。位置は、どれも親の真ん中から測る。</summary>
    internal static class UiParts
    {
        private const string DotFontPath = "Assets/_HeatSeeker/Art/Fonts/HeatSeekerDot-Regular.ttf";

        public static readonly Color Pale = new Color(0.8f, 0.82f, 0.85f);
        private static readonly Color Dim = new Color(0.5f, 0.52f, 0.56f);
        private static readonly Color Faint = new Color(0.25f, 0.26f, 0.28f);
        public static readonly Color Blood = new Color(0.75f, 0.08f, 0.06f);

        /// <summary>画面いっぱいに重ねる、文字を置く土台。</summary>
        public static GameObject CreateCanvas(string name)
        {
            var root = new GameObject(name);
            root.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            return root;
        }

        /// <summary>文章の一覧から取り出した文字を出す。</summary>
        public static Text AddText(Transform parent, TextTable texts, string key, int size, Vector2 position, Color color)
        {
            Text text = AddPlainText(parent, key, size, position, new Vector2(1400f, 120f), color);
            var localized = text.gameObject.AddComponent<LocalizedText>();
            var serialized = new SerializedObject(localized);
            serialized.FindProperty("_texts").objectReferenceValue = texts;
            serialized.FindProperty("_key").stringValue = key;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return text;
        }

        /// <summary>
        /// 画面の文字に使う、ドット文字の書体。英数字と日本語の両方が入っている。8ドット四方なので、大きさは8の倍数にすると形が崩れない。
        /// 1文字の幅は、大きさと同じになる。
        /// </summary>
        public static Font LoadDotFont()
        {
            var importer = (TrueTypeFontImporter)AssetImporter.GetAtPath(DotFontPath);
            // 角をぼかさず、ドットのまま出す
            if (importer.fontRenderingMode != FontRenderingMode.HintedRaster)
            {
                importer.fontRenderingMode = FontRenderingMode.HintedRaster;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Font>(DotFontPath);
        }

        /// <summary>メモのような、長い文章を読むための書体。</summary>
        public static Font LoadReadingFont() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        /// <summary>中身を後から入れる文字。</summary>
        public static Text AddPlainText(Transform parent, string name, int fontSize, Vector2 position, Vector2 size, Color color)
        {
            RectTransform rect = CreateRect(parent, name, position, size);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = LoadDotFont();
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>文字だけのボタン。選んでいる間は血の色になる。</summary>
        public static Button AddButton(Transform parent, TextTable texts, string key, float y)
        {
            Text label = AddText(parent, texts, key, 32, new Vector2(0f, y), Color.white);
            label.rectTransform.sizeDelta = new Vector2(560f, 70f);
            return MakeButton(label);
        }

        public static Button MakeButton(Text label)
        {
            label.raycastTarget = true;
            var button = label.gameObject.AddComponent<Button>();
            button.targetGraphic = label;
            button.colors = CreateColors();
            return button;
        }

        public static Slider AddSlider(Transform parent, TextTable texts, string key, float y)
        {
            AddSettingName(parent, texts, key, y);
            RectTransform root = CreateRect(parent, key + "Slider", new Vector2(220f, y), new Vector2(400f, 40f));
            // 線は細いので、周りを押しても動かせるように見えない板を敷く
            root.gameObject.AddComponent<Image>().color = Color.clear;
            RectTransform line = CreateRect(root, "Line", Vector2.zero, new Vector2(400f, 4f));
            line.gameObject.AddComponent<Image>().color = Dim;

            // つまみが端で飛び出さないよう、動く範囲を少し内側にする
            RectTransform area = CreateFull(root, "HandleArea");
            area.sizeDelta = new Vector2(-16f, 0f);
            RectTransform handle = CreateRect(area, "Handle", Vector2.zero, new Vector2(16f, 0f));
            var image = handle.gameObject.AddComponent<Image>();

            var slider = root.gameObject.AddComponent<Slider>();
            slider.handleRect = handle;
            slider.targetGraphic = image;
            slider.colors = CreateColors();
            return slider;
        }

        /// <summary>長い文章を送る、縦のつまみ。上の端が0、下の端が1。</summary>
        public static Scrollbar AddScrollbar(Transform parent, Vector2 position, float height)
        {
            // 見た目は細くして、周りを押しても動かせるように見えない板を敷く
            RectTransform root = CreateRect(parent, "Scrollbar", position, new Vector2(40f, height));
            root.gameObject.AddComponent<Image>().color = Color.clear;
            RectTransform line = CreateRect(root, "Line", Vector2.zero, new Vector2(4f, height));
            Image lineImage = line.gameObject.AddComponent<Image>();
            lineImage.color = Faint;
            lineImage.raycastTarget = false;

            RectTransform area = CreateFull(root, "HandleArea");
            area.sizeDelta = new Vector2(-26f, 0f);
            RectTransform handle = CreateFull(area, "Handle");
            var image = handle.gameObject.AddComponent<Image>();

            var scrollbar = root.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.TopToBottom;
            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = image;
            scrollbar.colors = CreateColors();
            return scrollbar;
        }

        /// <summary>押すたびに、次の値に替わる項目。</summary>
        /// <param name="valueKey">今の値の文章の名前</param>
        public static Button AddChoice(Transform parent, TextTable texts, string key, string valueKey, float y)
        {
            AddSettingName(parent, texts, key, y);
            Text value = AddText(parent, texts, valueKey, 24, new Vector2(220f, y), Color.white);
            value.rectTransform.sizeDelta = new Vector2(400f, 60f);
            return MakeButton(value);
        }

        private static void AddSettingName(Transform parent, TextTable texts, string key, float y)
        {
            Text label = AddText(parent, texts, key, 24, new Vector2(-260f, y), Pale);
            label.rectTransform.sizeDelta = new Vector2(440f, 60f);
            label.alignment = TextAnchor.MiddleRight;
        }

        public static RectTransform CreateRect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        /// <summary>親と同じ大きさに広げる。</summary>
        public static RectTransform CreateFull(Transform parent, string name)
        {
            RectTransform rect = CreateRect(parent, name, Vector2.zero, Vector2.zero);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            return rect;
        }

        public static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ColorBlock CreateColors()
        {
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = Dim;
            colors.highlightedColor = Pale;
            colors.selectedColor = Blood;
            colors.pressedColor = Color.white;
            colors.disabledColor = Faint;
            colors.fadeDuration = 0.08f;
            return colors;
        }
    }
}
