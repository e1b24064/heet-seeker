using System.IO;
using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// タイトル、導入、エンディングの仮のシーンと、段階を切り替えるプレハブを作り、ビルドの一覧に登録する。
    /// すでにあるシーンは作り直さない。
    /// </summary>
    public static class GameFlowMenu
    {
        private const string SceneFolder = "Assets/_HeatSeeker/Scenes/";
        private const string ResourceFolder = "Assets/_HeatSeeker/Resources";
        private const string MansionScene = SceneFolder + "DarkRoom.unity";
        private const string SessionName = "PlaySession";

        private static readonly Color Blood = new Color(0.55f, 0.02f, 0.02f);
        private static readonly Color Pale = new Color(0.8f, 0.82f, 0.85f);

        [MenuItem("HeatSeeker/ゲームの流れを作る")]
        private static void Create()
        {
            Scene mansion = SceneManager.GetActiveScene();
            var temperature = Object.FindObjectOfType<PlayerTemperature>();
            if (mansion.path != MansionScene || temperature == null)
            {
                Debug.LogError("DarkRoomシーンを開いてから実行する");
                return;
            }

            TextTable texts = HudMenu.LoadOrCreateTexts();
            AddSession(temperature);
            CreatePrefab(texts);
            EditorSceneManager.SaveScene(mansion);

            CreateScene("Title", Color.black, Pale, TextKeys.GameTitle, TextKeys.PressAnyKey);
            CreateScene("Intro", Color.black, Pale, TextKeys.IntroPlaceholder, TextKeys.PressAnyKey);
            CreateScene("Ending", Color.white, Color.black, TextKeys.Escaped, TextKeys.PressAnyKey);
            EditorSceneManager.OpenScene(MansionScene);

            // 一番上のシーンから、ゲームが始まる
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(SceneFolder + "Title.unity", true),
                new EditorBuildSettingsScene(SceneFolder + "Intro.unity", true),
                new EditorBuildSettingsScene(MansionScene, true),
                new EditorBuildSettingsScene(SceneFolder + "Ending.unity", true),
            };
            AssetDatabase.SaveAssets();
            Debug.Log("ゲームの流れができた。Titleシーンを開いて再生すると、最初から通して遊べる");
        }

        private static void AddSession(PlayerTemperature temperature)
        {
            if (Object.FindObjectOfType<PlaySession>() != null) return;

            var session = new GameObject(SessionName).AddComponent<PlaySession>();
            Assign(session, "_temperature", temperature);
            Assign(session, "_input", temperature.GetComponent<PlayerInputReader>());
        }

        private static void CreatePrefab(TextTable texts)
        {
            if (!AssetDatabase.IsValidFolder(ResourceFolder)) AssetDatabase.CreateFolder("Assets/_HeatSeeker", "Resources");
            string path = ResourceFolder + "/GameFlow.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;

            GameObject root = CreateCanvas("GameFlow");
            // 照準やほかの表示より、必ず手前に出す
            root.GetComponent<Canvas>().sortingOrder = 100;

            RectTransform coverRect = CreateRect(root.transform, "Cover");
            Stretch(coverRect);
            var cover = coverRect.gameObject.AddComponent<Image>();
            cover.color = Color.black;
            cover.raycastTarget = false;

            RectTransform gameOver = CreateRect(root.transform, "GameOver");
            Stretch(gameOver);
            AddText(gameOver, "Title", texts, TextKeys.GameOver, 72, 40f, Blood);
            GameObject hint = AddText(gameOver, "Hint", texts, TextKeys.PressAnyKey, 24, -80f, Pale);

            var runner = root.AddComponent<GameFlowRunner>();
            Assign(runner, "_cover", cover);
            Assign(runner, "_gameOver", gameOver.gameObject);
            Assign(runner, "_gameOverHint", hint);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        // 中身ができるまでの、文字だけのシーン
        private static void CreateScene(string name, Color background, Color color, string titleKey, string hintKey)
        {
            string path = $"{SceneFolder}{name}.unity";
            if (File.Exists(path)) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // シーンを替えると、前に読み込んだ一覧は捨てられることがあるので、読み直す
            TextTable texts = HudMenu.LoadOrCreateTexts();
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            cameraObject.AddComponent<AudioListener>();

            GameObject canvas = CreateCanvas("Screen");
            AddText(canvas.transform, "Title", texts, titleKey, 72, 40f, color);
            AddText(canvas.transform, "Hint", texts, hintKey, 24, -80f, color);
            EditorSceneManager.SaveScene(scene, path);
        }

        private static GameObject CreateCanvas(string name)
        {
            var root = new GameObject(name);
            root.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            return root;
        }

        private static GameObject AddText(Transform parent, string name, TextTable texts, string key, int size, float y, Color color)
        {
            RectTransform rect = CreateRect(parent, name);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(1600f, 160f);

            var text = rect.gameObject.AddComponent<Text>();
            text.font = UiParts.LoadDotFont();
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.raycastTarget = false;

            var localized = rect.gameObject.AddComponent<LocalizedText>();
            var serialized = new SerializedObject(localized);
            serialized.FindProperty("_texts").objectReferenceValue = texts;
            serialized.FindProperty("_key").stringValue = key;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return rect.gameObject;
        }

        private static RectTransform CreateRect(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
