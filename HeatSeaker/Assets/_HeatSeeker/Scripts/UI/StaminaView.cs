using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>画面の左端の、縦に細いスタミナの線。言われた通りに見せるだけで、いつ出すかは決めない。</summary>
    public sealed class StaminaView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Tooltip("上の端を動かして、残りを表す線")] private Image _fill;
        [SerializeField] private Color _color = new Color(0.88f, 0.87f, 0.84f, 0.85f);
        [SerializeField, Tooltip("使い切って、走れない間")] private Color _exhaustedColor = new Color(0.75f, 0.08f, 0.06f, 0.95f);
        [SerializeField, Min(0.01f), Tooltip("出るのにかかる秒数")] private float _fadeInSeconds = 0.12f;
        [SerializeField, Min(0.01f), Tooltip("消えるのにかかる秒数")] private float _fadeOutSeconds = 0.6f;

        public bool IsVisible { get; set; }

        private void Awake() => _group.alpha = 0f;

        /// <param name="ratio">残り。0〜1</param>
        /// <param name="isExhausted">使い切って、まだ走れないか</param>
        public void Show(float ratio, bool isExhausted)
        {
            _fill.rectTransform.anchorMax = new Vector2(1f, ratio);
            _fill.color = isExhausted ? _exhaustedColor : _color;
        }

        private void Update()
        {
            float seconds = IsVisible ? _fadeInSeconds : _fadeOutSeconds;
            _group.alpha = Mathf.MoveTowards(_group.alpha, IsVisible ? 1f : 0f, Time.deltaTime / seconds);
        }
    }
}
