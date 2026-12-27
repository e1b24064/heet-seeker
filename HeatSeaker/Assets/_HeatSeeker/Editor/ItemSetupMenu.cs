using System.Collections.Generic;
using HeatSeeker.Fire;
using HeatSeeker.Items;
using HeatSeeker.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// アイテム6種の仮の形とデータを作り、Playerに持ち物を付けて、確認用の部屋に並べる。
    /// すでにあるプレハブとデータは作り直さないので、調整した値は消えない。
    /// </summary>
    public static class ItemSetupMenu
    {
        private const string MaterialFolder = "Assets/_HeatSeeker/Art/Items";
        private const string PrefabFolder = "Assets/_HeatSeeker/Prefabs/Items";
        private const string DataFolder = "Assets/_HeatSeeker/Data/Items";
        private const string RoomName = "DarkRoom";
        private const string GroupName = "TestItems";
        private const string HandName = "Hand";
        private const string GlowName = "Glow";
        // #14で置き換えた、前のクラス。消した後でも動くように、名前で探す
        private const string OldControlName = "PlayerLighterControl";
        // 小さい物も暗闇で拾いやすいように、当たり判定はこれより小さくしない（m）
        private const float MinHitSize = 0.2f;

        [MenuItem("HeatSeeker/持ち物を使えるようにする")]
        private static void SetUp()
        {
            var movement = Object.FindObjectOfType<PlayerMovement>();
            var lighter = Object.FindObjectOfType<Lighter>();
            if (movement == null || lighter == null)
            {
                Debug.LogError("シーンに、PlayerかLighterがない");
                return;
            }

            if (!AssetDatabase.IsValidFolder(DataFolder)) AssetDatabase.CreateFolder("Assets/_HeatSeeker/Data", "Items");
            Dictionary<ItemKind, ItemData> items = CreateItems();
            SetHeated(items[ItemKind.FrozenCan], items[ItemKind.WarmCan]);
            // 温かい物ほど赤く、冷たい物は青い
            AddGlow(items[ItemKind.Lighter], new Color(1f, 0.55f, 0.15f));
            AddGlow(items[ItemKind.Firewood], new Color(1f, 0.38f, 0.1f));
            AddGlow(items[ItemKind.WarmCan], new Color(1f, 0.16f, 0.1f));
            AddGlow(items[ItemKind.FrozenCan], new Color(0.25f, 0.65f, 1f));
            AddGlow(items[ItemKind.Key], new Color(1f, 0.85f, 0.25f));
            AddGlow(items[ItemKind.Part], new Color(0.3f, 1f, 0.45f));
            AssetDatabase.SaveAssets();

            // 増えた文章を、画面に出す文章の一覧に足す
            HudMenu.LoadOrCreateTexts();
            SetUpPlayer(movement.gameObject, lighter, items[ItemKind.Lighter]);
            PlaceTestItems(items);
            EditorSceneManager.MarkSceneDirty(movement.gameObject.scene);
            Selection.activeGameObject = movement.gameObject;
        }

        private static Dictionary<ItemKind, ItemData> CreateItems()
        {
            Material steel = LoadOrCreate("M_TempSteel", new Color(0.5f, 0.48f, 0.45f), Color.clear);
            Material bark = LoadOrCreate("M_TempWood", new Color(0.3f, 0.19f, 0.11f), Color.clear);
            Material brass = LoadOrCreate("M_TempBrass", new Color(0.6f, 0.44f, 0.17f), Color.clear);
            Material black = LoadOrCreate("M_TempBlack", new Color(0.12f, 0.12f, 0.13f), Color.clear);
            Material ice = LoadOrCreate("M_TempIce", new Color(0.62f, 0.76f, 0.85f), Color.clear);
            Material can = LoadOrCreate("M_TempCan", new Color(0.42f, 0.15f, 0.08f), Color.clear);
            Material fire = LoadOrCreate("M_TempLighterFlame", Color.black, new Color(1f, 0.6f, 0.2f, 1f));

            var items = new Dictionary<ItemKind, ItemData>();
            // 大きさと位置の単位はm。原点は、床に置いた時に床に付く所
            items[ItemKind.Lighter] = Create(ItemKind.Lighter, new Vector3(0.13f, -0.17f, 0.36f), new Vector3(0f, -20f, 6f), root =>
            {
                Part(root, "Body", PrimitiveType.Cube, steel, new Vector3(0f, 0.022f, 0f), new Vector3(0.034f, 0.044f, 0.013f));
                Part(root, "Chimney", PrimitiveType.Cube, black, new Vector3(0.004f, 0.051f, 0f), new Vector3(0.018f, 0.014f, 0.01f));
                Part(root, "Lid", PrimitiveType.Cube, steel, new Vector3(-0.024f, 0.05f, 0f), new Vector3(0.014f, 0.03f, 0.013f));
                GameObject flame = Part(root, "Flame", PrimitiveType.Cube, fire, new Vector3(0.004f, 0.072f, 0f), new Vector3(0.008f, 0.028f, 0.008f));
                flame.SetActive(false);
                Assign(root.AddComponent<LighterFlame>(), "_flame", flame);
            }, new Vector3(0.06f, 0.07f, 0.02f));
            items[ItemKind.Firewood] = Create(ItemKind.Firewood, new Vector3(0.2f, -0.27f, 0.5f), new Vector3(-20f, 55f, 12f), root =>
            {
                // 円柱は立っているので、横に寝かせる
                Lay(Part(root, "Log", PrimitiveType.Cylinder, bark, new Vector3(0f, 0.045f, 0f), new Vector3(0.09f, 0.18f, 0.09f)));
            }, new Vector3(0.36f, 0.09f, 0.09f));
            items[ItemKind.Key] = Create(ItemKind.Key, new Vector3(0.15f, -0.15f, 0.36f), new Vector3(-75f, 0f, 15f), root =>
            {
                Part(root, "Shaft", PrimitiveType.Cube, brass, new Vector3(0f, 0.004f, 0.02f), new Vector3(0.008f, 0.008f, 0.07f));
                Part(root, "Teeth", PrimitiveType.Cube, brass, new Vector3(0.011f, 0.004f, 0.046f), new Vector3(0.016f, 0.006f, 0.012f));
                Part(root, "Bow", PrimitiveType.Cube, brass, new Vector3(0f, 0.004f, -0.025f), new Vector3(0.032f, 0.008f, 0.022f));
                Part(root, "Tag", PrimitiveType.Cube, black, new Vector3(0f, 0.004f, -0.068f), new Vector3(0.034f, 0.006f, 0.055f));
            }, new Vector3(0.04f, 0.01f, 0.15f));
            items[ItemKind.Part] = Create(ItemKind.Part, new Vector3(0.2f, -0.34f, 0.55f), new Vector3(8f, -25f, 0f), root =>
            {
                Part(root, "Case", PrimitiveType.Cube, black, new Vector3(0f, 0.075f, 0f), new Vector3(0.22f, 0.15f, 0.14f));
                Part(root, "Lid", PrimitiveType.Cube, steel, new Vector3(0f, 0.156f, 0f), new Vector3(0.23f, 0.012f, 0.15f));
                Part(root, "Plus", PrimitiveType.Cube, brass, new Vector3(-0.07f, 0.172f, 0.03f), new Vector3(0.022f, 0.02f, 0.022f));
                Part(root, "Minus", PrimitiveType.Cube, brass, new Vector3(0.07f, 0.172f, 0.03f), new Vector3(0.022f, 0.02f, 0.022f));
            }, new Vector3(0.23f, 0.18f, 0.15f));
            items[ItemKind.FrozenCan] = CreateCan(ItemKind.FrozenCan, ice, steel);
            items[ItemKind.WarmCan] = CreateCan(ItemKind.WarmCan, can, steel);
            return items;
        }

        private static ItemData CreateCan(ItemKind kind, Material body, Material lid)
        {
            return Create(kind, new Vector3(0.16f, -0.21f, 0.4f), new Vector3(6f, 0f, 8f), root =>
            {
                // 円柱の高さは、大きさのyの2倍になる
                Part(root, "Can", PrimitiveType.Cylinder, body, new Vector3(0f, 0.052f, 0f), new Vector3(0.054f, 0.05f, 0.054f));
                Part(root, "Lid", PrimitiveType.Cylinder, lid, new Vector3(0f, 0.104f, 0f), new Vector3(0.048f, 0.002f, 0.048f));
            }, new Vector3(0.054f, 0.106f, 0.054f));
        }

        // 温めると何に変わるかを、前に作ったデータにも書き足す
        private static void SetHeated(ItemData from, ItemData to)
        {
            if (from.Heated == null) Assign(from, "_heated", to);
        }

        // 見た目 → データ → 置いた時のプレハブ、の順に作る。後の2つは互いを指すので、最後につなぐ
        private static ItemData Create(ItemKind kind, Vector3 holdPosition, Vector3 holdAngles,
            System.Action<GameObject> build, Vector3 size)
        {
            string dataPath = $"{DataFolder}/{kind}.asset";
            var data = AssetDatabase.LoadAssetAtPath<ItemData>(dataPath);
            if (data != null) return data;

            GameObject model = SavePrefab($"{kind}_Model", build);
            data = ScriptableObject.CreateInstance<ItemData>();
            AssetDatabase.CreateAsset(data, dataPath);
            GameObject placed = SavePrefab($"{kind}_Placed", root => BuildPlaced(root, model, data, size));

            var serialized = new SerializedObject(data);
            serialized.FindProperty("_kind").enumValueIndex = (int)kind;
            serialized.FindProperty("_model").objectReferenceValue = model;
            serialized.FindProperty("_placed").objectReferenceValue = placed.GetComponent<WorldItem>();
            serialized.FindProperty("_holdPosition").vector3Value = holdPosition;
            serialized.FindProperty("_holdAngles").vector3Value = holdAngles;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return data;
        }

        private static void BuildPlaced(GameObject root, GameObject model, ItemData data, Vector3 size)
        {
            // 見た目のプレハブを中に入れておくと、差し替えた時に手の中と部屋の両方が変わる
            PrefabUtility.InstantiatePrefab(model, root.transform);

            var hit = root.AddComponent<BoxCollider>();
            hit.isTrigger = true;
            hit.size = new Vector3(Mathf.Max(size.x, MinHitSize), Mathf.Max(size.y, MinHitSize), Mathf.Max(size.z, MinHitSize));
            hit.center = new Vector3(0f, hit.size.y / 2f, 0f);
            Assign(root.AddComponent<WorldItem>(), "_data", data);
        }

        // 前に作ったプレハブにも、後から光を付けられるようにする
        private static void AddGlow(ItemData data, Color color)
        {
            string path = AssetDatabase.GetAssetPath(data.Placed);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (root.GetComponent<ItemGlow>() == null)
            {
                Transform old = root.transform.Find(GlowName);
                if (old != null) Object.DestroyImmediate(old.gameObject);

                var glow = root.AddComponent<ItemGlow>();
                Assign(glow, "_light", CreateGlowLight(root));
                var serialized = new SerializedObject(glow);
                serialized.FindProperty("_color").colorValue = color;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static Light CreateGlowLight(GameObject root)
        {
            var child = new GameObject(GlowName);
            child.transform.SetParent(root.transform, false);
            child.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            var light = child.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 0.8f;
            light.renderMode = LightRenderMode.ForcePixel;
            return light;
        }

        private static void SetUpPlayer(GameObject player, Lighter lighter, ItemData lighterData)
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(player);
            foreach (MonoBehaviour component in player.GetComponents<MonoBehaviour>())
            {
                if (component.GetType().Name == OldControlName) Undo.DestroyObjectImmediate(component);
            }

            Transform eyes = lighter.transform.parent;
            Transform hand = eyes.Find(HandName);
            if (hand == null)
            {
                hand = new GameObject(HandName).transform;
                Undo.RegisterCreatedObjectUndo(hand.gameObject, "持ち物を使えるようにする");
                hand.SetParent(eyes, false);
            }
            var held = hand.GetComponent<HeldItem>();
            if (held == null) held = Undo.AddComponent<HeldItem>(hand.gameObject);
            Assign(held, "_lighter", lighter);

            var items = player.GetComponent<PlayerItems>();
            bool isNew = items == null;
            if (isNew) items = Undo.AddComponent<PlayerItems>(player);
            Assign(items, "_eyes", eyes);
            Assign(items, "_lighter", lighter);
            Assign(items, "_hand", held);
            SetUpInteraction(player, eyes);
            if (!isNew) return;

            var serialized = new SerializedObject(items);
            SerializedProperty start = serialized.FindProperty("_startItems");
            start.arraySize = 1;
            start.GetArrayElementAtIndex(0).objectReferenceValue = lighterData;
            serialized.ApplyModifiedProperties();
        }

        /// <summary>Playerに、「使う」キーで物を調べる部品を付ける。</summary>
        internal static void SetUpInteraction(GameObject player, Transform eyes)
        {
            if (player.GetComponent<PlayerDrinking>() == null) Undo.AddComponent<PlayerDrinking>(player);
            var interaction = player.GetComponent<PlayerInteraction>();
            if (interaction == null) interaction = Undo.AddComponent<PlayerInteraction>(player);
            Assign(interaction, "_eyes", eyes);
        }

        private static void PlaceTestItems(Dictionary<ItemKind, ItemData> items)
        {
            GameObject room = GameObject.Find(RoomName);
            if (room == null) return;

            // 一度並べた後は、動かした位置を残す
            if (room.transform.Find(GroupName) != null) return;
            var group = new GameObject(GroupName);
            Undo.RegisterCreatedObjectUndo(group, "持ち物を使えるようにする");
            group.transform.SetParent(room.transform, false);

            // 最初の部屋。机の高さは0.75m
            Put(group, items[ItemKind.FrozenCan], new Vector3(1.1f, 0.75f, 0.5f), 0f);
            Put(group, items[ItemKind.WarmCan], new Vector3(1.4f, 0.75f, 0.6f), 0f);
            Put(group, items[ItemKind.Key], new Vector3(1.75f, 0.75f, 0.5f), 30f);
            Put(group, items[ItemKind.Firewood], new Vector3(-0.9f, 0f, 0.6f), 20f);
            Put(group, items[ItemKind.Firewood], new Vector3(-0.9f, 0f, 1.1f), -10f);
            // 奥の、暖炉がある部屋
            Put(group, items[ItemKind.Part], new Vector3(-1.6f, 0.75f, 12f), 15f);
            Put(group, items[ItemKind.Firewood], new Vector3(1.3f, 0f, 14.6f), 80f);
        }

        private static void Put(GameObject group, ItemData data, Vector3 position, float angle)
        {
            var item = (GameObject)PrefabUtility.InstantiatePrefab(data.Placed.gameObject, group.transform);
            item.transform.localPosition = position;
            item.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        private static GameObject SavePrefab(string name, System.Action<GameObject> build)
        {
            var root = new GameObject(name);
            build(root);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject Part(GameObject parent, string name, PrimitiveType shape, Material material,
            Vector3 center, Vector3 size)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = name;
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = center;
            part.transform.localScale = size;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            // 拾うための当たり判定は、置いた時のプレハブに1つだけ付ける
            Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }

        private static void Lay(GameObject part) => part.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedProperties();
        }

        private static Material LoadOrCreate(string name, Color color, Color glow)
        {
            string path = $"{MaterialFolder}/{name}.mat";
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
