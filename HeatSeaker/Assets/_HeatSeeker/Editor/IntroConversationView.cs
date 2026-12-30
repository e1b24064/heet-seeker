using HeatSeeker.Core;
using HeatSeeker.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>会話の文字を作る。古いビデオのように、右へ青くにじませる。</summary>
    internal static class IntroConversationView
    {
        private const int Size = 32;
        private static readonly Color Paper = new Color(0.96f, 0.95f, 0.9f);

        public static ConversationView Build(Transform canvas, TextTable texts)
        {
            RectTransform root = UiParts.CreateFull(canvas, "Lines");
            Text speaker = AddText(root, "Speaker", Size, new Vector2(0f, -215f), new Vector2(1000f, 50f));
            Text body = AddText(root, "Body", Size, new Vector2(0f, -385f), new Vector2(1420f, 230f));
            body.alignment = TextAnchor.UpperCenter;
            body.lineSpacing = 1.65f;
            Text marker = AddText(root, "Marker", 24, new Vector2(0f, -512f), new Vector2(60f, 30f));
            marker.text = "v";

            var view = root.gameObject.AddComponent<ConversationView>();
            UiParts.Assign(view, "_speaker", speaker);
            UiParts.Assign(view, "_body", body);
            UiParts.Assign(view, "_marker", marker);
            AddPlate(view);
            AddSkip(root, texts, out CanvasGroup skip, out RectTransform gauge);
            UiParts.Assign(view, "_skip", skip);
            UiParts.Assign(view, "_skipGauge", gauge);
            return view;
        }

        /// <summary>文字の後ろに、半透明の黒い板を敷く。もうあれば何もしない。</summary>
        internal static void AddPlate(ConversationView view)
        {
            const string PlateName = "Plate";
            if (view.transform.Find(PlateName) != null) return;

            // 画面の横幅が変わっても、端まで届くようにする
            RectTransform plate = UiParts.CreateRect(view.transform, PlateName, new Vector2(0f, -360f), new Vector2(4000f, 360f));
            plate.SetAsFirstSibling();
            var image = plate.gameObject.AddComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.55f);
            image.raycastTarget = false;
            var group = plate.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            UiParts.Assign(view, "_plate", group);
        }

        /// <summary>右上に、長押しで飛ばせることを知らせる案内を作る。</summary>
        /// <param name="gauge">長押しで伸びる線</param>
        internal static void AddSkip(Transform root, TextTable texts, out CanvasGroup group, out RectTransform gauge)
        {
            RectTransform skip = UiParts.CreateRect(root, "Skip", new Vector2(-40f, -36f), new Vector2(300f, 34f));
            skip.anchorMin = skip.anchorMax = skip.pivot = Vector2.one;
            Text label = UiParts.AddText(skip, texts, TextKeys.SkipHint, 16, new Vector2(0f, 5f), Paper);
            label.rectTransform.sizeDelta = new Vector2(300f, 24f);
            label.alignment = TextAnchor.MiddleRight;

            gauge = UiParts.CreateRect(skip, "Gauge", new Vector2(150f, -14f), new Vector2(272f, 4f));
            gauge.pivot = new Vector2(1f, 0.5f);
            var line = gauge.gameObject.AddComponent<Image>();
            line.color = Paper;
            line.raycastTarget = false;
            group = skip.gameObject.AddComponent<CanvasGroup>();
        }

        private static Text AddText(Transform parent, string name, int fontSize, Vector2 position, Vector2 size)
        {
            Text text = UiParts.AddPlainText(parent, name, fontSize, position, size, Paper);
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
    }
}
