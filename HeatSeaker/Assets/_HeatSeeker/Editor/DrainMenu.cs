using System.Linq;
using HeatSeeker.Guest;
using HeatSeeker.Player;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>館のシーンに、体温を吸われる表現（赤い熱、心臓の音、Guestの飲み込む音と光）を付ける。</summary>
    public static class DrainMenu
    {
        private const string MansionScene = "Assets/_HeatSeeker/Scenes/Mansion.unity";
        private const string AudioFolder = "Assets/_HeatSeeker/Audio/";

        [MenuItem("HeatSeeker/体温を吸われる表現を付ける")]
        private static void Place()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EditorSceneManager.OpenScene(MansionScene);
            var capture = Object.FindObjectOfType<PlayerCapture>();
            var head = Object.FindObjectOfType<GuestHead>();
            Camera view = capture == null ? null : capture.GetComponentInChildren<Camera>();
            if (view == null || head == null)
            {
                Debug.LogError("館のシーンに、カメラの付いたPlayerか、Guestがない");
                return;
            }

            var vision = GetOrAdd<DrainVision>(view.gameObject);
            UiParts.Assign(vision, "_capture", capture);
            UiParts.Assign(vision, "_head", head);
            UiParts.Assign(vision, "_shader", Shader.Find("HeatSeeker/Heat Drain"));
            // 後から付けるので、冷えの効果より下、画質を落とす効果より上に入る
            ColdMenu.MoveAboveRetroEffect(view.gameObject, vision);

            UiParts.Assign(GetOrAdd<Heartbeat>(capture.gameObject), "_beat",
                AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Player/Heartbeat.wav"));
            AssignGulps(GetOrAdd<GuestFeeding>(head.gameObject));

            EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
            EditorSceneManager.SaveScene(view.gameObject.scene);
            Debug.Log("体温を吸われる表現を付けた。Guestに捕まると確かめられる");
        }

        // ファイルを足して実行し直すと、増えた分も入る
        private static void AssignGulps(GuestFeeding feeding)
        {
            AudioClip[] clips = AssetDatabase.FindAssets("Grab_Gulp_ t:AudioClip", new[] { AudioFolder + "Guest" })
                .Select(id => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(id))).ToArray();
            var serialized = new SerializedObject(feeding);
            SerializedProperty gulps = serialized.FindProperty("_gulps");
            gulps.arraySize = clips.Length;
            for (int i = 0; i < clips.Length; i++) gulps.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }
    }
}
