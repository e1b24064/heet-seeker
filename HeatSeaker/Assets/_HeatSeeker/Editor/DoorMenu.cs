using HeatSeeker.Fire;
using HeatSeeker.Guest;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using HeatSeeker.Mansion;
using HeatSeeker.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 確認用の部屋の出入り口に、普通の扉と凍った扉を1つずつ付ける。
    /// 一緒に、Playerに「使う」部品、Guestに扉を開ける部品を付ける。
    /// </summary>
    public static class DoorMenu
    {
        private const string RoomName = "DarkRoom";
        private const string GroupName = "TestDoors";
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Rooms/";

        private const float Width = 1.2f;
        private const float Height = 2.1f;
        private const float Thickness = 0.05f;
        private const float KnobHeight = 1f;

        [MenuItem("HeatSeeker/扉と、凍った扉を置く")]
        private static void Place()
        {
            GameObject room = GameObject.Find(RoomName);
            var items = Object.FindObjectOfType<PlayerItems>();
            var lighter = Object.FindObjectOfType<Lighter>();
            var guest = Object.FindObjectOfType<GuestMover>();
            if (room == null || items == null || lighter == null || guest == null)
            {
                Debug.LogError($"シーンに、{RoomName}、持ち物の付いたPlayer、Guestのどれかがない");
                return;
            }

            ItemSetupMenu.SetUpInteraction(items.gameObject, lighter.transform.parent);
            if (guest.GetComponent<GuestDoorOpener>() == null) Undo.AddComponent<GuestDoorOpener>(guest.gameObject);

            Transform old = room.transform.Find(GroupName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var group = new GameObject(GroupName);
            Undo.RegisterCreatedObjectUndo(group, "扉と、凍った扉を置く");
            group.transform.SetParent(room.transform, false);

            // 最初の部屋の出口と、奥の部屋の入口。壁の厚みの真ん中に置く
            Build(group.transform, "FrozenDoor", new Vector3(0f, 0f, 3.1f), 0f, isFrozen: true);
            Build(group.transform, "Door", new Vector3(0f, 0f, 9.3f), 0f, isFrozen: false);

            EditorSceneManager.MarkSceneDirty(room.scene);
            Selection.activeGameObject = group;
        }

        /// <param name="angle">向き（度）。0で、南北に通り抜ける扉になる</param>
        /// <param name="key">開けるのに要る鍵。なければ、鍵のかかっていない扉になる</param>
        internal static GameObject Build(Transform parent, string name, Vector3 position, float angle, bool isFrozen,
            ItemData key = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            root.transform.localRotation = Quaternion.Euler(0f, angle, 0f);

            Transform hinge = new GameObject("Hinge").transform;
            hinge.SetParent(root.transform, false);
            hinge.localPosition = new Vector3(-Width / 2f, 0f, 0f);

            // 見た目は後から付けるので、当たり判定だけを置く
            Transform panel = new GameObject("Panel").transform;
            panel.SetParent(hinge, false);
            panel.localPosition = new Vector3(Width / 2f, Height / 2f, 0f);
            panel.localScale = new Vector3(Width - 0.02f, Height - 0.02f, Thickness);
            panel.gameObject.AddComponent<BoxCollider>();

            var blocker = root.AddComponent<NavMeshObstacle>();
            blocker.shape = NavMeshObstacleShape.Box;
            blocker.center = new Vector3(0f, Height / 2f, 0f);
            blocker.size = new Vector3(Width, Height, 0.3f);
            blocker.carving = true;
            blocker.enabled = false;

            var serialized = new SerializedObject(root.AddComponent<Door>());
            serialized.FindProperty("_hinge").objectReferenceValue = hinge;
            serialized.FindProperty("_panel").objectReferenceValue = panel.GetComponent<Collider>();
            serialized.FindProperty("_blocker").objectReferenceValue = blocker;
            serialized.FindProperty("_key").objectReferenceValue = key;
            if (isFrozen) serialized.FindProperty("_ice").objectReferenceValue = BuildIce(hinge);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            DoorModel.DressDoor(root, isFrozen, key != null);
            return root;
        }

        private static Ice BuildIce(Transform hinge)
        {
            var ice = new GameObject("Ice");
            ice.transform.SetParent(hinge, false);
            ice.transform.localPosition = new Vector3(1.07f, KnobHeight, 0f);

            // 暗くても狙いやすいように、見た目より少し大きくする。扉の両側から触れる
            var hit = ice.AddComponent<BoxCollider>();
            hit.isTrigger = true;
            hit.size = new Vector3(0.34f, 0.5f, 0.3f);

            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(ice.transform, false);
            var component = ice.AddComponent<Ice>();
            var serialized = new SerializedObject(component);
            serialized.FindProperty("_visual").objectReferenceValue = visual;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return component;
        }

        // 見た目だけの箱。当たり判定は付けない
        internal static GameObject Decorate(Transform parent, string name, Material material, Vector3 center, Vector3 size)
        {
            GameObject box = Box(parent, name, material, center, size);
            Object.DestroyImmediate(box.GetComponent<Collider>());
            return box;
        }

        private static GameObject Box(Transform parent, string name, Material material, Vector3 center, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = center;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }

        internal static Material LoadOrCreate(string name, Color color)
        {
            string path = $"{MaterialFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit")) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
