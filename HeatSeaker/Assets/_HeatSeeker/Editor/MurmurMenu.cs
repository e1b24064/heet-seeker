using HeatSeeker.Player;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>館のシーンに、主人公の独り言の表示を付ける。もう一度実行すると、作り直す。</summary>
    public static class MurmurMenu
    {
        private const string MansionScene = "Assets/_HeatSeeker/Scenes/Mansion.unity";
        private const string RootName = "Murmur";

        [MenuItem("HeatSeeker/独り言の表示を付ける")]
        private static void Create()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("再生を止めてから、もう一度押す");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EditorSceneManager.OpenScene(MansionScene);
            var capture = Object.FindObjectOfType<PlayerCapture>();
            if (capture == null)
            {
                Debug.LogError("館のシーンに、Playerがない");
                return;
            }

            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);

            GameObject canvas = UiParts.CreateCanvas(RootName);
            // ポーズや手のメニューより後ろに出す
            canvas.GetComponent<Canvas>().sortingOrder = -1;
            Text text = UiParts.AddPlainText(canvas.transform, "Text", 24, new Vector2(0f, -410f), new Vector2(1500f, 90f), UiParts.Pale);
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.lineSpacing = 1.4f;
            // 雪や暖炉の前でも読めるようにする
            var shadow = text.gameObject.AddComponent<Outline>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(3f, -3f);
            var group = text.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;

            var view = canvas.AddComponent<MurmurView>();
            UiParts.Assign(view, "_group", group);
            UiParts.Assign(view, "_text", text);
            var presenter = canvas.AddComponent<MurmurPresenter>();
            UiParts.Assign(presenter, "_view", view);
            UiParts.Assign(presenter, "_texts", HudMenu.LoadOrCreateTexts());
            UiParts.Assign(presenter, "_input", capture.GetComponent<PlayerInputReader>());
            UiParts.Assign(presenter, "_capture", capture);

            EditorSceneManager.MarkSceneDirty(canvas.scene);
            EditorSceneManager.SaveScene(canvas.scene);
            Debug.Log("独り言の表示を付けた。再生して、懐中電灯やスイッチを調べると確かめられる");
        }
    }
}
