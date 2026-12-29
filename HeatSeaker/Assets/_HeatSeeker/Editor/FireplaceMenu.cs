using HeatSeeker.Fire;
using HeatSeeker.Temperature;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 確認用の部屋の奥に、暖炉を置く。
    /// </summary>
    public static class FireplaceMenu
    {
        private const string RoomName = "DarkRoom";
        private const string ObjectName = "Fireplace";

        [MenuItem("HeatSeeker/仮の暖炉を置く")]
        private static void Place()
        {
            GameObject room = GameObject.Find(RoomName);
            var player = Object.FindObjectOfType<PlayerTemperature>();
            if (room == null || player == null)
            {
                Debug.LogError($"シーンに、{RoomName}かPlayerがない");
                return;
            }

            Transform old = room.transform.Find(ObjectName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            var root = new GameObject(ObjectName);
            Undo.RegisterCreatedObjectUndo(root, "仮の暖炉を置く");
            root.transform.SetParent(room.transform, false);
            // 奥の部屋の、扉と向かい合う壁。前が部屋の内側を向く
            root.transform.localPosition = new Vector3(0f, 0f, 15.4f);
            root.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Build(root);

            if (player.GetComponent<FireplaceWarmth>() == null) Undo.AddComponent<FireplaceWarmth>(player.gameObject);
            EditorSceneManager.MarkSceneDirty(room.scene);
            Selection.activeGameObject = root;
        }

        internal static void Build(GameObject root)
        {
            // 当たり判定。数字は、箱の中心と大きさ（m）
            Hit(root, "Left", new Vector3(-0.68f, 0.45f, 0.25f), new Vector3(0.3f, 0.9f, 0.5f));
            Hit(root, "Right", new Vector3(0.68f, 0.45f, 0.25f), new Vector3(0.3f, 0.9f, 0.5f));
            Hit(root, "Top", new Vector3(0f, 1.05f, 0.28f), new Vector3(1.8f, 0.3f, 0.56f));
            Hit(root, "Back", new Vector3(0f, 0.45f, 0.04f), new Vector3(1.1f, 0.9f, 0.08f));
            Hit(root, "LogFront", new Vector3(0f, 0.06f, 0.34f), new Vector3(0.7f, 0.1f, 0.12f));
            Hit(root, "LogBack", new Vector3(0f, 0.06f, 0.18f), new Vector3(0.6f, 0.1f, 0.12f));

            // 縮む時に下が浮かないよう、根元を軸にする
            var flameRoot = new GameObject("Flame").transform;
            flameRoot.SetParent(root.transform, false);
            flameRoot.localPosition = new Vector3(0f, 0.11f, 0.26f);

            var lightObject = new GameObject("Light");
            lightObject.transform.SetParent(root.transform, false);
            // 石の内側に置くと影で光が出てこないので、少し前に出す
            lightObject.transform.localPosition = new Vector3(0f, 0.5f, 0.65f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.5f, 0.2f);
            light.range = 8f;
            light.intensity = 2.2f;
            light.shadows = LightShadows.Hard;
            light.shadowNearPlane = 0.1f;
            light.renderMode = LightRenderMode.ForcePixel;
            var flicker = lightObject.AddComponent<FlickeringLight>();

            var serialized = new SerializedObject(root.AddComponent<Fireplace>());
            serialized.FindProperty("_light").objectReferenceValue = light;
            serialized.FindProperty("_flicker").objectReferenceValue = flicker;
            serialized.FindProperty("_flame").objectReferenceValue = flameRoot;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            FireplaceModel.Dress(root);
        }

        private static void Hit(GameObject parent, string name, Vector3 center, Vector3 size)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = center;
            part.transform.localScale = size;
            part.AddComponent<BoxCollider>();
        }
    }
}
