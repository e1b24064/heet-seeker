using System.Collections.Generic;
using HeatSeeker.Escape;
using HeatSeeker.Guest;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 確認用の奥の部屋の隣に、鍵のかかったガレージと仮の除雪車を作り、部品4つを部屋に散らす。
    /// </summary>
    public static class GarageMenu
    {
        private const string RoomName = "DarkRoom";
        private const string GroupName = "TestGarage";
        private const string OldWallPath = "RoomB/WallWest";
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Rooms/";

        [MenuItem("HeatSeeker/ガレージと除雪車を置く")]
        private static void Place()
        {
            GameObject room = GameObject.Find(RoomName);
            var input = Object.FindObjectOfType<PlayerInputReader>();
            var guest = Object.FindObjectOfType<GuestMover>();
            Transform oldWall = room == null ? null : room.transform.Find(OldWallPath);
            if (input == null || guest == null || oldWall == null)
            {
                Debug.LogError($"シーンに、{RoomName}の{OldWallPath}、Player、Guestのどれかがない");
                return;
            }

            Dictionary<ItemKind, ItemData> items = ItemSetupMenu.EnsureItems();

            Transform old = room.transform.Find(GroupName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var group = new GameObject(GroupName);
            Undo.RegisterCreatedObjectUndo(group, "ガレージと除雪車を置く");
            group.transform.SetParent(room.transform, false);

            // 奥の部屋の西の壁を、扉の穴が開いた壁に替える
            Undo.RecordObject(oldWall.gameObject, "ガレージと除雪車を置く");
            oldWall.gameObject.SetActive(false);
            BuildRoom(group.transform);
            DoorMenu.Build(group.transform, "GarageDoor", new Vector3(-3.1f, 0f, 10.6f), 90f, false, items[ItemKind.Key]);

            GameObject snowcat = BuildSnowcat(group.transform);
            var ending = snowcat.AddComponent<EscapeEnding>();
            Assign(ending, "_input", input);
            Assign(ending, "_temperature", input.GetComponent<PlayerTemperature>());
            Assign(ending, "_guest", guest.gameObject);

            // バッテリーは、「持ち物を使えるようにする」で奥の部屋の机に置いてある
            ItemSetupMenu.Put(group, items[ItemKind.GlowPlug], new Vector3(1.85f, 0.75f, 0.85f), 40f);
            ItemSetupMenu.Put(group, items[ItemKind.Antifreeze], new Vector3(-2f, 0f, -2f), 25f);
            ItemSetupMenu.Put(group, items[ItemKind.DriveBelt], new Vector3(0.6f, 0f, 6f), 0f);

            EditorSceneManager.MarkSceneDirty(room.scene);
            Selection.activeGameObject = snowcat;
        }

        private static void BuildRoom(Transform parent)
        {
            Material wall = Load("M_TempWall", new Color(0.35f, 0.33f, 0.30f));
            Material floor = Load("M_TempConcrete", new Color(0.24f, 0.24f, 0.25f));

            // 数字は、箱の端から端まで（m）。順に、左右、上下、奥行き
            Span(parent, "Floor", floor, -9.4f, -3.2f, -0.2f, 0f, 9f, 15.8f);
            Span(parent, "Ceiling", wall, -9.4f, -3.2f, 3f, 3.2f, 9f, 15.8f);
            Span(parent, "WallWest", wall, -9.4f, -9.2f, 0f, 3f, 9f, 15.8f);
            Span(parent, "WallNorth", wall, -9.2f, -3.2f, 0f, 3f, 15.6f, 15.8f);
            Span(parent, "WallSouth", wall, -9.2f, -3.2f, 0f, 3f, 9f, 9.2f);
            Span(parent, "WallDoorSouth", wall, -3.2f, -3f, 0f, 3f, 9.2f, 10f);
            Span(parent, "WallDoorNorth", wall, -3.2f, -3f, 0f, 3f, 11.2f, 15.6f);
            Span(parent, "WallDoorTop", wall, -3.2f, -3f, 2.1f, 3f, 10f, 11.2f);
        }

        internal static GameObject BuildSnowcat(Transform parent)
        {
            Material paint = Load("M_TempSnowcat", new Color(0.55f, 0.13f, 0.06f));
            Material black = Load("M_TempRubber", new Color(0.08f, 0.08f, 0.08f));
            Material metal = Load("M_TempBlade", new Color(0.4f, 0.4f, 0.38f));
            Material glass = Load("M_TempGlass", new Color(0.12f, 0.16f, 0.18f));

            var root = new GameObject("Snowcat");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(-6.6f, 0f, 12.6f);
            // 前を、入口のある南へ向ける
            root.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            // 当たり判定。見た目は揺らすので、分けておく
            Hit(root, new Vector3(0f, 0.55f, 0f), new Vector3(1.9f, 1.1f, 3.3f));
            Hit(root, new Vector3(0f, 1.5f, -0.35f), new Vector3(1.4f, 0.9f, 1.6f));
            Hit(root, new Vector3(0f, 0.35f, 1.95f), new Vector3(2f, 0.65f, 0.2f));

            Transform body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            for (int side = -1; side <= 1; side += 2)
            {
                Box(body, "Track", black, new Vector3(side * 0.74f, 0.27f, 0f), new Vector3(0.42f, 0.54f, 3.2f));
                Box(body, "SideWindow", glass, new Vector3(side * 0.7f, 1.6f, -0.35f), new Vector3(0.03f, 0.5f, 1.2f));
                Box(body, "HeadlightCase", metal, new Vector3(side * 0.5f, 0.82f, 1.62f), new Vector3(0.24f, 0.2f, 0.08f));
            }
            Box(body, "Hull", paint, new Vector3(0f, 0.8f, 0f), new Vector3(1.5f, 0.6f, 3.2f));
            Box(body, "Cab", paint, new Vector3(0f, 1.5f, -0.35f), new Vector3(1.38f, 0.88f, 1.5f));
            Box(body, "FrontWindow", glass, new Vector3(0f, 1.6f, 0.41f), new Vector3(1.1f, 0.5f, 0.03f));
            Box(body, "Blade", metal, new Vector3(0f, 0.36f, 1.95f), new Vector3(2f, 0.6f, 0.08f));
            Box(body, "BladeArm", metal, new Vector3(0f, 0.36f, 1.75f), new Vector3(0.5f, 0.12f, 0.35f));
            Box(body, "Panel", black, new Vector3(0f, 1.12f, 0.75f), new Vector3(0.8f, 0.05f, 0.22f));

            var lamps = new Renderer[4];
            for (int i = 0; i < lamps.Length; i++)
                lamps[i] = Box(body, "Lamp", black, new Vector3(-0.27f + 0.18f * i, 1.16f, 0.75f), new Vector3(0.09f, 0.05f, 0.09f))
                    .GetComponent<MeshRenderer>();

            var lightObject = new GameObject("Headlight");
            lightObject.transform.SetParent(root.transform, false);
            // 排土板の影にならないよう、少し高く、前に出す
            lightObject.transform.localPosition = new Vector3(0f, 1f, 2.15f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.92f, 0.75f);
            light.range = 7f;
            light.intensity = 1.6f;
            light.shadows = LightShadows.Hard;
            light.shadowNearPlane = 0.1f;
            light.renderMode = LightRenderMode.ForcePixel;

            var snowcat = root.AddComponent<Snowcat>();
            Assign(snowcat, "_body", body);
            Assign(snowcat, "_headlight", light);
            var serialized = new SerializedObject(snowcat);
            SerializedProperty list = serialized.FindProperty("_lamps");
            list.arraySize = lamps.Length;
            for (int i = 0; i < lamps.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = lamps[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        private static void Hit(GameObject root, Vector3 center, Vector3 size)
        {
            var hit = root.AddComponent<BoxCollider>();
            hit.center = center;
            hit.size = size;
        }

        // 見た目だけの箱
        private static GameObject Box(Transform parent, string name, Material material, Vector3 center, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = center;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            Object.DestroyImmediate(box.GetComponent<Collider>());
            return box;
        }

        // 当たり判定のある、壁や床
        private static void Span(Transform parent, string name, Material material,
            float left, float right, float bottom, float top, float back, float front)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = new Vector3((left + right) / 2f, (bottom + top) / 2f, (back + front) / 2f);
            box.transform.localScale = new Vector3(right - left, top - bottom, front - back);
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Material Load(string name, Color color)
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
