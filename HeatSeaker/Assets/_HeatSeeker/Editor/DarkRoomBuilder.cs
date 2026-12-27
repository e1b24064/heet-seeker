using HeatSeeker.Core;
using HeatSeeker.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 暗さを決めるための仮の部屋を作る。6m四方の部屋2つを、廊下でつなぐ。
    /// 本物の館ができたら、このファイルごと消してよい。
    /// </summary>
    public static class DarkRoomBuilder
    {
        private const string RootName = "DarkRoom";
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Rooms";
        private const string ProfilePath = "Assets/_HeatSeeker/Data/DarknessProfile.asset";
        private const string ShaderName = "HeatSeeker/Retro Lit";

        private const float Height = 3f;
        private const float DoorHeight = 2.1f;

        [MenuItem("HeatSeeker/暗さ確認用の部屋を作る")]
        private static void Build()
        {
            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError($"シェーダー「{ShaderName}」が見つからない");
                return;
            }

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("暗さ確認用の部屋を作る");

            GameObject old = GameObject.Find(RootName);
            if (old != null) Undo.DestroyObjectImmediate(old);

            var root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, RootName);

            BuildRooms(root.transform, shader);
            AddDarkness(root);
            PrepareScene();

            Selection.activeObject = AssetDatabase.LoadAssetAtPath<DarknessProfile>(ProfilePath);
            EditorSceneManager.MarkSceneDirty(root.scene);
        }

        private static void BuildRooms(Transform root, Shader shader)
        {
            Material wall = LoadOrCreateMaterial("M_TempWall", shader, new Color(0.35f, 0.33f, 0.30f));
            Material floor = LoadOrCreateMaterial("M_TempFloor", shader, new Color(0.22f, 0.15f, 0.10f));
            Material wood = LoadOrCreateMaterial("M_TempFurniture", shader, new Color(0.10f, 0.06f, 0.04f));

            // 数字は、箱の端から端まで（m）。順に、左右、上下、奥行き
            Box(root, "Floor", floor, -3.2f, 3.2f, -0.2f, 0f, -3.2f, 15.6f);
            Box(root, "Ceiling", wall, -3.2f, 3.2f, Height, Height + 0.2f, -3.2f, 15.6f);

            Transform roomA = Group(root, "RoomA");
            Box(roomA, "WallWest", wall, -3.2f, -3f, 0f, Height, -3.2f, 3.2f);
            Box(roomA, "WallEast", wall, 3f, 3.2f, 0f, Height, -3.2f, 3.2f);
            Box(roomA, "WallSouth", wall, -3f, 3f, 0f, Height, -3.2f, -3f);
            WallWithDoor(roomA, wall, 3f);

            Transform corridor = Group(root, "Corridor");
            Box(corridor, "WallWest", wall, -1.2f, -1f, 0f, Height, 3.2f, 9.2f);
            Box(corridor, "WallEast", wall, 1f, 1.2f, 0f, Height, 3.2f, 9.2f);

            Transform roomB = Group(root, "RoomB");
            Box(roomB, "WallWest", wall, -3.2f, -3f, 0f, Height, 9.2f, 15.6f);
            Box(roomB, "WallEast", wall, 3f, 3.2f, 0f, Height, 9.2f, 15.6f);
            Box(roomB, "WallNorth", wall, -3f, 3f, 0f, Height, 15.4f, 15.6f);
            WallWithDoor(roomB, wall, 9.2f);

            Table(roomA, wood, 1.4f, 0.6f);
            Box(roomA, "Shelf", wood, -2.9f, -2.5f, 0f, 2f, -1.2f, 0.4f);
            CoatStand(roomA, wood, 2.5f, 2.5f);

            Table(roomB, wood, -1.6f, 12f);
            Box(roomB, "SofaSeat", wood, 1.6f, 2.4f, 0f, 0.45f, 11f, 13f);
            Box(roomB, "SofaBack", wood, 2.4f, 2.7f, 0f, 1f, 11f, 13f);
            Box(roomB, "Cabinet", wood, -2.6f, -1.4f, 0f, 1.8f, 14.8f, 15.3f);
        }

        private static void WallWithDoor(Transform parent, Material material, float z)
        {
            Box(parent, "WallDoorLeft", material, -3f, -0.6f, 0f, Height, z, z + 0.2f);
            Box(parent, "WallDoorRight", material, 0.6f, 3f, 0f, Height, z, z + 0.2f);
            Box(parent, "WallDoorTop", material, -0.6f, 0.6f, DoorHeight, Height, z, z + 0.2f);
        }

        private static void Table(Transform parent, Material material, float x, float z)
        {
            Transform table = Group(parent, "Table");
            Box(table, "Top", material, x - 0.7f, x + 0.7f, 0.7f, 0.75f, z - 0.4f, z + 0.4f);
            for (int side = -1; side <= 1; side += 2)
            {
                float legX = x + side * 0.62f;
                Box(table, "LegFront", material, legX - 0.04f, legX + 0.04f, 0f, 0.7f, z - 0.36f, z - 0.28f);
                Box(table, "LegBack", material, legX - 0.04f, legX + 0.04f, 0f, 0.7f, z + 0.28f, z + 0.36f);
            }
        }

        // 暗いと人影に見えるコート掛け。「見間違える暗さ」になっているかを確かめる
        private static void CoatStand(Transform parent, Material material, float x, float z)
        {
            Transform stand = Group(parent, "CoatStand");
            Box(stand, "Pole", material, x - 0.03f, x + 0.03f, 0f, 1.75f, z - 0.03f, z + 0.03f);
            Box(stand, "Coat", material, x - 0.22f, x + 0.22f, 0.55f, 1.5f, z - 0.12f, z + 0.12f);
            Box(stand, "Hat", material, x - 0.12f, x + 0.12f, 1.62f, 1.8f, z - 0.12f, z + 0.12f);
        }

        private static Transform Group(Transform parent, string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        private static void Box(Transform parent, string name, Material material,
            float left, float right, float bottom, float top, float back, float front)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = new Vector3((left + right) / 2f, (bottom + top) / 2f, (back + front) / 2f);
            box.transform.localScale = new Vector3(right - left, top - bottom, front - back);
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void AddDarkness(GameObject root)
        {
            var profile = AssetDatabase.LoadAssetAtPath<DarknessProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<DarknessProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }

            var serialized = new SerializedObject(root.AddComponent<Darkness>());
            serialized.FindProperty("_profile").objectReferenceValue = profile;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            profile.Apply();
        }

        private static void PrepareScene()
        {
            RenderSettings.skybox = null;
            // 空の明るさが、物に映り込まないようにする
            RenderSettings.reflectionIntensity = 0f;

            foreach (Light light in Object.FindObjectsOfType<Light>())
            {
                if (light.type != LightType.Directional) continue;
                Undo.RecordObject(light.gameObject, "Directional Lightを切る");
                light.gameObject.SetActive(false);
            }

            var player = Object.FindObjectOfType<PlayerMovement>();
            if (player == null) return;
            Undo.RecordObject(player.transform, "Playerを部屋に移す");
            player.transform.SetPositionAndRotation(new Vector3(0f, 0.1f, -2f), Quaternion.identity);
        }

        private static Material LoadOrCreateMaterial(string name, Shader shader, Color color)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
