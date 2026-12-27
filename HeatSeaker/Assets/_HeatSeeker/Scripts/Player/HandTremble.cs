using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>冷えると、手に持っている物が震える。Handに付ける。</summary>
    public sealed class HandTremble : MonoBehaviour
    {
        [SerializeField] private PlayerChill _chill;
        [SerializeField, Min(0f), Tooltip("一番震えた時に、手がずれる距離（m）")] private float _distance = 0.007f;
        [SerializeField, Min(0f), Tooltip("一番震えた時に、手が傾く角度（度）")] private float _angle = 3f;
        [SerializeField, Min(0f), Tooltip("震えの細かさ")] private float _speed = 14f;

        private Vector3 _restPosition;
        private Quaternion _restRotation;

        private void Awake()
        {
            _restPosition = transform.localPosition;
            _restRotation = transform.localRotation;
        }

        private void Update()
        {
            // ずっと同じ強さで震えず、こらえたり、ひどくなったりする
            float wave = 0.55f + 0.45f * Noise(31.7f, 0.9f);
            float strength = _chill.Current.Tremble * wave;
            transform.localPosition = _restPosition
                + new Vector3(Noise(1.3f, _speed), Noise(7.9f, _speed), 0f) * (_distance * strength);
            transform.localRotation = _restRotation
                * Quaternion.Euler(Noise(13.1f, _speed) * _angle * strength, 0f, Noise(19.7f, _speed) * _angle * strength);
        }

        private static float Noise(float seed, float speed) => Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
    }
}
