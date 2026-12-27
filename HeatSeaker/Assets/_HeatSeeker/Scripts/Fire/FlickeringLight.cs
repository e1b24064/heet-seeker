using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>
    /// 火の揺らぎ。明るさをなめらかに揺らす。ライターと暖炉で使い回す。
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class FlickeringLight : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f), Tooltip("揺らぎの大きさ。0.15なら、元の明るさの±15%")]
        private float _amount = 0.15f;
        [SerializeField, Min(0f), Tooltip("揺らぎの速さ")]
        private float _speed = 6f;

        private Light _light;
        private float _baseIntensity;
        private float _seed;

        /// <summary>火の強さ。1が元の明るさ。火が弱まる時に小さくする。</summary>
        public float Strength { get; set; } = 1f;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _baseIntensity = _light.intensity;
            // 火が2つ以上あっても、同じ動きにならないようにする
            _seed = Random.value * 100f;
        }

        private void Update()
        {
            // 乱数をそのまま使うとチカチカするので、なめらかにつながるノイズを使う
            float noise = Mathf.PerlinNoise(_seed, Time.time * _speed) * 2f - 1f;
            _light.intensity = _baseIntensity * Strength * (1f + noise * _amount);
        }
    }
}
