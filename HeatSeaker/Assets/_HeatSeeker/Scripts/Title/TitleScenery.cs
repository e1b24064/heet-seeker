using UnityEngine;

namespace HeatSeeker.Title
{
    /// <summary>
    /// タイトルの背景の動き。吹雪が強くなったり弱くなったりして、館が白い中から見え隠れする。
    /// カメラは、風に押されているように少しだけ揺れる。
    /// 景色の明るさは、設定のBrightnessを変えても白いまま保つように、シーンの設定に入れてある。
    /// </summary>
    public sealed class TitleScenery : MonoBehaviour
    {
        [SerializeField] private Transform _camera;

        [Header("吹雪の強弱（m）")]
        [SerializeField, Min(0f), Tooltip("一番強い時に、真っ白になる距離")] private float _strongEnd = 19f;
        [SerializeField, Min(0f), Tooltip("一番弱い時に、真っ白になる距離")] private float _weakEnd = 32f;
        [SerializeField, Min(0.1f), Tooltip("強くなってから弱くなるまでの、だいたいの秒数")] private float _gustSeconds = 5f;

        [Header("カメラの揺れ")]
        [SerializeField, Min(0f), Tooltip("揺れる角度（度）")] private float _swayDegrees = 0.45f;
        [SerializeField, Min(0f), Tooltip("揺れる速さ")] private float _swaySpeed = 0.35f;

        private Quaternion _rest;

        private void Awake() => _rest = _camera.localRotation;

        private void LateUpdate()
        {
            float time = Time.time;
            float calm = Mathf.SmoothStep(0f, 1f, Mathf.PerlinNoise(time / _gustSeconds, 7.3f));
            RenderSettings.fogEndDistance = Mathf.Lerp(_strongEnd, _weakEnd, calm);
            _camera.localRotation = _rest * Quaternion.Euler(Sway(time, 1.7f), Sway(time, 5.1f), Sway(time, 9.4f) * 0.6f);
        }

        private float Sway(float time, float seed) => (Mathf.PerlinNoise(time * _swaySpeed, seed) * 2f - 1f) * _swayDegrees;
    }
}
