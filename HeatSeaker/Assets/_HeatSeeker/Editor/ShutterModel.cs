using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 下が破れて、吹雪が吹き込む仮のシャッター。後ろの壁に穴は開けず、真っ暗な板で外の夜に見せる。
    /// 原点は壁の中心の床の高さで、前（青い矢印）が部屋の内側を向く。
    /// </summary>
    internal static class ShutterModel
    {
        private const float Width = 3f;
        private const float SlatHeight = 0.28f;
        private const string SnowMaterialPath = "Assets/_HeatSeeker/Art/Rooms/M_TempSnowParticle.mat";

        public static GameObject Build()
        {
            Material metal = DoorMenu.LoadOrCreate("M_TempBlade", new Color(0.4f, 0.4f, 0.38f));
            Material night = DoorMenu.LoadOrCreate("M_TempNight", new Color(0.008f, 0.01f, 0.018f));
            Material snow = DoorMenu.LoadOrCreate("M_TempSnow", new Color(0.62f, 0.68f, 0.75f));

            var root = new GameObject("BrokenShutter");
            Transform body = root.transform;
            Box(body, night, 0f, 1.2f, 0.056f, Width, 2.4f, 0.01f, 0f);
            Box(body, metal, -1.56f, 1.25f, 0.1f, 0.12f, 2.5f, 0.1f, 0f);
            Box(body, metal, 1.56f, 1.25f, 0.1f, 0.12f, 2.5f, 0.1f, 0f);
            Box(body, metal, 0f, 2.56f, 0.16f, 3.24f, 0.3f, 0.22f, 0f);

            // 上の5枚は残り、その下はちぎれて傾いている
            for (int i = 0; i < 5; i++) Box(body, metal, 0f, 2.26f - i * SlatHeight, 0.09f, Width, SlatHeight - 0.03f, 0.03f, 0f);
            Box(body, metal, -0.85f, 0.83f, 0.12f, 1.3f, 0.25f, 0.03f, -7f);
            Box(body, metal, 1.05f, 0.8f, 0.14f, 0.9f, 0.25f, 0.03f, 14f);
            Box(body, metal, -1.2f, 0.52f, 0.15f, 0.6f, 0.25f, 0.03f, -18f);

            Box(body, snow, 0f, 0.03f, 0.62f, 3f, 0.06f, 1.1f, 0f);
            Box(body, snow, -0.2f, 0.1f, 0.4f, 2.3f, 0.12f, 0.6f, 0f);
            Box(body, snow, 0.3f, 0.2f, 0.24f, 1.3f, 0.16f, 0.32f, 0f);

            AddBlowingSnow(body, new Vector3(0.1f, 0.5f, 0.15f), new Vector3(2.4f, 0.8f, 0.05f), 200f, 3.5f);
            return root;
        }

        private static void Box(Transform parent, Material material, float x, float y, float z,
            float width, float height, float depth, float angle)
        {
            GameObject box = DoorMenu.Decorate(parent, "Part", material, new Vector3(x, y, z), new Vector3(width, height, depth));
            box.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        /// <summary>破れた所から、部屋の奥へ吹き込む雪。</summary>
        /// <param name="size">吹き込む所の大きさ（m）</param>
        /// <param name="perSecond">1秒に出る粒の数</param>
        internal static void AddBlowingSnow(Transform parent, Vector3 position, Vector3 size, float perSecond, float speed)
        {
            var snow = new GameObject("BlowingSnow");
            snow.transform.SetParent(parent, false);
            snow.transform.localPosition = position;
            var particles = snow.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = 1.8f;
            main.startSpeed = speed;
            main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.03f);
            main.gravityModifier = 0.06f;
            main.maxParticles = 500;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.prewarm = true;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = perSecond;

            // 箱の形なら、前へまっすぐ飛ぶ
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = size;
            shape.randomDirectionAmount = 0.12f;

            ParticleSystem.NoiseModule noise = particles.noise;
            noise.enabled = true;
            noise.strength = 0.7f;
            noise.frequency = 0.6f;

            snow.GetComponent<ParticleSystemRenderer>().sharedMaterial = LoadOrCreateSnow();
        }

        // 暗闇でもうっすら見えるように、光を受けない色にする
        private static Material LoadOrCreateSnow()
        {
            var material = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(SnowMaterialPath);
            if (material != null) return material;

            material = new Material(Shader.Find("Particles/Standard Unlit")) { color = new Color(0.2f, 0.23f, 0.28f) };
            UnityEditor.AssetDatabase.CreateAsset(material, SnowMaterialPath);
            return material;
        }
    }
}
