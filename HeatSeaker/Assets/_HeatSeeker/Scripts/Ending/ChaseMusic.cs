using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Ending
{
    /// <summary>エンディングで追われている間の曲。館で追われる時と同じ4つの音を重ね、振り落とした所で途切れる。</summary>
    public sealed class ChaseMusic : MonoBehaviour
    {
        // 館の中と違って、エンジンの音が大きい。歯の音は、窓のすぐ外にいるので強めにする
        [SerializeField, Range(0f, 1f), Tooltip("速い鼓動")] private float _low = 0.85f;
        [SerializeField, Range(0f, 1f), Tooltip("歯がガチガチ鳴る音")] private float _jaw = 0.95f;
        [SerializeField, Range(0f, 1f), Tooltip("濁った金切り声")] private float _high = 0.5f;
        [SerializeField, Range(0f, 1f), Tooltip("弦の不協和音")] private float _dissonance = 0.5f;
        [SerializeField, Min(0.01f)] private float _fadeInSeconds = 0.5f;
        [SerializeField, Min(0.01f)] private float _fadeOutSeconds = 0.6f;

        private TensionLayer[] _layers;
        private float _level;

        /// <summary>追われているか。</summary>
        public bool IsChased { get; set; }

        private void Awake()
        {
            string[] names = { SoundNames.TensionLow, SoundNames.TensionJaw, SoundNames.TensionHigh, SoundNames.TensionDissonance };
            float[] volumes = { _low, _jaw, _high, _dissonance };
            _layers = new TensionLayer[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                _layers[i] = new TensionLayer(volumes[i], volumes[i]);
                _layers[i].SetUp(names[i], transform);
            }
        }

        private void Update()
        {
            if (_level <= 0f && !IsChased) return;
            if (_level <= 0f) TensionLayer.StartTogether(_layers);

            float seconds = IsChased ? _fadeInSeconds : _fadeOutSeconds;
            _level = Mathf.MoveTowards(_level, IsChased ? 1f : 0f, Time.deltaTime / seconds);
            foreach (TensionLayer layer in _layers)
            {
                if (_level > 0f) layer.MoveTo(layer.Volume.y * _level, Time.deltaTime);
                else layer.Stop();
            }
        }
    }
}
