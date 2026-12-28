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
            AddIfMissing<GuestBrain>(guest);
            SetUpGrab(head);
            AddIfMissing<GuestVoice>(guest);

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

        // 捕まえるために要る、Playerの部品をそろえる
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

            // 見せすぎになるのでやめた、喉のモデル
            var tornHead = (Transform)new SerializedObject(head).FindProperty("_tornHead").objectReferenceValue;
            Transform throat = tornHead.Find("Throat");
            if (throat != null) Undo.DestroyObjectImmediate(throat.gameObject);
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
