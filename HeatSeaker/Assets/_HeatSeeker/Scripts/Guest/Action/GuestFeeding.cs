using HeatSeeker.Audio;
using UnityEngine;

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
        [SerializeField, Min(0.1f), Tooltip("口が遠い時の間隔（秒）")] private float _slowSeconds = 1.7f;
        [SerializeField, Min(0.1f), Tooltip("口がすぐ前にある時の間隔（秒）")] private float _fastSeconds = 0.95f;

        [Header("赤い光")]
        [SerializeField] private Color _color = new Color(1f, 0.16f, 0.05f);
        [SerializeField, Range(0f, 3f), Tooltip("吸っている間ずっと光る強さ")] private float _baseGlow = 0.35f;
        [SerializeField, Range(0f, 3f), Tooltip("全部吸い尽くした後に、光り続ける強さ")] private float _flushGlow = 0.75f;
        [SerializeField, Range(0f, 3f), Tooltip("飲み込んだ瞬間に、足される強さ")] private float _gulpGlow = 0.9f;
        [SerializeField, Min(0.01f), Tooltip("飲み込んだ光が消えるまでの秒数")] private float _pulseSeconds = 0.7f;
        [SerializeField, Min(0.01f), Tooltip("剥がされてから、全部消えるまでの秒数")] private float _fadeSeconds = 0.8f;

        private GuestHead _head;
        private MaterialPropertyBlock _block;
        private float _strength;
        private float _untilGulp;
        private float _pulse;
        private float _level;
        private bool _isFlushed;

        private void Awake()
        {
            _head = GetComponent<GuestHead>();
            _block = new MaterialPropertyBlock();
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
            SoundPlayer.Play(SoundNames.GrabGulp);
        }

        public void Stop() => _strength = 0f;

        /// <summary>全部吸い尽くした。最後の1口を飲み込み、奪った熱で顔が赤く火照ったままになる。</summary>
        public void Flush()
        {
            _strength = 1f;
            _pulse = 1f;
            _isFlushed = true;
            SoundPlayer.Play(SoundNames.GrabGulp);
        }

        private void LateUpdate()
        {
            if (_strength <= 0f && _level <= 0f) return;

            _level = Mathf.MoveTowards(_level, _strength, Time.deltaTime / _fadeSeconds);
            _pulse = Mathf.MoveTowards(_pulse, 0f, Time.deltaTime / _pulseSeconds);
            Glow(_level * ((_isFlushed ? _flushGlow : _baseGlow) + _gulpGlow * _pulse * _pulse));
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
