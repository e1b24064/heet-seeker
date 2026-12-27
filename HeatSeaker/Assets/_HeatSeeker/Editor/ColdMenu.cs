using HeatSeeker.Fire;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>開いているシーンのPlayerに、冷えを伝える画面、白い息、手の震えを付ける。</summary>
    public static class ColdMenu
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Cold/";
        private const string BreathName = "Breath";
        // Asset Storeの素材はリポジトリに入れていないので、型ではなく名前で探す
        private const string RetroEffectName = "PSXPostProcessEffect";

        [MenuItem("HeatSeeker/冷えの表現を付ける")]
        private static void Place()
        {
            var temperature = Object.FindObjectOfType<PlayerTemperature>();
            var hand = Object.FindObjectOfType<HeldItem>();
            var lighter = Object.FindObjectOfType<Lighter>();
            Camera view = temperature == null ? null : temperature.GetComponentInChildren<Camera>();
            if (view == null || hand == null || lighter == null)
            {
                Debug.LogError("シーンに、カメラと手とライターの付いたPlayerがない");
                return;
            }

            GameObject player = temperature.gameObject;
            var chill = GetOrAdd<PlayerChill>(player);
            SetUpVision(view.gameObject, chill);
            Assign(GetOrAdd<HandTremble>(hand.gameObject), "_chill", chill);
            SetUpBreath(view.transform, player, chill, lighter);

            EditorSceneManager.MarkSceneDirty(player.scene);
            Selection.activeGameObject = player;
            Debug.Log("冷えの表現を付けた。PlayerTemperatureのDebug Speedを上げると、早く冷えて確かめられる");
        }

        private static void SetUpVision(GameObject view, PlayerChill chill)
        {
            var vision = GetOrAdd<ColdVision>(view);
            Assign(vision, "_chill", chill);
            Assign(vision, "_shader", Shader.Find("HeatSeeker/Cold Vision"));
            // 値をそのまま計算に使うので、色として扱わせない
            Assign(vision, "_frost", LoadTexture("Frost.png", isColor: false));
            MoveAboveRetroEffect(view, vision);
        }

        // 画面の効果は、上に付いている物から順にかかる
        private static void MoveAboveRetroEffect(GameObject view, ColdVision vision)
        {
            while (IndexOf(view, component => component == vision)
                > IndexOf(view, component => component != null && component.GetType().Name == RetroEffectName))
            {
                if (!ComponentUtility.MoveComponentUp(vision)) return;
            }
        }

        // 見つからない時は一番下とみなし、動かさない
        private static int IndexOf(GameObject target, System.Predicate<Component> isMatch)
        {
            int index = System.Array.FindIndex(target.GetComponents<Component>(), isMatch);
            return index < 0 ? int.MaxValue : index;
        }

        private static void SetUpBreath(Transform view, GameObject player, PlayerChill chill, Lighter lighter)
        {
            Transform old = view.Find(BreathName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            var breath = new GameObject(BreathName);
            Undo.RegisterCreatedObjectUndo(breath, "冷えの表現を付ける");
            breath.transform.SetParent(view, false);
            // 口元。画面の下から、少し上へ流れて見える
            breath.transform.localPosition = new Vector3(0f, -0.2f, 0.3f);
            breath.transform.localRotation = Quaternion.Euler(-14f, 0f, 0f);

            SetUpParticles(breath.AddComponent<ParticleSystem>());
            breath.GetComponent<ParticleSystemRenderer>().sharedMaterial = LoadOrCreateBreath();

            var component = breath.AddComponent<ColdBreath>();
            Assign(component, "_chill", chill);
            Assign(component, "_movement", player.GetComponent<PlayerMovement>());
            Assign(component, "_capture", player.GetComponent<PlayerCapture>());
            Assign(component, "_lighter", lighter);
        }

        private static void SetUpParticles(ParticleSystem particles)
        {
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = -0.012f;
            main.maxParticles = 100;
            // 歩くと、吐いた息が後ろに残る
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 9f;
            shape.radius = 0.02f;

            // 広がりながら、薄くなって消える
            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.5f, 1f, 2.6f));

            var fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            color.color = fade;
        }

        private static Material LoadOrCreateBreath()
        {
            const string Path = ArtFolder + "M_Breath.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(Path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Breath")) { mainTexture = LoadTexture("BreathPuff.png", isColor: true) };
            AssetDatabase.CreateAsset(material, Path);
            return material;
        }

        private static Texture2D LoadTexture(string file, bool isColor)
        {
            string path = ArtFolder + file;
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = isColor;
            importer.alphaIsTransparency = isColor;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : Undo.AddComponent<T>(target);
        }

        private static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
