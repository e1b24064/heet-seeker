using HeatSeeker.Guest;
using HeatSeeker.Mansion;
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
            AddIfMissing<GuestPerception>(guest);
            AddIfMissing<GuestBrain>(guest);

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

        private static void AddIfMissing<T>(GameObject target) where T : Component
        {
            if (target.GetComponent<T>() == null) Undo.AddComponent<T>(target);
        }
    }
}
