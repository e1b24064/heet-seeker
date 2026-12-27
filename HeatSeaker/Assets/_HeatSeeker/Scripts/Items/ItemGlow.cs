using UnityEngine;

namespace HeatSeeker.Items
{
    /// <summary>
    /// 拾える物だと分かるように、置いてある間だけ、ゆっくり明るさを変えながら光らせる。
    /// 火の熱ではないので、Guestは気づかない。
    /// </summary>
    public sealed class ItemGlow : MonoBehaviour
    {
        private static readonly int EmissiveTexture = Shader.PropertyToID("_EmissiveTex");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField, Tooltip("周りの床や机を、少しだけ照らす光")] private Light _light;
        [SerializeField] private Color _color = Color.white;
        [SerializeField, Range(0f, 2f), Tooltip("物そのものの光の強さ")] private float _emission = 0.6f;
        [SerializeField, Range(0f, 2f), Tooltip("周りを照らす強さ")] private float _lightIntensity = 0.7f;
        [SerializeField, Min(0.1f), Tooltip("明るくなって暗くなるまでの秒数")] private float _pulseSeconds = 2.4f;
        [SerializeField, Range(0f, 1f), Tooltip("一番暗い時の明るさ。1にすると、明るさが変わらない")]
        private float _dimmest = 0.45f;

        [Header("見える距離（遠くから全部見えると、探す意味がなくなる）")]
        [SerializeField, Min(0f), Tooltip("これより近いと、一番明るい（m）")] private float _nearDistance = 3f;
        [SerializeField, Min(0.1f), Tooltip("これより遠いと、光らない（m）")] private float _farDistance = 7f;

        private Renderer[] _parts;
        private MaterialPropertyBlock _block;
        private Transform _viewer;
        private float _phase;

        private void Awake()
        {
            _parts = GetComponentsInChildren<Renderer>();
            _block = new MaterialPropertyBlock();
            _block.SetTexture(EmissiveTexture, Texture2D.whiteTexture);
            _light.color = _color;
            _viewer = Camera.main.transform;
            // 並んでいる物が、そろって明滅しないようにする
            _phase = Random.value * _pulseSeconds;
        }

        private void Update()
        {
            float distance = Vector3.Distance(_viewer.position, transform.position);
            float wave = 0.5f + 0.5f * Mathf.Sin((Time.time + _phase) * 2f * Mathf.PI / _pulseSeconds);
            Show(Mathf.InverseLerp(_farDistance, _nearDistance, distance) * Mathf.Lerp(_dimmest, 1f, wave));
        }

        private void Show(float strength)
        {
            _light.enabled = strength > 0f;
            _light.intensity = _lightIntensity * strength;

            // 材質を書き換えると、手に持っている同じ物まで光ってしまう
            Color glow = _color * (_emission * strength);
            glow.a = 1f;
            _block.SetColor(EmissionColor, glow);
            foreach (Renderer part in _parts) part.SetPropertyBlock(_block);
        }
    }
}
