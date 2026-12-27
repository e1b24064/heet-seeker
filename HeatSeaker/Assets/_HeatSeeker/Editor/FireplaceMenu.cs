using HeatSeeker.Fire;
using HeatSeeker.Temperature;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 確認用の部屋の奥に、箱で作った仮の暖炉を置く。
    /// </summary>
    public static class FireplaceMenu
    {
        private const string RoomName = "DarkRoom";
        private const string ObjectName = "Fireplace";
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Rooms/";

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
            Material stone = LoadOrCreate("M_TempStone", new Color(0.24f, 0.23f, 0.22f), Color.clear);
            Material log = LoadOrCreate("M_TempLog", new Color(0.16f, 0.10f, 0.06f), Color.clear);
            Material flame = LoadOrCreate("M_TempFlame", Color.black, new Color(1f, 0.42f, 0.08f, 1f));

            // 数字は、箱の中心と大きさ（m）
            Box(root, "Left", stone, new Vector3(-0.68f, 0.45f, 0.25f), new Vector3(0.3f, 0.9f, 0.5f));
            Box(root, "Right", stone, new Vector3(0.68f, 0.45f, 0.25f), new Vector3(0.3f, 0.9f, 0.5f));
            Box(root, "Top", stone, new Vector3(0f, 1.05f, 0.28f), new Vector3(1.8f, 0.3f, 0.56f));
            Box(root, "Back", stone, new Vector3(0f, 0.45f, 0.04f), new Vector3(1.1f, 0.9f, 0.08f));
            Box(root, "LogFront", log, new Vector3(0f, 0.06f, 0.34f), new Vector3(0.7f, 0.1f, 0.12f));
            Box(root, "LogBack", log, new Vector3(0f, 0.06f, 0.18f), new Vector3(0.6f, 0.1f, 0.12f));

            // 縮む時に下が浮かないよう、根元を軸にする
            var flameRoot = new GameObject("Flame").transform;
            flameRoot.SetParent(root.transform, false);
            flameRoot.localPosition = new Vector3(0f, 0.11f, 0.26f);
            Flame(flameRoot, flame, -0.16f, 0.24f);
            Flame(flameRoot, flame, 0.02f, 0.38f);
            Flame(flameRoot, flame, 0.19f, 0.2f);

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
        }

        private static void Flame(Transform parent, Material material, float x, float height)
        {
            GameObject flame = Box(parent.gameObject, "Tongue", material,
                new Vector3(x, height / 2f, 0f), new Vector3(0.13f, height, 0.08f));
            // 光の邪魔をしないよう、影は落とさない
            flame.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.DestroyImmediate(flame.GetComponent<Collider>());
        }

        private static GameObject Box(GameObject parent, string name, Material material, Vector3 center, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent.transform, false);
            box.transform.localPosition = center;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }

        private static Material LoadOrCreate(string name, Color color, Color glow)
        {
            string path = $"{MaterialFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit")) { color = color };
            if (glow.a > 0f)
            {
                material.SetTexture("_EmissiveTex",
                    AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_HeatSeeker/Art/Guest/Frost/White.png"));
                material.SetColor("_EmissionColor", glow);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
