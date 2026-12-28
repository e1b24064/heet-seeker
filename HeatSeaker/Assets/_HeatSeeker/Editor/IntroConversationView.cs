using HeatSeeker.Core;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>会話の文字を作る。古いビデオのように、右へ青くにじませる。</summary>
    internal static class IntroConversationView
    {
        private const string FontPath = "Assets/_HeatSeeker/Art/Fonts/PressStart2P-Regular.ttf";
        // この書体は8ドット四方なので、8の倍数だと形が崩れない
        private const int Size = 32;
        private static readonly Color Paper = new Color(0.96f, 0.95f, 0.9f);

        public static ConversationView Build(Transform canvas, TextTable texts)
        {
            Font font = LoadFont();
            RectTransform root = UiParts.CreateFull(canvas, "Lines");
            Text speaker = AddText(root, "Speaker", font, Size, new Vector2(0f, -215f), new Vector2(1000f, 50f));
            Text body = AddText(root, "Body", font, Size, new Vector2(0f, -385f), new Vector2(1420f, 230f));
            body.alignment = TextAnchor.UpperCenter;
            body.lineSpacing = 1.65f;
            Text marker = AddText(root, "Marker", font, 24, new Vector2(0f, -512f), new Vector2(60f, 30f));
            marker.text = "v";

            var view = root.gameObject.AddComponent<ConversationView>();
            UiParts.Assign(view, "_speaker", speaker);
            UiParts.Assign(view, "_body", body);
            UiParts.Assign(view, "_marker", marker);
            AddSkip(root, view, texts, font);
            return view;
        }

        private static void AddSkip(RectTransform root, ConversationView view, TextTable texts, Font font)
        {
            RectTransform skip = UiParts.CreateRect(root, "Skip", new Vector2(-40f, -36f), new Vector2(300f, 34f));
            skip.anchorMin = skip.anchorMax = skip.pivot = Vector2.one;
            Text label = UiParts.AddText(skip, texts, TextKeys.SkipHint, 16, new Vector2(0f, 5f), Paper);
            label.font = font;
            label.rectTransform.sizeDelta = new Vector2(300f, 24f);
            label.alignment = TextAnchor.MiddleRight;

            RectTransform gauge = UiParts.CreateRect(skip, "Gauge", new Vector2(150f, -14f), new Vector2(272f, 4f));
            gauge.pivot = new Vector2(1f, 0.5f);
            var line = gauge.gameObject.AddComponent<Image>();
            line.color = Paper;
            line.raycastTarget = false;
            UiParts.Assign(view, "_skip", skip.gameObject.AddComponent<CanvasGroup>());
            UiParts.Assign(view, "_skipGauge", gauge);
        }

        private static Text AddText(Transform parent, string name, Font font, int fontSize, Vector2 position, Vector2 size)
        {
            Text text = UiParts.AddPlainText(parent, name, fontSize, position, size, Paper);
            text.font = font;
            text.supportRichText = true;
            // 遠い影ほど薄くして、にじんで見せる
            AddGhost(text, 5f, 0.85f);
            AddGhost(text, 11f, 0.4f);
            return text;
        }

        private static void AddGhost(Text text, float distance, float alpha)
        {
            var ghost = text.gameObject.AddComponent<Shadow>();
            ghost.effectColor = new Color(0.05f, 0.04f, 0.5f, alpha);
            ghost.effectDistance = new Vector2(distance, 0f);
        }

        private static Font LoadFont()
        {
            var importer = (TrueTypeFontImporter)AssetImporter.GetAtPath(FontPath);
            // 角をぼかさず、ドットのまま出す
            importer.fontRenderingMode = FontRenderingMode.HintedRaster;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        }
    }
}
