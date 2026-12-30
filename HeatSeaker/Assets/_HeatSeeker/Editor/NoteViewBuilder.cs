using HeatSeeker.Core;
using HeatSeeker.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>メモを読む紙を作る。</summary>
    internal static class NoteViewBuilder
    {
        private const float Width = 860f;
        private const float Height = 960f;
        private const float Margin = 70f;
        // 本文が見える範囲
        private const float WindowY = -25f;
        private const float WindowHeight = 700f;

        // 暗い館の中で急に眩しくならないよう、暗い紙に明るい字で書く
        private static readonly Color Paper = new Color(0.13f, 0.11f, 0.09f, 0.96f);
        private static readonly Color Ink = new Color(0.82f, 0.77f, 0.67f);
        private static readonly Color FaintInk = new Color(0.55f, 0.5f, 0.43f);

        public static NoteView Build(Transform parent, TextTable texts)
        {
            RectTransform root = UiParts.CreateFull(parent, "Note");
            RectTransform paper = UiParts.CreateRect(root, "Paper", Vector2.zero, new Vector2(Width, Height));
            paper.gameObject.AddComponent<Image>().color = Paper;

            const float TextWidth = Width - Margin * 2f;
            Text title = UiParts.AddPlainText(paper, "Title", 38, new Vector2(0f, 405f), new Vector2(TextWidth, 60f), Ink);
            Text date = UiParts.AddPlainText(paper, "Date", 20, new Vector2(0f, 355f), new Vector2(TextWidth, 40f), FaintInk);

            RectTransform window = UiParts.CreateRect(paper, "Window", new Vector2(0f, WindowY), new Vector2(TextWidth, WindowHeight));
            window.gameObject.AddComponent<RectMask2D>();
            Text body = UiParts.AddPlainText(window, "Body", 26, Vector2.zero, Vector2.zero, Ink);
            body.alignment = TextAnchor.UpperLeft;
            body.lineSpacing = 1.25f;
            body.verticalOverflow = VerticalWrapMode.Overflow;
            // 幅は枠に合わせ、上の端を基準に動かす
            body.rectTransform.anchorMin = new Vector2(0f, 1f);
            body.rectTransform.anchorMax = Vector2.one;
            body.rectTransform.pivot = new Vector2(0.5f, 1f);

            Text more = UiParts.AddPlainText(paper, "More", 22, new Vector2(0f, -395f), new Vector2(60f, 30f), FaintInk);
            more.text = "▼";
            Text hint = UiParts.AddText(paper, texts, TextKeys.NoteHint, 22, new Vector2(0f, -435f), Color.white);
            hint.rectTransform.sizeDelta = new Vector2(TextWidth, 44f);

            foreach (Text text in paper.GetComponentsInChildren<Text>()) text.font = UiParts.LoadReadingFont();

            var view = root.gameObject.AddComponent<NoteView>();
            UiParts.Assign(view, "_paper", paper);
            UiParts.Assign(view, "_title", title);
            UiParts.Assign(view, "_date", date);
            UiParts.Assign(view, "_window", window);
            UiParts.Assign(view, "_body", body);
            UiParts.Assign(view, "_more", more.gameObject);
            UiParts.Assign(view, "_scrollbar", UiParts.AddScrollbar(paper, new Vector2((Width - Margin) * 0.5f, WindowY), WindowHeight));
            UiParts.Assign(view, "_close", UiParts.MakeButton(hint));
            return view;
        }
    }
}
