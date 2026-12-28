using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>吸われている間の、自分の心臓の音。剥がした後も、落ち着くまで少し続く。</summary>
    [RequireComponent(typeof(PlayerCapture))]
    public sealed class Heartbeat : MonoBehaviour
    {
        [SerializeField, Tooltip("心臓が1回打つ音")] private AudioClip _beat;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.9f;
        [SerializeField, Min(0.01f), Tooltip("吸われ始めてから、聞こえるまでの秒数")] private float _fadeIn = 0.4f;
        [SerializeField, Min(0.01f), Tooltip("剥がしてから、聞こえなくなるまでの秒数")] private float _fadeOut = 5f;

        private PlayerCapture _capture;
        private AudioSource _source;
        private float _level;
        private float _untilNext;

        private void Awake()
        {
            _capture = GetComponent<PlayerCapture>();
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
        }

        private void Update()
        {
            // 凍死したら、心臓も止まる
            if (_capture.IsFrozen) return;

            bool isSucked = _capture.Suction > 0f;
            _level = Mathf.MoveTowards(_level, isSucked ? 1f : 0f, Time.deltaTime / (isSucked ? _fadeIn : _fadeOut));
            _untilNext -= Time.deltaTime;
            if (_level <= 0f || _untilNext > 0f) return;

            _untilNext = HeartRate.SecondsAt(_capture.Percent);
            _source.PlayOneShot(_beat, _volume * _level * HeartRate.VolumeAt(_capture.Percent));
        }
    }
}
