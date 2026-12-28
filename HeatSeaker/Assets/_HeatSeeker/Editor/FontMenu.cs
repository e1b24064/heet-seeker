using System.Collections.Generic;
using HeatSeeker.Core;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// メモ以外の画面の文字を、全部ドット文字にそろえる。もう一度実行しても、変わるのはまだ替えていない文字だけ。
    /// 一緒に、エンディングにクリア時間を足す。
    /// </summary>
    public static class FontMenu
    {
        private const string SceneFolder = "Assets/_HeatSeeker/Scenes/";
        private const string FlowPrefab = "Assets/_HeatSeeker/Resources/GameFlow.prefab";
        private const string EndingScene = SceneFolder + "Ending.unity";
        private const string ClearTimeName = "ClearTime";
        private const int DotSize = 8;

        private static readonly string[] Scenes =
        {
            SceneFolder + "Title.unity", SceneFolder + "Intro.unity", SceneFolder + "Mansion.unity", EndingScene,
        };

        // ドット文字は1文字の幅が広いので、前の書体の大きさから、はみ出さない大きさに替える
        private static readonly Dictionary<int, int> Sizes = new Dictionary<int, int>
        {
            { 96, 72 }, { 92, 64 }, { 80, 72 }, { 64, 48 }, { 48, 32 }, { 44, 32 }, { 38, 32 },
            { 34, 24 }, { 32, 24 }, { 30, 24 }, { 26, 24 }, { 24, 16 }, { 22, 16 },
        };

        [MenuItem("HeatSeeker/文字の書体をそろえる")]
        private static void Unify()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            HudMenu.LoadOrCreateTexts();
            int count = 0;
            GameObject flow = PrefabUtility.LoadPrefabContents(FlowPrefab);
            count += Restyle(flow);
            PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);

            foreach (string path in Scenes)
            {
                Scene scene = EditorSceneManager.OpenScene(path);
                foreach (GameObject root in scene.GetRootGameObjects()) count += Restyle(root);
                if (path == EndingScene) AddClearTime();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            EditorSceneManager.OpenScene(Scenes[0]);
            Debug.Log($"{count}か所の文字を、ドット文字に替えた");
        }

        /// <returns>替えた文字の数</returns>
        private static int Restyle(GameObject root)
        {
            Font dots = UiParts.LoadDotFont();
            int count = 0;
            foreach (Text text in root.GetComponentsInChildren<Text>(true))
            {
                if (text.font == dots || IsNote(text)) continue;

                text.font = dots;
                text.fontSize = Sizes.TryGetValue(text.fontSize, out int size) ? size : RoundToDots(text.fontSize);
                EditorUtility.SetDirty(text);
                count++;
            }
            return count;
        }

        // メモの紙と、一覧の題名は、長い文章と日本語が入るので替えない
        private static bool IsNote(Text text)
        {
            bool isTitleInList = text.GetComponent<Button>() != null && text.GetComponent<LocalizedText>() == null;
            return isTitleInList || text.GetComponentInParent<NoteView>(true) != null;
        }

        private static int RoundToDots(int size) => Mathf.Max(DotSize, Mathf.RoundToInt(size * 0.75f / DotSize) * DotSize);

        private static void AddClearTime()
        {
            GameObject canvas = GameObject.Find("Screen");
            if (canvas == null || canvas.transform.Find(ClearTimeName) != null) return;

            Text text = UiParts.AddPlainText(canvas.transform, ClearTimeName, 32, new Vector2(0f, -60f), new Vector2(1400f, 60f), Color.black);
            UiParts.Assign(text.gameObject.AddComponent<ClearTimeText>(), "_texts", HudMenu.LoadOrCreateTexts());
            Transform hint = canvas.transform.Find("Hint");
            if (hint != null) ((RectTransform)hint).anchoredPosition = new Vector2(0f, -180f);
        }
    }
}
