using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.Notes;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// シーンをまたいで残るGameFlowプレハブに、タイトル、ポーズ、設定、メモの画面を付ける。もう一度実行すると作り直す。
    /// </summary>
    public static class PauseMenuBuilder
    {
        private const string FlowPrefab = "Assets/_HeatSeeker/Resources/GameFlow.prefab";
        private const string TitleScene = "Assets/_HeatSeeker/Scenes/Title.unity";
        private const string RootName = "Pause";

        [MenuItem("HeatSeeker/タイトルとポーズの画面を作る")]
        private static void Create()
        {
            TextAsset notes = NoteMenu.LoadTexts();
            if (notes == null) return;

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
            BuildNotes(board, view, texts, NoteBook.Parse(notes.text).Count);
            NoteView noteView = NoteViewBuilder.Build(root, texts);

            var notePresenter = root.gameObject.AddComponent<NotePresenter>();
            UiParts.Assign(notePresenter, "_texts", notes);
            UiParts.Assign(notePresenter, "_view", noteView);
            UiParts.Assign(notePresenter, "_runner", runner);

            var presenter = root.gameObject.AddComponent<PausePresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_runner", runner);
            UiParts.Assign(presenter, "_notes", notePresenter);
            UiParts.Assign(presenter, "_noteView", noteView);

            PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);
            TidyTitleScene();
            Debug.Log("タイトルとポーズの画面を作った。Titleシーンから再生すると確かめられる");
        }

        private static void BuildTitle(Transform board, PauseView view, TextTable texts)
        {
            Transform page = UiParts.CreateFull(board, "Title");
            UiParts.Assign(view, "_titlePage", page.gameObject);
            UiParts.Assign(view, "_start", UiParts.AddButton(page, texts, TextKeys.StartGame, 0f));
            UiParts.Assign(view, "_titleNotes", UiParts.AddButton(page, texts, TextKeys.Notes, -80f));
            UiParts.Assign(view, "_titleSettings", UiParts.AddButton(page, texts, TextKeys.Settings, -160f));
            UiParts.Assign(view, "_quit", UiParts.AddButton(page, texts, TextKeys.QuitGame, -240f));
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
            const float Top = 240f;
            const float Spacing = 66f;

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

        // タイトルのメニューを置けるように、題名を上げて「何かキーを押す」を消す
        private static void TidyTitleScene()
        {
            Scene scene = SceneManager.GetSceneByPath(TitleScene);
            bool wasOpen = scene.isLoaded;
            if (!wasOpen) scene = EditorSceneManager.OpenScene(TitleScene, OpenSceneMode.Additive);

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform hint = root.transform.Find("Hint");
                if (hint == null) continue;
                Object.DestroyImmediate(hint.gameObject);
                ((RectTransform)root.transform.Find("Title")).anchoredPosition = new Vector2(0f, 220f);
            }
            EditorSceneManager.SaveScene(scene);
            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
