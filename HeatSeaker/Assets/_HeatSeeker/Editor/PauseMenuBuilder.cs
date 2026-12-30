using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.Notes;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// シーンをまたいで残るGameFlowプレハブに、タイトル、ポーズ、設定、メモの画面を付ける。もう一度実行すると作り直す。
    /// </summary>
    public static class PauseMenuBuilder
    {
        private const string FlowPrefab = "Assets/_HeatSeeker/Resources/GameFlow.prefab";
        private const string RootName = "Pause";
        private const float TitleLeft = 120f;
        // 氷の線の幅（ドット）と、1ドットの画面での大きさ
        private const float IcicleWidth = 160f;
        private const float Dot = 3f;

        [MenuItem("HeatSeeker/タイトルとポーズの画面を作る")]
        private static void Create()
        {
            if (Build()) Debug.Log("タイトルとポーズの画面を作った。Titleシーンから再生すると確かめられる");
        }

        [MenuItem("HeatSeeker/メモの画面を作り直す")]
        private static void RebuildNotes()
        {
            TextAsset japanese = NoteMenu.LoadJapanese(), english = NoteMenu.LoadEnglish();
            if (japanese == null || english == null) return;

            int count = NoteBook.Parse(japanese.text).Count;
            if (NoteBook.Parse(english.text).Count != count)
            {
                Debug.LogError("日本語と英語で、メモの枚数が違う");
                return;
            }

            GameObject flow = PrefabUtility.LoadPrefabContents(FlowPrefab);
            var view = flow.GetComponentInChildren<PauseView>(true);
            var old = (GameObject)new SerializedObject(view).FindProperty("_notesPage").objectReferenceValue;
            Transform board = old.transform.parent;
            Object.DestroyImmediate(old);
            TextTable texts = HudMenu.LoadOrCreateTexts();
            BuildNotes(board, view, texts, count);

            Object.DestroyImmediate(flow.GetComponentInChildren<NoteView>(true).gameObject);
            NoteView noteView = NoteViewBuilder.Build(view.transform, texts);
            var presenter = flow.GetComponentInChildren<NotePresenter>(true);
            AssignTexts(presenter, japanese, english);
            UiParts.Assign(presenter, "_view", noteView);
            UiParts.Assign(flow.GetComponentInChildren<PausePresenter>(true), "_noteView", noteView);

            PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);
            Debug.Log($"メモの画面を、{count}枚分に作り直した");
        }

        private static void AssignTexts(NotePresenter presenter, TextAsset japanese, TextAsset english)
        {
            UiParts.Assign(presenter, "_japanese", japanese);
            UiParts.Assign(presenter, "_english", english);
        }

        /// <returns>作れたか。メモの文章がなければfalse</returns>
        internal static bool Build()
        {
            TextAsset japanese = NoteMenu.LoadJapanese(), english = NoteMenu.LoadEnglish();
            if (japanese == null || english == null) return false;

            TextTable texts = HudMenu.LoadOrCreateTexts();
            GameObject flow = PrefabUtility.LoadPrefabContents(FlowPrefab);
            var runner = flow.GetComponent<GameFlowRunner>();

            Transform old = flow.transform.Find(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            // ボタンを押せるようにする
            if (flow.GetComponent<GraphicRaycaster>() == null) flow.AddComponent<GraphicRaycaster>();

            // 親は、閉じている間もEscを待つ。隠すのは中の板だけ
            RectTransform root = UiParts.CreateFull(flow.transform, RootName);
            RectTransform board = UiParts.CreateFull(root, "Board");
            var backdrop = board.gameObject.AddComponent<Image>();

            root.gameObject.AddComponent<EventSystem>();
            var view = root.gameObject.AddComponent<PauseView>();
            UiParts.Assign(view, "_root", board.gameObject);
            UiParts.Assign(view, "_backdrop", backdrop);
            BuildTitle(board, view, texts);
            BuildMain(board, view, texts);
            BuildSettings(board, view, texts);
            BuildConfirm(board, view, texts);
            BuildNotes(board, view, texts, NoteBook.Parse(japanese.text).Count);
            NoteView noteView = NoteViewBuilder.Build(root, texts);

            var notePresenter = root.gameObject.AddComponent<NotePresenter>();
            AssignTexts(notePresenter, japanese, english);
            UiParts.Assign(notePresenter, "_view", noteView);
            UiParts.Assign(notePresenter, "_runner", runner);

            var presenter = root.gameObject.AddComponent<PausePresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_runner", runner);
            UiParts.Assign(presenter, "_notes", notePresenter);
            UiParts.Assign(presenter, "_noteView", noteView);

            PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);
            return true;
        }

        // 雪景色の左に、上から並べる。選んでいる項目は血の色になり、下に氷の線が引かれる
        private static void BuildTitle(Transform board, PauseView view, TextTable texts)
        {
            Transform page = UiParts.CreateFull(board, "Title");
            // 氷柱が文字に重ならないように、文字より後ろへ置く
            AddIcicle(page);
            UiParts.Assign(view, "_titlePage", page.gameObject);
            UiParts.Assign(view, "_start", AddTitleButton(page, texts, TextKeys.StartGame, 0));
            UiParts.Assign(view, "_titleNotes", AddTitleButton(page, texts, TextKeys.Notes, 1));
            UiParts.Assign(view, "_titleSettings", AddTitleButton(page, texts, TextKeys.Settings, 2));
            UiParts.Assign(view, "_quit", AddTitleButton(page, texts, TextKeys.QuitGame, 3));
        }

        private static Button AddTitleButton(Transform page, TextTable texts, string key, int row)
        {
            Text label = UiParts.AddText(page, texts, key, 48, Vector2.zero, Color.white);
            label.alignment = TextAnchor.MiddleLeft;
            PlaceFromLeft(label.rectTransform, new Vector2(TitleLeft, 116f - 128f * row), new Vector2(IcicleWidth * Dot, 100f), 0.5f);
            var localized = new SerializedObject(label.GetComponent<LocalizedText>());
            localized.FindProperty("_isUpperCase").boolValue = true;
            localized.ApplyModifiedPropertiesWithoutUndo();

            Button button = UiParts.MakeButton(label);
            ColorBlock colors = button.colors;
            // 白い景色の前なので、選んでいない項目は暗い色にする
            colors.normalColor = colors.highlightedColor = new Color(0.15f, 0.17f, 0.22f);
            colors.selectedColor = new Color(0.55f, 0.02f, 0.04f);
            colors.pressedColor = new Color(0.8f, 0.08f, 0.08f);
            button.colors = colors;
            button.gameObject.AddComponent<SelectOnHover>();
            return button;
        }

        private static void AddIcicle(Transform page)
        {
            // 絵の上の5ドットが線、その下が氷柱
            const float LineHeight = 5f;
            Texture2D picture = TitleSceneMenu.LoadPicture("Icicle");
            RectTransform root = UiParts.CreateRect(page, "Icicle", Vector2.zero, Vector2.zero);
            PlaceFromLeft(root, new Vector2(TitleLeft - 12f, 0f), new Vector2(IcicleWidth, picture.height) * Dot, 1f);

            float split = 1f - LineHeight / picture.height;
            RawImage line = AddPicture(root, "Line", picture, new Rect(0f, split, 1f, 1f - split));
            PlaceFromLeft(line.rectTransform, Vector2.zero, new Vector2(IcicleWidth, LineHeight) * Dot, 1f);
            line.rectTransform.anchorMin = line.rectTransform.anchorMax = new Vector2(0f, 1f);
            RawImage icicles = AddPicture(root, "Icicles", picture, new Rect(0f, 0f, 1f, split));
            PlaceFromLeft(icicles.rectTransform, new Vector2(0f, -LineHeight * Dot), new Vector2(IcicleWidth, picture.height - LineHeight) * Dot, 1f);
            icicles.rectTransform.anchorMin = icicles.rectTransform.anchorMax = new Vector2(0f, 1f);

            var cursor = root.gameObject.AddComponent<IcicleCursor>();
            UiParts.Assign(cursor, "_line", line);
            UiParts.Assign(cursor, "_icicles", icicles);
        }

        internal static RawImage AddPicture(Transform parent, string name, Texture2D picture, Rect area)
        {
            var image = UiParts.CreateRect(parent, name, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
            image.texture = picture;
            image.uvRect = area;
            image.raycastTarget = false;
            return image;
        }

        // 画面の横幅が変わっても、左の端からの距離を保つ
        private static void PlaceFromLeft(RectTransform rect, Vector2 position, Vector2 size, float pivotHeight)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, pivotHeight);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void BuildMain(Transform board, PauseView view, TextTable texts)
        {
            Transform page = UiParts.CreateFull(board, "Main");
            UiParts.AddText(page, texts, TextKeys.PauseTitle, 48, new Vector2(0f, 220f), UiParts.Pale);
            UiParts.Assign(view, "_mainPage", page.gameObject);
            UiParts.Assign(view, "_continue", UiParts.AddButton(page, texts, TextKeys.Continue, 60f));
            UiParts.Assign(view, "_notes", UiParts.AddButton(page, texts, TextKeys.Notes, -20f));
            UiParts.Assign(view, "_settings", UiParts.AddButton(page, texts, TextKeys.Settings, -100f));
            UiParts.Assign(view, "_title", UiParts.AddButton(page, texts, TextKeys.ReturnToTitle, -180f));
        }

        private static void BuildSettings(Transform board, PauseView view, TextTable texts)
        {
            Transform page = UiParts.CreateFull(board, "Settings");
            UiParts.AddText(page, texts, TextKeys.Settings, 48, new Vector2(0f, 220f), UiParts.Pale);
            UiParts.Assign(view, "_settingsPage", page.gameObject);
            UiParts.Assign(view, "_volume", UiParts.AddSlider(page, texts, TextKeys.Volume, 80f));
            UiParts.Assign(view, "_sensitivity", UiParts.AddSlider(page, texts, TextKeys.Sensitivity, 0f));
            UiParts.Assign(view, "_brightness", UiParts.AddSlider(page, texts, TextKeys.Brightness, -80f));
            UiParts.Assign(view, "_back", UiParts.AddButton(page, texts, TextKeys.Back, -200f));
            AddLanguage(view, texts);
        }

        /// <summary>設定の画面に、言語の項目を足す。「戻る」は、その分だけ下げる。</summary>
        /// <returns>足したか。もうあればfalse</returns>
        internal static bool AddLanguage(PauseView view, TextTable texts)
        {
            var serialized = new SerializedObject(view);
            if (serialized.FindProperty("_language").objectReferenceValue != null) return false;

            Transform page = ((GameObject)serialized.FindProperty("_settingsPage").objectReferenceValue).transform;
            UiParts.Assign(view, "_language", UiParts.AddChoice(page, texts, TextKeys.Language, TextKeys.LanguageName, -160f));
            var back = (RectTransform)((Button)serialized.FindProperty("_back").objectReferenceValue).transform;
            back.anchoredPosition = new Vector2(back.anchoredPosition.x, -280f);
            return true;
        }

        private static void BuildConfirm(Transform board, PauseView view, TextTable texts)
        {
            Transform page = UiParts.CreateFull(board, "Confirm");
            UiParts.AddText(page, texts, TextKeys.LoseProgress, 32, new Vector2(0f, 150f), UiParts.Pale);
            UiParts.Assign(view, "_confirmPage", page.gameObject);
            UiParts.Assign(view, "_cancel", UiParts.AddButton(page, texts, TextKeys.Cancel, 20f));
            UiParts.Assign(view, "_confirm", UiParts.AddButton(page, texts, TextKeys.ReturnToTitle, -70f));
        }

        private static void BuildNotes(Transform board, PauseView view, TextTable texts, int count)
        {
            const float Top = 275f;
            const float Spacing = 64f;

            Transform page = UiParts.CreateFull(board, "Notes");
            UiParts.AddText(page, texts, TextKeys.Notes, 48, new Vector2(0f, 370f), UiParts.Pale);
            UiParts.Assign(view, "_notesPage", page.gameObject);

            var serialized = new SerializedObject(view);
            SerializedProperty buttons = serialized.FindProperty("_noteButtons");
            buttons.arraySize = count;
            for (int i = 0; i < count; i++)
            {
                Text label = UiParts.AddPlainText(page, $"Note{i + 1}", 32, new Vector2(0f, Top - Spacing * i), new Vector2(900f, 60f), Color.white);
                label.font = UiParts.LoadReadingFont();
                // 題名の長さが違っても、番号の位置をそろえる
                label.alignment = TextAnchor.MiddleLeft;
                buttons.GetArrayElementAtIndex(i).objectReferenceValue = UiParts.MakeButton(label);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            UiParts.Assign(view, "_notesBack", UiParts.AddButton(page, texts, TextKeys.Back, -400f));
        }
    }
}
