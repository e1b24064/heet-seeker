using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 画面の真ん中の点と、その下の1行。言われた通りに見せるだけで、いつ何を出すかは決めない。
    /// </summary>
    public sealed class CrosshairView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _dot;
        [SerializeField] private Text _label;

        [Header("点")]
        [SerializeField, Range(0f, 1f), Tooltip("普段の濃さ")] private float _idleAlpha = 0.3f;
        [SerializeField, Range(0f, 1f), Tooltip("使える物に合っている時の濃さ")] private float _focusedAlpha = 0.95f;
        [SerializeField, Min(1f), Tooltip("普段の大きさ")] private float _idleSize = 5f;
        [SerializeField, Min(1f), Tooltip("使える物に合っている時の大きさ")] private float _focusedSize = 10f;
        [SerializeField, Min(0.01f), Tooltip("切り替わるのにかかる秒数")] private float _changeSeconds = 0.08f;

        private float _focus;

        /// <summary>点も文章も含めて、全部を見せるか。</summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>点を、使える物に合っている見た目にするか。</summary>
        public bool IsFocused { get; set; }

        /// <summary>点の下の文章を変える。空なら何も出さない。</summary>
        public void SetText(string text) => _label.text = text;

        private void Update()
        {
            _group.alpha = IsVisible ? 1f : 0f;

            _focus = Mathf.MoveTowards(_focus, IsFocused ? 1f : 0f, Time.deltaTime / _changeSeconds);
            float size = Mathf.Lerp(_idleSize, _focusedSize, _focus);
            _dot.rectTransform.sizeDelta = new Vector2(size, size);
            _dot.color = new Color(1f, 1f, 1f, Mathf.Lerp(_idleAlpha, _focusedAlpha, _focus));
        }
    }
}
