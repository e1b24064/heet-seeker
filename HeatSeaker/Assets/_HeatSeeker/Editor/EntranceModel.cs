using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>玄関ホールに置く、入ってきた扉と、壊れた懐中電灯と、電気のスイッチのプレハブの中身。</summary>
    internal static class EntranceModel
    {
        // 配れない素材なので、リポジトリには入れていない。ない時は、箱で代わりを作る
        private const string FlashlightPath = "Assets/ThirdParty/AssetStore/Flashlight/Model/Flashlight.prefab";
        private const string SkinPath = "Assets/_HeatSeeker/Art/Rooms/M_Flashlight.mat";
        private const float FlashlightLength = 0.24f;
        private const string RoomFolder = "Assets/_HeatSeeker/Art/Rooms/";
        // 外から見た扉と、縦と横の比をそろえる
        private const float DoorWidth = 2.24f;
        private const float DoorHeight = 2.56f;

        /// <summary>入ってきた両開きの扉の内側。原点は壁の表面の床の高さで、前（青い矢印）が部屋の内側を向く。</summary>
        public static GameObject BuildFrontDoor()
        {
            var root = new GameObject("FrontDoor");
            var hit = root.AddComponent<BoxCollider>();
            hit.center = new Vector3(0f, DoorHeight / 2f, 0.06f);
            hit.size = new Vector3(DoorWidth, DoorHeight, 0.12f);

            // 外から見た扉と同じ絵を貼る
            Material door = LoadOrCreate("M_FrontDoor", ExteriorSurface.Door);
            var leaves = new List<Object>();
            // 部屋の中から見て左の扉は、+xの側にある
            foreach (int side in new[] { 1, -1 })
            {
                Mesh mesh = SnowcatMenu.SaveMeshAt($"{RoomFolder}FrontDoor{(side > 0 ? "Left" : "Right")}.asset", BuildLeaf(side));
                leaves.Add(SnowcatMenu.AddPart(root.transform, "Leaf", mesh, door).transform);
            }

            Material frame = LoadOrCreate("M_FrontDoorFrame", ExteriorSurface.Timber);
            const float Thick = 0.15f;
            foreach (int side in new[] { 1, -1 })
                DoorMenu.Decorate(root.transform, "Frame", frame, new Vector3(side * (DoorWidth + Thick) / 2f, DoorHeight / 2f, 0.07f), new Vector3(Thick, DoorHeight, 0.14f));
            DoorMenu.Decorate(root.transform, "Lintel", frame, new Vector3(0f, DoorHeight + Thick / 2f, 0.08f), new Vector3(DoorWidth + Thick * 2f, Thick, 0.16f));

            // 入った時に、一緒に吹き込んだ雪
            SnowcatMenu.AddPart(root.transform, "Snow", SnowcatMenu.SaveMeshAt(RoomFolder + "FrontDoorSnow.asset", BuildBlownSnow()), LoadOrCreate("M_FrontDoorSnow", ExteriorSurface.Snow));

            SnowcatMenu.AssignList(root.AddComponent<EntranceDoor>(), "_leaves", leaves);
            return root;
        }

        internal static AtlasMesh BuildLeaf(int side)
        {
            var mesh = new AtlasMesh();
            // 2枚の間に、わずかな隙間を空ける
            mesh.Box(new Vector3(side * DoorWidth / 4f, DoorHeight / 2f, 0.05f), new Vector3(DoorWidth / 2f - 0.008f, DoorHeight, 0.05f), new Rect(side > 0 ? 0f : 0.5f, 0f, 0.5f, 1f));
            return mesh;
        }

        // 扉の下から部屋の中へ、薄く広がる。左右の端は、なくなっていく
        internal static AtlasMesh BuildBlownSnow()
        {
            const int Steps = 9;
            var random = new System.Random(12);
            var mesh = new AtlasMesh();
            var ridge = new Vector3[Steps + 1];
            var edge = new Vector3[Steps + 1];
            for (int i = 0; i <= Steps; i++)
            {
                float across = i / (float)Steps;
                float middle = Mathf.Sin(across * Mathf.PI);
                float x = Mathf.Lerp(1.05f, -1.05f, across);
                ridge[i] = new Vector3(x, 0.02f + middle * Mathf.Lerp(0.04f, 0.09f, (float)random.NextDouble()), 0.07f);
                edge[i] = new Vector3(x * 1.05f, 0.003f, 0.12f + middle * Mathf.Lerp(0.3f, 0.75f, (float)random.NextDouble()));
            }
            for (int i = 0; i < Steps; i++)
                mesh.Quad(edge[i], edge[i + 1], ridge[i + 1], ridge[i], new Rect(i / (float)Steps, 0f, 1f / Steps, 0.4f));
            return mesh;
        }

        private static Material LoadOrCreate(string name, ExteriorSurface surface)
        {
            string path = $"{RoomFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit")) { mainTexture = MansionExteriorMenu.LoadTexture(surface) };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        /// <summary>原点は床の高さ。レンズの側が+xを向く。</summary>
        public static GameObject BuildFlashlight()
        {
            var root = new GameObject("BrokenFlashlight");
            var hit = root.AddComponent<BoxCollider>();
            // 歩く時に引っかからず、小さくても照準が合いやすい大きさ
            hit.isTrigger = true;
            hit.center = new Vector3(0f, 0.08f, 0f);
            hit.size = new Vector3(0.4f, 0.18f, 0.3f);

            Transform body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FlashlightPath);
            if (prefab != null) AddModel(body, prefab);
            else
            {
                Debug.LogWarning($"懐中電灯のモデルがないので、箱で代わりを作る：{FlashlightPath}");
                AddBoxes(body);
            }
            AddDebris(root.transform);

            UiParts.Assign(root.AddComponent<BrokenFlashlight>(), "_body", body);
            return root;
        }

        private static void AddModel(Transform body, GameObject prefab)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, body);
            model.transform.localPosition = Vector3.zero;
            foreach (Light light in model.GetComponentsInChildren<Light>(true)) light.enabled = false;
            foreach (Collider part in model.GetComponentsInChildren<Collider>(true)) part.enabled = false;
            foreach (MonoBehaviour script in model.GetComponentsInChildren<MonoBehaviour>(true))
                if (script != null) script.enabled = false;

            Renderer[] parts = model.GetComponentsInChildren<Renderer>();
            if (parts.Length == 0) return;
            Renderer lens = parts.FirstOrDefault(IsGlass);
            LayDown(model.transform, parts, lens);
            Paint(parts);
            // レンズは割れて、床に散っている
            if (lens != null && parts.Length > 1) lens.enabled = false;
        }

        private static bool IsGlass(Renderer part) =>
            part.sharedMaterials.Length > 0 && part.sharedMaterials.All(material => material != null && material.name.Contains("Lens"));

        // どの向きと大きさで作られていても、長い方を横にして、床に寝かせる
        private static void LayDown(Transform model, Renderer[] parts, Renderer lens)
        {
            Vector3 size = BoundsOf(parts).size;
            if (size.y >= size.x && size.y >= size.z) model.Rotate(0f, 0f, 90f, Space.World);
            else if (size.z >= size.x) model.Rotate(0f, 90f, 0f, Space.World);
            if (lens != null && lens.bounds.center.x < BoundsOf(parts).center.x) model.Rotate(0f, 180f, 0f, Space.World);

            model.localScale *= FlashlightLength / BoundsOf(parts).size.x;
            Bounds bounds = BoundsOf(parts);
            model.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }

        private static Bounds BoundsOf(Renderer[] parts)
        {
            Bounds bounds = parts[0].bounds;
            foreach (Renderer part in parts) bounds.Encapsulate(part.bounds);
            return bounds;
        }

        private static void Paint(Renderer[] parts)
        {
            Material steel = DoorMenu.LoadOrCreate("M_TempFlashlightMetal", new Color(0.3f, 0.3f, 0.32f));
            foreach (Renderer part in parts)
                part.sharedMaterials = part.sharedMaterials.Select(material =>
                    material != null && material.mainTexture != null ? LoadSkin(material.mainTexture) : steel).ToArray();
        }

        private static Material LoadSkin(Texture texture)
        {
            var skin = AssetDatabase.LoadAssetAtPath<Material>(SkinPath);
            if (skin != null) return skin;

            skin = new Material(Shader.Find("HeatSeeker/Retro Lit")) { mainTexture = texture };
            AssetDatabase.CreateAsset(skin, SkinPath);
            return skin;
        }

        private static void AddBoxes(Transform body)
        {
            Material metal = DoorMenu.LoadOrCreate("M_TempFlashlightMetal", new Color(0.3f, 0.3f, 0.32f));
            DoorMenu.Decorate(body, "Grip", metal, new Vector3(-0.03f, 0.02f, 0f), new Vector3(0.16f, 0.036f, 0.036f));
            DoorMenu.Decorate(body, "Head", metal, new Vector3(0.085f, 0.028f, 0f), new Vector3(0.07f, 0.056f, 0.056f));
        }

        // レンズの前に散った破片と、転がり出た電池。x、z、向き、大きさ
        private static void AddDebris(Transform root)
        {
            Material glass = DoorMenu.LoadOrCreate("M_TempShard", new Color(0.3f, 0.38f, 0.42f));
            Vector4[] shards =
            {
                new Vector4(0.15f, 0.02f, 20f, 0.035f), new Vector4(0.18f, -0.05f, 65f, 0.026f), new Vector4(0.21f, 0.06f, 110f, 0.03f),
                new Vector4(0.25f, 0f, 40f, 0.022f), new Vector4(0.13f, 0.09f, 80f, 0.02f), new Vector4(0.29f, -0.07f, 15f, 0.024f),
                new Vector4(0.3f, 0.09f, 130f, 0.018f),
            };
            foreach (Vector4 shard in shards)
            {
                GameObject piece = DoorMenu.Decorate(root, "Shard", glass, new Vector3(shard.x, 0.006f, shard.y),
                    new Vector3(shard.w, 0.004f, shard.w * 0.55f));
                piece.transform.localRotation = Quaternion.Euler(7f, shard.z, 5f);
            }

            Material metal = DoorMenu.LoadOrCreate("M_TempBatteryMetal", new Color(0.5f, 0.36f, 0.14f));
            Material label = DoorMenu.LoadOrCreate("M_TempBatteryLabel", new Color(0.09f, 0.09f, 0.1f));
            AddBattery(root, label, metal, new Vector3(-0.2f, 0.016f, 0.1f), 35f);
            AddBattery(root, label, metal, new Vector3(-0.27f, 0.016f, -0.04f), 100f);
        }

        private static void AddBattery(Transform root, Material label, Material metal, Vector3 position, float angle)
        {
            Transform battery = new GameObject("Battery").transform;
            battery.SetParent(root, false);
            battery.localPosition = position;
            battery.localRotation = Quaternion.Euler(0f, angle, 0f);
            DoorMenu.Decorate(battery, "Label", label, Vector3.zero, new Vector3(0.042f, 0.032f, 0.032f));
            DoorMenu.Decorate(battery, "Top", metal, new Vector3(0.028f, 0f, 0f), new Vector3(0.016f, 0.03f, 0.03f));
            DoorMenu.Decorate(battery, "Pole", metal, new Vector3(0.039f, 0f, 0f), new Vector3(0.006f, 0.012f, 0.012f));
        }

        /// <summary>原点は壁の表面。前（青い矢印）が部屋の内側を向く。</summary>
        public static GameObject BuildSwitch()
        {
            Material plate = DoorMenu.LoadOrCreate("M_TempSwitchPlate", new Color(0.5f, 0.46f, 0.36f));
            Material dark = DoorMenu.LoadOrCreate("M_TempSwitchLever", new Color(0.14f, 0.12f, 0.1f));

            var root = new GameObject("LightSwitch");
            var hit = root.AddComponent<BoxCollider>();
            hit.isTrigger = true;
            hit.center = new Vector3(0f, 0f, 0.03f);
            hit.size = new Vector3(0.2f, 0.24f, 0.08f);

            DoorMenu.Decorate(root.transform, "Plate", plate, new Vector3(0f, 0f, 0.006f), new Vector3(0.085f, 0.13f, 0.012f));
            DoorMenu.Decorate(root.transform, "Slot", dark, new Vector3(0f, 0f, 0.013f), new Vector3(0.022f, 0.045f, 0.004f));
            Transform lever = new GameObject("Lever").transform;
            lever.SetParent(root.transform, false);
            lever.localPosition = new Vector3(0f, 0f, 0.012f);
            DoorMenu.Decorate(lever, "Handle", plate, new Vector3(0f, 0f, 0.016f), new Vector3(0.014f, 0.016f, 0.032f));

            UiParts.Assign(root.AddComponent<LightSwitch>(), "_lever", lever);
            return root;
        }
    }
}
