using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>画面の左上の体温。言われた通りに見せるだけで、いつ何を出すかは決めない。</summary>
    public sealed class TemperatureView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Tooltip("震わせる部分")] private RectTransform _body;
        [SerializeField] private Text _label;
        [SerializeField, Tooltip("右端を動かして、残りを表す線")] private Image _fill;

        [Header("色")]
        [SerializeField, Tooltip("満タンの時")] private Color _warmColor = new Color(0.88f, 0.87f, 0.84f);
        [SerializeField, Tooltip("0%に近い時")] private Color _coldColor = new Color(0.38f, 0.68f, 1f);
        [SerializeField, Tooltip("暖まっている間")] private Color _risingColor = new Color(1f, 0.58f, 0.22f);

        [Header("動き")]
        [SerializeField, Min(0f), Tooltip("危ない時に震える幅")] private float _tremble = 2.5f;
        [SerializeField, Min(0.01f), Tooltip("出るのと消えるのにかかる秒数")] private float _fadeSeconds = 0.25f;
        [SerializeField, Min(0.01f), Tooltip("暖まる色に変わるのにかかる秒数")] private float _riseSeconds = 0.3f;

        private float _ratio = 1f;
        private float _rise;

        public bool IsVisible { get; set; } = true;

        /// <summary>体温が上がっているか。trueの間は、火の色になる。</summary>
        public bool IsRising { get; set; }

        /// <summary>凍え死にそうか。trueの間は、震える。</summary>
        public bool IsInDanger { get; set; }

        /// <param name="percent">文字で出す体温。0〜100</param>
        public void SetPercent(int percent)
        {
            _label.text = $"{percent}%";
            _ratio = percent / 100f;
            _fill.rectTransform.anchorMax = new Vector2(_ratio, 1f);
        }

        private void Update()
        {
            _group.alpha = Mathf.MoveTowards(_group.alpha, IsVisible ? 1f : 0f, Time.deltaTime / _fadeSeconds);

            _rise = Mathf.MoveTowards(_rise, IsRising ? 1f : 0f, Time.deltaTime / _riseSeconds);
            Color color = Color.Lerp(Color.Lerp(_coldColor, _warmColor, _ratio), _risingColor, _rise);
            _label.color = color;
            _fill.color = color;

            _body.anchoredPosition = IsInDanger ? new Vector2(Shake(2.3f), Shake(7.9f)) * _tremble : Vector2.zero;
        }

        private static float Shake(float seed) => Mathf.PerlinNoise(seed, Time.time * 18f) * 2f - 1f;
    }
}
