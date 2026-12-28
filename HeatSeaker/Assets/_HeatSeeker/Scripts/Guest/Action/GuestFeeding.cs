using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 体温を吸っている間のGuest。ゴクンと喉を鳴らし、そのたびに顔が内側から赤く光る。
    /// 奪われた熱が、Guestの体に移ったと分からせる。
    /// </summary>
    [RequireComponent(typeof(GuestHead))]
    public sealed class GuestFeeding : MonoBehaviour
    {
        private static readonly int EmissiveTexture = Shader.PropertyToID("_EmissiveTex");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [Header("飲み込む音")]
        [SerializeField, Tooltip("毎回、この中から選ぶ")] private AudioClip[] _gulps = Array.Empty<AudioClip>();
        [SerializeField, Range(0f, 1f)] private float _volume = 0.9f;
        [SerializeField, Min(0.1f), Tooltip("口が遠い時の間隔（秒）")] private float _slowSeconds = 1.7f;
        [SerializeField, Min(0.1f), Tooltip("口がすぐ前にある時の間隔（秒）")] private float _fastSeconds = 0.95f;
        [SerializeField, Min(0f), Tooltip("Playerが凍死して真っ暗になってから、最後に飲み込むまでの秒数")] private float _lastDelay = 0.4f;

        [Header("赤い光")]
        [SerializeField] private Color _color = new Color(1f, 0.16f, 0.05f);
        [SerializeField, Range(0f, 3f), Tooltip("吸っている間ずっと光る強さ")] private float _baseGlow = 0.35f;
        [SerializeField, Range(0f, 3f), Tooltip("飲み込んだ瞬間に、足される強さ")] private float _gulpGlow = 0.9f;
        [SerializeField, Min(0.01f), Tooltip("飲み込んだ光が消えるまでの秒数")] private float _pulseSeconds = 0.7f;
        [SerializeField, Min(0.01f), Tooltip("剥がされてから、全部消えるまでの秒数")] private float _fadeSeconds = 0.8f;

        private GuestHead _head;
        private AudioSource _source;
        private MaterialPropertyBlock _block;
        private float _strength;
        private float _untilGulp;
        private float _pulse;
        private float _level;

        private void Awake()
        {
            _head = GetComponent<GuestHead>();
            _block = new MaterialPropertyBlock();
            // 頭の中で鳴っているように、場所に関係なく同じ大きさで鳴らす
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
        }

        /// <summary>吸っている間、毎フレーム呼ぶ。</summary>
        /// <param name="strength">口の近さ。0〜1</param>
        public void Feed(float strength)
        {
            // 吸い始めてすぐに飲み込むと、何の音か分からない
            if (_strength <= 0f) _untilGulp = _fastSeconds;
            // 口が遠い時も、少しは吸っている
            _strength = Mathf.Lerp(0.4f, 1f, strength);

            _untilGulp -= Time.deltaTime;
            if (_untilGulp > 0f) return;

            _untilGulp = Mathf.Lerp(_slowSeconds, _fastSeconds, strength) * Random.Range(0.85f, 1.15f);
            _pulse = 1f;
            Gulp(0f);
        }

        public void Stop() => _strength = 0f;

        /// <summary>全部吸い尽くした。静かになった後に、最後の1口を飲み込む。</summary>
        public void Finish()
        {
            Stop();
            Gulp(_lastDelay);
        }

        private void Gulp(float delay)
        {
            if (_gulps.Length == 0) return;
            _source.clip = _gulps[Random.Range(0, _gulps.Length)];
            _source.volume = _volume;
            _source.pitch = Random.Range(0.92f, 1.06f);
            _source.PlayDelayed(delay);
        }

        private void LateUpdate()
        {
            if (_strength <= 0f && _level <= 0f) return;

            _level = Mathf.MoveTowards(_level, _strength, Time.deltaTime / _fadeSeconds);
            _pulse = Mathf.MoveTowards(_pulse, 0f, Time.deltaTime / _pulseSeconds);
            Glow(_level * (_baseGlow + _gulpGlow * _pulse * _pulse));
        }

        private void Glow(float strength)
        {
            foreach (Renderer part in _head.TornRenderers)
            {
                Texture skin = part.sharedMaterial.mainTexture;
                // つららなど、模様のない部品は光らせない
                if (skin == null) continue;

                if (strength <= 0f)
                {
                    // 元の材質の、霜の光に戻す
                    part.SetPropertyBlock(null);
                    continue;
                }
                // 肌の模様のまま光らせると、皮膚が透けたように見え、目の穴は黒いまま残る
                _block.SetTexture(EmissiveTexture, skin);
                Color glow = _color * strength;
                glow.a = 1f;
                _block.SetColor(EmissionColor, glow);
                part.SetPropertyBlock(_block);
            }
        }
    }
}
