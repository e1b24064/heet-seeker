using HeatSeeker.Escape;
using UnityEngine;

namespace HeatSeeker.Ending
{
    /// <summary>
    /// エンディングで走る除雪車。場所はTimelineが動かし、ここでは、その動きに合わせてキャタピラを回し、
    /// 車体を震わせ、ライトを点ける。震え、空回り、明るさの3つも、Timelineから動かす。
    /// </summary>
    public sealed class EndingSnowcat : MonoBehaviour
    {
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int EmissiveTextureId = Shader.PropertyToID("_EmissiveTex");
        // 吹雪の粒を照らす向き（Blizzard.cgincが使う）
        private static readonly int LampPositionId = Shader.PropertyToID("_CarLampPosition");
        private static readonly int LampDirectionId = Shader.PropertyToID("_CarLampDirection");
        private const float JoltSeconds = 0.32f;
        private static readonly Color Installed = new Color(0.1f, 0.9f, 0.25f, 1f);

        [Header("Timelineで動かす値")]
        [SerializeField, Min(0f), Tooltip("車体の震え。1で普通")] private float _shake = 1f;
        [SerializeField, Tooltip("その場で空回りする速さ（m/秒）")] private float _slip;
        [SerializeField, Range(0f, 1f), Tooltip("前のライトの明るさ")] private float _light = 1f;

        [Header("部品")]
        [SerializeField] private SnowcatTracks _tracks;
        [SerializeField, Tooltip("震わせる車体")] private Transform _body;
        [SerializeField] private Light _beam;
        [SerializeField, Tooltip("前のライトのガラス")] private Renderer[] _lenses;
        [SerializeField, Tooltip("取り付けた部品のランプ")] private Renderer[] _lamps;
        [SerializeField, Min(0f), Tooltip("震えの幅（m）")] private float _shakeSize = 0.006f;
        [SerializeField, Min(0f), Tooltip("叩かれた時に傾く角度（度）")] private float _joltDegrees = 1.7f;

        private MaterialPropertyBlock _block;
        private float _intensity;
        private Vector3 _lastPosition;
        private bool _hasMoved;
        private float _jolt;
        private float _joltSide = 1f;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            _block.SetTexture(EmissiveTextureId, Texture2D.whiteTexture);
            _intensity = _beam.intensity;
            Glow(_lamps, Installed);
        }

        /// <summary>外から叩かれて、車体が一瞬大きく揺れる。</summary>
        public void Jolt()
        {
            _jolt = 1f;
            _joltSide = -_joltSide;
        }

        // 場面が始まる時の、置き場所の移動ではキャタピラを回さない
        private void OnEnable() => _hasMoved = false;

        private void OnDisable() => Shader.SetGlobalVector(LampDirectionId, Vector3.zero);

        // Timelineが場所を決めた後に動かす
        private void LateUpdate()
        {
            Vector3 position = transform.position;
            float forward = _hasMoved ? Vector3.Dot(position - _lastPosition, transform.forward) : 0f;
            _lastPosition = position;
            _hasMoved = true;
            _tracks.Roll(forward + _slip * Time.deltaTime);

            _body.localPosition = new Vector3(Shake(1.1f), Shake(5.3f), 0f) * (_shakeSize * _shake);
            // 叩かれた揺れは、細かく震えながら、すぐに収まる
            _jolt = Mathf.MoveTowards(_jolt, 0f, Time.deltaTime / JoltSeconds);
            float hit = _jolt * _jolt * Mathf.Cos((1f - _jolt) * 14f) * _joltSide * _joltDegrees;
            _body.localRotation = Quaternion.Euler(Shake(8.7f) * 0.25f * _shake + hit * 0.4f, 0f, Shake(3.9f) * 0.35f * _shake + hit);
            ShowLight();
        }

        private void ShowLight()
        {
            _beam.enabled = _light > 0.01f;
            _beam.intensity = _intensity * _light;
            Color color = _beam.color * _light;
            color.a = 1f;
            Glow(_lenses, color);
            Shader.SetGlobalVector(LampPositionId, _beam.transform.position);
            Shader.SetGlobalVector(LampDirectionId, _beam.enabled ? _beam.transform.forward : Vector3.zero);
        }

        private void Glow(Renderer[] targets, Color color)
        {
            _block.SetColor(EmissionColorId, color);
            foreach (Renderer target in targets) target.SetPropertyBlock(_block);
        }

        // -1から1の間で、なめらかに揺れる
        private static float Shake(float seed) => Mathf.PerlinNoise(seed, Time.time * 17f) * 2f - 1f;
    }
}
