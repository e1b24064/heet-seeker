using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>壊れたシャッターや割れた窓から、部屋の中へ吹き込む雪を作る。</summary>
    internal static class ShutterModel
    {
        private const string SnowMaterialPath = "Assets/_HeatSeeker/Art/Rooms/M_TempSnowParticle.mat";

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
