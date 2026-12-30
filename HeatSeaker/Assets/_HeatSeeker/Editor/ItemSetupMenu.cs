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
    /// アイテムのデータを作り、Playerに持ち物を付けて、確認用の部屋に並べる。
    /// すでにあるデータは作り直さず、見た目だけを新しくするので、調整した値は消えない。
    /// </summary>
    public static class ItemSetupMenu
    {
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

            Dictionary<ItemKind, ItemData> items = EnsureItems();
            SetUpPlayer(movement.gameObject, lighter, items[ItemKind.Lighter]);
            PlaceTestItems(items);
            EditorSceneManager.MarkSceneDirty(movement.gameObject.scene);
            Selection.activeGameObject = movement.gameObject;
        }

        /// <summary>アイテムのプレハブとデータと名前を、足りない分だけ作る。</summary>
        internal static Dictionary<ItemKind, ItemData> EnsureItems()
        {
            RenamePartToBattery();
            if (!AssetDatabase.IsValidFolder(DataFolder)) AssetDatabase.CreateFolder("Assets/_HeatSeeker/Data", "Items");
            Dictionary<ItemKind, ItemData> items = CreateItems();
            // 前に作ったプレハブも、見た目だけを新しくする
            foreach (ItemData item in items.Values) Dress(item);
            SetHeated(items[ItemKind.FrozenCan], items[ItemKind.WarmCan]);
            // 温かい物ほど赤く、冷たい物は青い
            AddGlow(items[ItemKind.Lighter], new Color(1f, 0.55f, 0.15f));
            AddGlow(items[ItemKind.Firewood], new Color(1f, 0.38f, 0.1f));
            AddGlow(items[ItemKind.WarmCan], new Color(1f, 0.16f, 0.1f));
            AddGlow(items[ItemKind.HandWarmer], new Color(1f, 0.3f, 0.12f));
            // 暖かく感じるだけで、体は冷える。赤と青の間の色にする
            AddGlow(items[ItemKind.Brandy], new Color(0.7f, 0.3f, 1f));
            AddGlow(items[ItemKind.FrozenCan], new Color(0.25f, 0.65f, 1f));
            AddGlow(items[ItemKind.Key], new Color(1f, 0.85f, 0.25f));
            // 部品は4つとも同じ緑にして、除雪車に使う物だと分かるようにする
            var part = new Color(0.3f, 1f, 0.45f);
            AddGlow(items[ItemKind.Battery], part);
            AddGlow(items[ItemKind.GlowPlug], part);
            AddGlow(items[ItemKind.Antifreeze], part);
            AddGlow(items[ItemKind.DriveBelt], part);
            AssetDatabase.SaveAssets();

            // 増えた文章を、画面に出す文章の一覧に足す
            HudMenu.LoadOrCreateTexts();
            return items;
        }

        // 前は部品が1種類だけだった。置いてある物とのつながりを残すため、作り直さずに名前を変える
        private static void RenamePartToBattery()
        {
            Rename($"{DataFolder}/Part.asset", "Battery");
            Rename($"{PrefabFolder}/Part_Model.prefab", "Battery_Model");
            Rename($"{PrefabFolder}/Part_Placed.prefab", "Battery_Placed");
        }

        private static void Rename(string path, string newName)
        {
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null) AssetDatabase.RenameAsset(path, newName);
        }

        private static Dictionary<ItemKind, ItemData> CreateItems()
        {
            var items = new Dictionary<ItemKind, ItemData>();
            // 大きさと位置の単位はm。持つ位置、持つ角度、拾う時の大きさの順
            items[ItemKind.Lighter] = Create(ItemKind.Lighter, new Vector3(0.13f, -0.17f, 0.36f), new Vector3(0f, -20f, 6f), new Vector3(0.06f, 0.07f, 0.02f));
            items[ItemKind.Firewood] = Create(ItemKind.Firewood, new Vector3(0.2f, -0.27f, 0.5f), new Vector3(-20f, 55f, 12f), new Vector3(0.36f, 0.09f, 0.09f));
            items[ItemKind.Key] = Create(ItemKind.Key, new Vector3(0.15f, -0.15f, 0.36f), new Vector3(-75f, 0f, 15f), new Vector3(0.04f, 0.01f, 0.15f));
            items[ItemKind.Battery] = Create(ItemKind.Battery, new Vector3(0.2f, -0.34f, 0.55f), new Vector3(8f, -25f, 0f), new Vector3(0.23f, 0.18f, 0.15f));
            items[ItemKind.GlowPlug] = Create(ItemKind.GlowPlug, new Vector3(0.14f, -0.15f, 0.36f), new Vector3(-65f, 0f, 15f), new Vector3(0.03f, 0.025f, 0.15f));
            items[ItemKind.Antifreeze] = Create(ItemKind.Antifreeze, new Vector3(0.2f, -0.33f, 0.5f), new Vector3(0f, -20f, 0f), new Vector3(0.17f, 0.28f, 0.11f));
            items[ItemKind.DriveBelt] = Create(ItemKind.DriveBelt, new Vector3(0.18f, -0.19f, 0.5f), new Vector3(-70f, 0f, 0f), new Vector3(0.24f, 0.03f, 0.24f));
            foreach (ItemKind can in new[] { ItemKind.FrozenCan, ItemKind.WarmCan })
                items[can] = Create(can, new Vector3(0.16f, -0.21f, 0.4f), new Vector3(6f, 0f, 8f), new Vector3(0.054f, 0.106f, 0.054f));
            items[ItemKind.HandWarmer] = Create(ItemKind.HandWarmer, new Vector3(0.15f, -0.15f, 0.36f), new Vector3(-68f, -12f, 6f), HandWarmerModel.Size);
            items[ItemKind.Brandy] = Create(ItemKind.Brandy, new Vector3(0.15f, -0.23f, 0.4f), new Vector3(6f, -14f, 8f), BrandyModel.Size);
            return items;
        }

        private static void Dress(ItemData item)
        {
            string path = AssetDatabase.GetAssetPath(item.Model);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            ItemModels.Dress(root, item.Kind);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // 温めると何に変わるかを、前に作ったデータにも書き足す
        private static void SetHeated(ItemData from, ItemData to)
        {
            if (from.Heated == null) Assign(from, "_heated", to);
        }

        // 見た目 → データ → 置いた時のプレハブ、の順に作る。後の2つは互いを指すので、最後につなぐ
        private static ItemData Create(ItemKind kind, Vector3 holdPosition, Vector3 holdAngles, Vector3 size)
        {
            string dataPath = $"{DataFolder}/{kind}.asset";
            var data = AssetDatabase.LoadAssetAtPath<ItemData>(dataPath);
            if (data != null) return data;

            GameObject model = SavePrefab($"{kind}_Model", root => ItemModels.Dress(root, kind));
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
                AddGlow(root, color);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        internal static void AddGlow(GameObject root, Color color)
        {
            var glow = root.AddComponent<ItemGlow>();
            Assign(glow, "_light", CreateGlowLight(root));
            var serialized = new SerializedObject(glow);
            serialized.FindProperty("_color").colorValue = color;
            serialized.ApplyModifiedPropertiesWithoutUndo();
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
            Put(group, items[ItemKind.Battery], new Vector3(-1.6f, 0.75f, 12f), 15f);
            Put(group, items[ItemKind.Firewood], new Vector3(1.3f, 0f, 14.6f), 80f);
        }

        internal static void Put(GameObject group, ItemData data, Vector3 position, float angle)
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

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedProperties();
        }
    }
}
