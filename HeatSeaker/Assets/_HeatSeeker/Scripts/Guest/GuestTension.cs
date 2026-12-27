using System;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 見つかった時の衝撃と、追われている間の音。Guestの場所からではなく、頭の中で鳴るように聞かせる。
    /// 追われている間は4つの音を重ね、近いほど大きくする。
    /// 不協和音は、捕まっている間と怯ませた後も続け、逃げ切るまで終わっていないことを伝える。
    /// </summary>
    public sealed class GuestTension : MonoBehaviour
    {
        // すべての層を同じ瞬間に始めるために、少しだけ先を予約する
        private const double StartDelay = 0.05;

        [Header("見つかった時")]
        [SerializeField, Tooltip("衝撃の直前の、短い上がる音")] private AudioClip _rise;
        [SerializeField, Tooltip("見つかった衝撃の、歪んだ鐘と悲鳴")] private AudioClip _hit;
        [SerializeField, Range(0f, 1f)] private float _riseVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float _hitVolume = 1f;
        [SerializeField, Min(0f), Tooltip("この秒数の間にまた見つかった時は、衝撃を小さくする。続くと慣れてしまう")]
        private float _hitCooldown = 12f;

        [Header("追われている間（xが遠い時、yが近い時の大きさ）")]
        [SerializeField, Tooltip("速い鼓動")] private Layer _low = new Layer(0.62f, 0.85f);
        [SerializeField, Tooltip("歯がガチガチ鳴る音")] private Layer _jaw = new Layer(0.55f, 0.95f);
        [SerializeField, Tooltip("濁った金切り声")] private Layer _high = new Layer(0.28f, 0.6f);
        [SerializeField, Tooltip("弦の不協和音。逃げ切るまで続き、見失われると途切れる")]
        private Layer _dissonance = new Layer(0.34f, 0.5f);
        [SerializeField, Min(0f), Tooltip("これより近いと、一番大きい（m）")] private float _nearDistance = 1.5f;
        [SerializeField, Min(0.1f), Tooltip("これより遠いと、一番小さい（m）")] private float _farDistance = 8f;

        [Header("移り変わり")]
        [SerializeField, Min(0f), Tooltip("衝撃の後、追われる音が大きくなるまでの秒数")] private float _fadeIn = 1.6f;
        [SerializeField, Min(0f), Tooltip("逃げ切った後、消えるまでの秒数")] private float _fadeOut = 4f;
        [SerializeField, Range(0f, 1f), Tooltip("探されている間の大きさ")] private float _searchLevel = 0.4f;

        private GuestBrain _brain;
        private AudioSource _riseSource;
        private AudioSource _hitSource;
        private Layer[] _layers;
        private string _action;
        private bool _hasHit;
        private bool _isStruggling;
        private bool _isPlaying;
        private float _level;
        private float _lastHitTime = float.NegativeInfinity;

        private void Awake()
        {
            _brain = GetComponent<GuestBrain>();
            _riseSource = CreateSource(null, isLoop: false);
            _hitSource = CreateSource(null, isLoop: false);
            _layers = new[] { _low, _jaw, _high, _dissonance };
            foreach (Layer layer in _layers) layer.Source = CreateSource(layer.Clip, isLoop: true);
        }

        /// <summary>見つけた。衝撃の瞬間に上がりきるように鳴らす。</summary>
        /// <param name="secondsToHit">衝撃までの秒数</param>
        public void Rise(float secondsToHit)
        {
            _hasHit = false;
            if (_rise == null) return;

            _riseSource.clip = _rise;
            _riseSource.volume = _riseVolume;
            _riseSource.PlayDelayed(Mathf.Max(0f, secondsToHit - _rise.length));
        }

        /// <summary>見つかった衝撃を鳴らし、追われる音を始める。</summary>
        public void Hit()
        {
            _hasHit = true;
            bool isAgain = Time.time - _lastHitTime < _hitCooldown;
            _lastHitTime = Time.time;
            if (_hit != null)
            {
                _hitSource.clip = _hit;
                _hitSource.volume = _hitVolume * (isAgain ? 0.35f : 1f);
                _hitSource.Play();
            }
            if (!_isPlaying) StartLayers();
        }

        /// <summary>捕まえて、吸い始めた。止めていた不協和音を、また鳴らす。</summary>
        public void StartStruggle()
        {
            _isStruggling = true;
            if (!_isPlaying) StartLayers();
        }

        /// <summary>全部の音を、急に止める。</summary>
        public void Silence()
        {
            _isStruggling = false;
            _riseSource.Stop();
            _hitSource.Stop();
            StopLayers();
        }

        // Guestの行動が決まった後に読む
        private void LateUpdate()
        {
            if (_action != _brain.CurrentAction)
            {
                _action = _brain.CurrentAction;
                if (_action != GuestDecision.Chase) _riseSource.Stop();
                // 目が合った瞬間に、全部の音を切る。急な静けさが一番怖い
                if (_action == GuestDecision.Grab) Silence();
            }
            if (_isPlaying) UpdateLayers();
        }

        private void UpdateLayers()
        {
            float target = TargetLevel();
            float seconds = target > _level ? _fadeIn : _fadeOut;
            _level = seconds <= 0f ? target : Mathf.MoveTowards(_level, target, Time.deltaTime / seconds);

            float near = Mathf.InverseLerp(_farDistance, _nearDistance, _brain.PlayerDistance);
            foreach (Layer layer in _layers)
            {
                float volume = IsHeard(layer) ? Mathf.Lerp(layer.Volume.x, layer.Volume.y, near) * _level : 0f;
                // 距離が急に変わっても、音が段にならないようにする
                layer.Source.volume = Mathf.MoveTowards(layer.Source.volume, volume, Time.deltaTime * 2f);
            }
            if (_level <= 0f && target <= 0f) StopLayers();
        }

        private bool IsHeard(Layer layer)
        {
            // 捕まえている間と怯んでいる間は、吸う音や顎の音が別に鳴るので、不協和音だけにする
            bool isHolding = _action == GuestDecision.Grab || _action == GuestDecision.Stunned;
            if (layer == _dissonance) return isHolding || _action == GuestDecision.Chase;
            return !isHolding;
        }

        private float TargetLevel()
        {
            if (_action == GuestDecision.Grab) return _isStruggling ? 1f : 0f;
            if (_action == GuestDecision.Stunned) return 1f;
            if (_action == GuestDecision.Chase && _hasHit) return 1f;
            return _action == GuestDecision.Search ? _searchLevel : 0f;
        }

        // 歯の刻みが鼓動に合うように、全部の層を同時に始める
        private void StartLayers()
        {
            _isPlaying = true;
            _level = 0.15f;
            double start = AudioSettings.dspTime + StartDelay;
            foreach (Layer layer in _layers)
            {
                layer.Source.volume = 0f;
                if (layer.Clip != null) layer.Source.PlayScheduled(start);
            }
        }

        private void StopLayers()
        {
            _isPlaying = false;
            _level = 0f;
            foreach (Layer layer in _layers) layer.Source.Stop();
        }

        private AudioSource CreateSource(AudioClip clip, bool isLoop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = isLoop;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        /// <summary>追われている間に重ねる音の1つ。</summary>
        [Serializable]
        private sealed class Layer
        {
            public AudioClip Clip;
            [Tooltip("xが遠い時、yが近い時の大きさ")] public Vector2 Volume;

            [NonSerialized] public AudioSource Source;

            public Layer(float far, float near) => Volume = new Vector2(far, near);
        }
    }
}
