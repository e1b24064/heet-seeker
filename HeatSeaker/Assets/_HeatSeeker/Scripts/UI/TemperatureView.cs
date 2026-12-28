using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>画面の左上の体温計。言われた通りに見せるだけで、いつ何を出すかは決めない。</summary>
    public sealed class TemperatureView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Tooltip("震わせる部分")] private RectTransform _body;
        [SerializeField, Tooltip("赤い液")] private Image _fill;
        [SerializeField] private DigitLabel _number;

        [Header("数字の場所。再生中に変えて、見比べられる")]
        [SerializeField] private NumberPlace _numberPlace = NumberPlace.Bulb;
        [SerializeField, Tooltip("丸い所の真ん中")] private RectTransform _bulb;
        [SerializeField, Tooltip("右の端の外")] private RectTransform _rightEnd;

        [Header("液の絵の中で、0%と100%になる所（左端が0、右端が1）")]
        [SerializeField, Range(0f, 1f)] private float _emptyAt = 0.113f;
        [SerializeField, Range(0f, 1f)] private float _fullAt = 0.987f;

        [Header("数字の色")]
        [SerializeField, Tooltip("満タンの時")] private Color _warmColor = Color.white;
        [SerializeField, Tooltip("0%に近い時")] private Color _coldColor = new Color(0.5f, 0.78f, 1f);
        [SerializeField, Tooltip("暖まっている間")] private Color _risingColor = new Color(1f, 0.72f, 0.35f);

        [Header("動き")]
        [SerializeField, Min(0f), Tooltip("危ない時に震える幅")] private float _tremble = 2.5f;
        [SerializeField, Min(0.01f), Tooltip("出るのと消えるのにかかる秒数")] private float _fadeSeconds = 0.25f;
        [SerializeField, Min(0.01f), Tooltip("暖まる色に変わるのにかかる秒数")] private float _riseSeconds = 0.3f;

        private float _ratio = 1f;
        private float _rise;

        public bool IsVisible { get; set; } = true;

        /// <summary>体温が上がっているか。trueの間は、数字が火の色になる。</summary>
        public bool IsRising { get; set; }

        /// <summary>凍え死にそうか。trueの間は、震える。</summary>
        public bool IsInDanger { get; set; }

        /// <param name="percent">数字で出す体温。0〜100</param>
        public void SetPercent(int percent)
        {
            _ratio = percent / 100f;
            _number.SetNumber(percent);
            _fill.fillAmount = Mathf.Lerp(_emptyAt, _fullAt, _ratio);
        }

        private void Start() => PlaceNumber();

        // Inspectorで場所を変えた時に、すぐ移す
        private void OnValidate()
        {
            if (Application.isPlaying && _number != null) PlaceNumber();
        }

        private void PlaceNumber()
        {
            _number.gameObject.SetActive(_numberPlace != NumberPlace.Hidden);
            bool isInBulb = _numberPlace == NumberPlace.Bulb;
            RectTransform place = isInBulb ? _bulb : _rightEnd;
            _number.transform.localPosition = place.localPosition;
            // 数字の高さは、置く場所の高さに合わせる
            _number.SetLayout(place.rect.height, isCentered: isInBulb);
        }

        private void Update()
        {
            _group.alpha = Mathf.MoveTowards(_group.alpha, IsVisible ? 1f : 0f, Time.deltaTime / _fadeSeconds);

            _rise = Mathf.MoveTowards(_rise, IsRising ? 1f : 0f, Time.deltaTime / _riseSeconds);
            _number.SetColor(Color.Lerp(Color.Lerp(_coldColor, _warmColor, _ratio), _risingColor, _rise));

            _body.anchoredPosition = IsInDanger ? new Vector2(Shake(2.3f), Shake(7.9f)) * _tremble : Vector2.zero;
        }

        private static float Shake(float seed) => Mathf.PerlinNoise(seed, Time.time * 18f) * 2f - 1f;
    }
}
