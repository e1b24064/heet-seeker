using System.Linq;
using HeatSeeker.Intro;
using UnityEditor;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>導入の車と、車の中の明かり、ワイパー、たばこを置く。</summary>
    internal static class IntroCar
    {
        private const string CarFolder = "Assets/ThirdParty/Fab/retro-car-with-interior-psx-asset-free/";
        private const string LighterPath = "Assets/_HeatSeeker/Prefabs/Items/Lighter_Model.prefab";
        private const string BreathPath = "Assets/_HeatSeeker/Art/Cold/M_Breath.mat";

        // このモデルの、本来の長さと真ん中（m）。取り込みの設定が違っても、同じ大きさと場所に直す
        private const float CarLength = 4.73f;
        private static readonly Vector3 CarCenter = new Vector3(-0.08f, 0.032f, -0.376f);

        /// <summary>車の外側と内側を置く。原点は車体の真ん中のあたりで、zが前。</summary>
        public static GameObject Build(Transform body)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CarFolder + "source/Car.fbx");
            if (prefab == null)
            {
                Debug.LogError($"車のモデルがない：{CarFolder}source/Car.fbx");
                return null;
            }

            var car = (GameObject)PrefabUtility.InstantiatePrefab(prefab, body);
            // ハンドルを取り出して、別に回せるようにする
            PrefabUtility.UnpackPrefabInstance(car, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Fit(body, car);
            SetMaterials(car);
            return car;
        }

        private static void Fit(Transform body, GameObject car)
        {
            Transform model = car.transform;
            Bounds bounds = BoundsOf(car);
            if (bounds.size.x > bounds.size.z) model.Rotate(0f, 90f, 0f, Space.World);
            model.localScale *= CarLength / Mathf.Max(bounds.size.x, bounds.size.z);

            Transform hood = model.GetComponentsInChildren<Transform>().FirstOrDefault(part => part.name == "car_hood");
            if (hood != null && hood.GetComponent<Renderer>().bounds.center.z < BoundsOf(car).center.z) model.Rotate(0f, 180f, 0f, Space.World);
            model.position += body.TransformPoint(CarCenter) - BoundsOf(car).center;
        }

        private static Bounds BoundsOf(GameObject target)
        {
            Renderer[] parts = target.GetComponentsInChildren<Renderer>();
            Bounds bounds = parts[0].bounds;
            foreach (Renderer part in parts) bounds.Encapsulate(part.bounds);
            return bounds;
        }

        private static void SetMaterials(GameObject car)
        {
            Material paint = IntroRoad.LoadOrCreate("M_IntroCar", "HeatSeeker/Retro Lit");
            paint.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(CarFolder + "textures/Black Car Texture.png");
            paint.SetFloat("_TextureWarp", 0f);
            // 前と後ろのライトの所だけが光る絵
            paint.SetTexture("_EmissiveTex", AssetDatabase.LoadAssetAtPath<Texture2D>(CarFolder + "textures/Emissive Texture.png"));
            paint.SetColor("_EmissionColor", new Color(1f, 0.95f, 0.9f, 1f));
            EditorUtility.SetDirty(paint);
            Material glass = IntroRoad.LoadOrCreate("M_CarGlass", "HeatSeeker/Car Glass");

            foreach (Renderer part in car.GetComponentsInChildren<Renderer>())
                part.sharedMaterials = part.sharedMaterials
                    .Select(material => material != null && material.name.Contains("window") ? glass : paint).ToArray();
        }

        public static void AddWipers(Transform body)
        {
            Material rubber = DoorMenu.LoadOrCreate("M_TempRubber", new Color(0.03f, 0.03f, 0.035f));
            foreach (float x in new[] { -0.6f, 0.03f })
            {
                Transform pivot = new GameObject("Wiper").transform;
                pivot.SetParent(body, false);
                pivot.localPosition = new Vector3(x, 0.225f, 0.61f);
                // ガラスの傾きに沿わせる。x軸が助手席の方、yがガラスの上の方
                pivot.localRotation = Quaternion.Euler(-43f, 0f, 0f);
                GameObject arm = DoorMenu.Decorate(pivot, "Arm", rubber, new Vector3(0.31f, 0.012f, 0f), new Vector3(0.62f, 0.02f, 0.012f));
                arm.transform.localRotation = Quaternion.Euler(0f, 0f, 2f);
                pivot.gameObject.AddComponent<Wiper>();
            }
        }

        public static void AddLights(Transform body)
        {
            // 計器とラジオの明かり。運転する人の顔を、下からぼんやり照らす
            AddLight(body, "GaugeLight", new Vector3(-0.47f, 0.17f, 0.2f), new Color(1f, 0.62f, 0.3f), 1.15f, 0.8f);
            AddLight(body, "RadioLight", new Vector3(-0.1f, 0.12f, 0.12f), new Color(0.45f, 0.8f, 0.4f), 0.75f, 0.35f);
            // 雪に当たって返ってくる、ライトの明かり
            AddLight(body, "SnowGlow", new Vector3(-0.1f, 0.62f, 1.1f), new Color(0.62f, 0.7f, 0.95f), 2.1f, 0.5f);
        }

        internal static Light AddLight(Transform parent, string name, Vector3 position, Color color, float range, float intensity)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = position;
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;
            return light;
        }

        /// <summary>目の前の、くわえたたばことライター。</summary>
        public static Cigarette AddCigarette(Transform eye)
        {
            Transform root = new GameObject("Cigarette").transform;
            root.SetParent(eye, false);
            Material paper = DoorMenu.LoadOrCreate("M_TempPaper", new Color(0.75f, 0.72f, 0.64f));

            Transform stick = new GameObject("Stick").transform;
            stick.SetParent(root, false);
            stick.localPosition = new Vector3(0.022f, -0.08f, 0.12f);
            stick.localRotation = Quaternion.Euler(4f, 12f, 0f);
            DoorMenu.Decorate(stick, "Paper", paper, new Vector3(0f, 0f, 0.035f), new Vector3(0.0075f, 0.0075f, 0.07f));
            GameObject ember = DoorMenu.Decorate(stick, "Ember", IntroRoad.LoadOrCreate("M_Ember", "Unlit/Color"),
                new Vector3(0f, 0f, 0.0725f), new Vector3(0.008f, 0.008f, 0.006f));

            Transform lighter = new GameObject("Lighter").transform;
            lighter.SetParent(root, false);
            lighter.localPosition = new Vector3(0.05f, -0.18f, 0.25f);
            lighter.localRotation = Quaternion.Euler(0f, 200f, 0f);
            GameObject flame = null;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LighterPath);
            if (prefab != null)
            {
                var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, lighter);
                // 館で使う時の、火の点き方に合わせるスクリプトはいらない
                foreach (MonoBehaviour script in model.GetComponentsInChildren<MonoBehaviour>()) script.enabled = false;
                Transform found = model.transform.Find("Flame");
                if (found != null) flame = found.gameObject;
            }
            if (flame == null)
            {
                flame = new GameObject("Flame");
                flame.transform.SetParent(lighter, false);
            }
            Light light = AddLight(lighter, "FlameLight", new Vector3(0f, 0.09f, 0f), new Color(1f, 0.62f, 0.28f), 1.5f, 1.3f);

            var cigarette = root.gameObject.AddComponent<Cigarette>();
            UiParts.Assign(cigarette, "_stick", stick);
            UiParts.Assign(cigarette, "_ember", ember.GetComponent<Renderer>());
            UiParts.Assign(cigarette, "_lighter", lighter);
            UiParts.Assign(cigarette, "_flame", flame);
            UiParts.Assign(cigarette, "_light", light);
            UiParts.Assign(cigarette, "_smoke", AddSmoke(root));
            return cigarette;
        }

        private static ParticleSystem AddSmoke(Transform root)
        {
            var smoke = new GameObject("Smoke");
            smoke.transform.SetParent(root, false);
            smoke.transform.localPosition = new Vector3(0f, -0.13f, 0.18f);
            smoke.transform.localRotation = Quaternion.Euler(-24f, 0f, 0f);
            var particles = smoke.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new Color(0.3f, 0.32f, 0.36f, 0.16f);
            main.gravityModifier = -0.01f;
            main.maxParticles = 80;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 14f;
            shape.radius = 0.01f;

            // 広がりながら、薄くなって消える
            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.5f, 1f, 3.2f));
            var fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            color.color = fade;

            smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(BreathPath);
            return particles;
        }
    }
}
