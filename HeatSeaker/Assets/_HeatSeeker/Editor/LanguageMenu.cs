using HeatSeeker.Core;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 日本語を使えるようにする。書体と文章の一覧をつなぎ、設定の画面に言語の項目を、会話の文字の後ろに黒い板を足す。
    /// もう一度実行しても、足りない分だけを足す。書き換えた文章は残る。
    /// </summary>
    public static class LanguageMenu
    {
        private const string FontFolder = "Assets/_HeatSeeker/Art/Fonts/";
        private const string OldFont = "PressStart2P-Regular";
        private const string NewFont = "HeatSeekerDot-Regular";
        private const string JapanesePath = "Assets/_HeatSeeker/Data/Texts_Japanese.asset";
        private const string FlowPrefab = "Assets/_HeatSeeker/Resources/GameFlow.prefab";
        private const string IntroScene = "Assets/_HeatSeeker/Scenes/Intro.unity";

        [MenuItem("HeatSeeker/日本語を使えるようにする")]
        private static void Create()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("再生を止めてから、もう一度押す");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            RenameFont();
            LinkTexts();
            AddLanguageToSettings();
            AddPlateToIntro();
            Debug.Log("日本語を使えるようにした。設定の画面で、言語を切り替えられる");
        }

        // 前は英語だけだった書体のファイルに、日本語も入れてある。画面の文字とのつながりを保ったまま、名前だけを替える
        private static void RenameFont()
        {
            if (AssetDatabase.LoadAssetAtPath<Font>(FontFolder + OldFont + ".ttf") != null)
            {
                string error = AssetDatabase.RenameAsset(FontFolder + OldFont + ".ttf", NewFont);
                if (!string.IsNullOrEmpty(error)) Debug.LogError($"書体の名前を替えられなかった：{error}");
            }
            // 1つにまとめる前の書体を片付ける
            foreach (string old in new[] { "PressStart2P-OFL.txt", "HeatSeekerDotJP-Regular.ttf", "HeatSeekerDotJP-OFL.txt" })
                if (AssetDatabase.LoadMainAssetAtPath(FontFolder + old) != null) AssetDatabase.DeleteAsset(FontFolder + old);
            UiParts.LoadDotFont();
        }

        private static void LinkTexts()
        {
            var japanese = AssetDatabase.LoadAssetAtPath<TextTable>(JapanesePath);
            if (japanese == null)
            {
                japanese = ScriptableObject.CreateInstance<TextTable>();
                AssetDatabase.CreateAsset(japanese, JapanesePath);
            }
            HudMenu.WriteTexts(japanese, JapaneseTexts.All, overwrites: false);
            UiParts.Assign(HudMenu.LoadOrCreateTexts(), "_japanese", japanese);
            AssetDatabase.SaveAssets();
        }

        private static void AddLanguageToSettings()
        {
            TextTable texts = HudMenu.LoadOrCreateTexts();
            GameObject flow = PrefabUtility.LoadPrefabContents(FlowPrefab);
            if (PauseMenuBuilder.AddLanguage(flow.GetComponentInChildren<PauseView>(true), texts))
                PrefabUtility.SaveAsPrefabAsset(flow, FlowPrefab);
            PrefabUtility.UnloadPrefabContents(flow);
        }

        private static void AddPlateToIntro()
        {
            string opened = SceneManager.GetActiveScene().path;
            Scene scene = EditorSceneManager.OpenScene(IntroScene);
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (ConversationView view in root.GetComponentsInChildren<ConversationView>(true)) IntroConversationView.AddPlate(view);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!string.IsNullOrEmpty(opened)) EditorSceneManager.OpenScene(opened);
        }
    }
}
