using HeatSeeker.Guest;
using HeatSeeker.Mansion;
using HeatSeeker.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 開いているシーンのGuestを、自分で動ける状態にする。
    /// </summary>
    public static class GuestSetupMenu
    {
        private const string RoomName = "DarkRoom";
        private const string AudioFolder = "Assets/_HeatSeeker/Audio/Guest/";

        [MenuItem("HeatSeeker/Guestを自分で動けるようにする")]
        private static void SetUp()
        {
            var head = Object.FindObjectOfType<GuestHead>();
            GameObject room = GameObject.Find(RoomName);
            if (head == null || room == null)
            {
                Debug.LogError($"シーンに、Guestか{RoomName}がない");
                return;
            }

            GameObject guest = head.gameObject;
            AddIfMissing<WalkableArea>(room);
            AddIfMissing<GuestMover>(guest);
            AddIfMissing<GuestGrounding>(guest);
            AddIfMissing<GuestCrawl>(guest);
            AddIfMissing<GuestPerception>(guest);
            AddIfMissing<GuestGrabSound>(guest);
            AddIfMissing<GuestTension>(guest);
            SetUpTension(guest.GetComponent<GuestTension>());
            AddIfMissing<GuestBrain>(guest);
            SetUpGrab(head);
            AddIfMissing<GuestVoice>(guest);
            SetUpVoice(guest.GetComponent<GuestVoice>());

            // 確認用の操作が残っていると、2つの仕組みが同時に動かそうとしてしまう
            var preview = guest.GetComponent<GuestPosePreview>();
            if (preview != null)
            {
                Undo.RecordObject(preview, "確認用の操作を切る");
                preview.enabled = false;
            }

            EditorSceneManager.MarkSceneDirty(guest.scene);
            Debug.Log("Guestが自分で動けるようになった", guest);
        }

        // 捕まえるために要る、Playerの部品と音をそろえる
        private static void SetUpGrab(GuestHead head)
        {
            var player = Object.FindObjectOfType<PlayerLook>();
            if (player == null)
            {
                Debug.LogError("シーンにPlayerがない");
                return;
            }

            AddIfMissing<PlayerCapture>(player.gameObject);
            Assign(head.GetComponent<GuestBrain>(), "_captive", player.GetComponent<PlayerCapture>());

            var sound = head.GetComponent<GuestGrabSound>();
            Assign(sound, "_lunge", AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Grab_Lunge.wav"));
            Assign(sound, "_scare", AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Grab_Scare.wav"));
            Assign(sound, "_stick", AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Grab_Stick.wav"));
            Assign(sound, "_suction", AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Grab_Suction.wav"));
            Assign(sound, "_swat", AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Grab_Swat.wav"));
            Assign(sound, "_rip", AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "Grab_Rip.wav"));

            // 見せすぎになるのでやめた、喉のモデル
            var tornHead = (Transform)new SerializedObject(head).FindProperty("_tornHead").objectReferenceValue;
            Transform throat = tornHead.Find("Throat");
            if (throat != null) Undo.DestroyObjectImmediate(throat.gameObject);
        }

        private static void SetUpTension(GuestTension tension)
        {
            AssignTension(tension, "_rise", "Rise");
            AssignTension(tension, "_hit", "Hit");
            AssignTension(tension, "_low.Clip", "Low");
            AssignTension(tension, "_jaw.Clip", "Jaw");
            AssignTension(tension, "_high.Clip", "High");
            AssignTension(tension, "_dissonance.Clip", "Dissonance");
        }

        private static void AssignTension(GuestTension tension, string field, string file) =>
            Assign(tension, field, AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioFolder}Tension_{file}.wav"));

        // 名前の先頭で、どの場面の音かを見分ける。ファイルを足して実行し直すと、増えた分も入る
        private static void SetUpVoice(GuestVoice voice)
        {
            AssignClips(voice, "_wanderLines", "Guest_Wander_");
            AssignClips(voice, "_searchLines", "Guest_Search_");
            AssignClips(voice, "_warmLines", "Guest_Warm_");
            AssignClips(voice, "_spotLines", "Guest_Spot_");
            AssignClips(voice, "_grabLines", "Guest_Grab_");
            AssignClips(voice, "_jaw", "Guest_Jaw_");
        }

        private static void AssignClips(Object target, string field, string prefix)
        {
            string[] ids = AssetDatabase.FindAssets($"{prefix} t:AudioClip", new[] { AudioFolder.TrimEnd('/') });
            var serialized = new SerializedObject(target);
            SerializedProperty clips = serialized.FindProperty(field);
            clips.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
            {
                clips.GetArrayElementAtIndex(i).objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(ids[i]));
            }
            serialized.ApplyModifiedProperties();
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedProperties();
        }

        private static void AddIfMissing<T>(GameObject target) where T : Component
        {
            if (target.GetComponent<T>() == null) Undo.AddComponent<T>(target);
        }
    }
}
