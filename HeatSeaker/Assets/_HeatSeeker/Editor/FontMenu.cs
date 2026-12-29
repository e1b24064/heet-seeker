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
        private const int DotSize = 8;

        private static readonly string[] Scenes =
        {
            SceneFolder + "Title.unity", SceneFolder + "Intro.unity", SceneFolder + "Mansion.unity", SceneFolder + "Ending.unity",
            // 館のシーンの元になるので、一緒にそろえる
            SceneFolder + "DarkRoom.unity",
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
                count += Restyle(scene);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            EditorSceneManager.OpenScene(Scenes[0]);
            Debug.Log($"{count}か所の文字を、ドット文字に替えた");
        }

        /// <summary>開いているシーンの文字をそろえる。</summary>
        /// <returns>替えた文字の数</returns>
        internal static int Restyle(Scene scene)
        {
            int count = 0;
            foreach (GameObject root in scene.GetRootGameObjects()) count += Restyle(root);
            return count;
        }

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
    }
}
