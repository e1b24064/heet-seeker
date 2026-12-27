using HeatSeeker.Fire;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>白い息。冷えるほど濃く、速くなる。走っている時も速くなる。</summary>
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class ColdBreath : MonoBehaviour
    {
        [SerializeField] private PlayerChill _chill;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerCapture _capture;
        [SerializeField, Tooltip("点いている間、息が照らされて見えやすくなる")] private Lighter _lighter;

        [Header("息をする間隔（秒）")]
        [SerializeField, Min(0.1f)] private float _calmSeconds = 4.5f;
        [SerializeField, Min(0.1f), Tooltip("凍死しそうな時")] private float _coldSeconds = 2.4f;
        [SerializeField, Min(0.1f)] private float _runSeconds = 1.4f;
        [SerializeField, Range(0f, 1f), Tooltip("間隔のうち、吐いている割合")] private float _exhaleRatio = 0.35f;

        [Header("見え方")]
        [SerializeField, Min(0f), Tooltip("1秒に出る粒の数")] private float _rate = 26f;
        [SerializeField, Range(0f, 1f)] private float _litAlpha = 0.2f;
        [SerializeField, Range(0f, 1f), Tooltip("火が消えている時の濃さ")] private float _darkAlpha = 0.07f;

        private ParticleSystem _particles;
        private float _phase;

        private void Awake() => _particles = GetComponent<ParticleSystem>();

        private void Update()
        {
            float strength = _chill.Current.Breath;
            float seconds = _movement.IsRunning ? _runSeconds : Mathf.Lerp(_calmSeconds, _coldSeconds, strength);
            _phase = Mathf.Repeat(_phase + Time.deltaTime / seconds, 1f);

            // 捕まっている間は、Guestの顔の前に重ねない
            bool isExhaling = strength > 0f && _phase < _exhaleRatio && !_capture.IsCaught;
            ParticleSystem.EmissionModule emission = _particles.emission;
            emission.rateOverTime = isExhaling ? _rate : 0f;

            ParticleSystem.MainModule main = _particles.main;
            main.startColor = new Color(0.75f, 0.83f, 0.92f, (_lighter.IsLit ? _litAlpha : _darkAlpha) * strength);
        }
    }
}
