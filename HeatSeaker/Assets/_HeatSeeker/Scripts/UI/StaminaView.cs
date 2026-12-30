using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>画面の左下の、縦に長い、長方形のスタミナゲージ。言われた通りに見せるだけで、いつ出すかは決めない。</summary>
    public sealed class StaminaView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Tooltip("緑の液")] private Image _fill;
        [SerializeField, Tooltip("緑の液の代わりに出す、ブランデー。導入の場面では空のままにする")] private Image _brandyFill;
        [SerializeField, Tooltip("ゲージの上に出す、瓶の絵。導入の場面では空のままにする")] private Image _brandyIcon;

        [Header("液の絵の中で、空と満タンになる所（下端が0、上端が1）")]
        [SerializeField, Range(0f, 1f)] private float _emptyAt = 0.019f;
        [SerializeField, Range(0f, 1f)] private float _fullAt = 0.981f;

        [Header("使い切って、走れない間。点滅は、ブランデーが切れる前にも使う")]
        [SerializeField, Tooltip("液の絵に掛ける色。くすませる")] private Color _exhaustedColor = new Color(0.75f, 0.45f, 0.4f);
        [SerializeField, Min(0f), Tooltip("点滅の速さ（1秒の回数）")] private float _blinksPerSecond = 2.5f;

        [Header("動き")]
        [SerializeField, Min(0.01f), Tooltip("出るのにかかる秒数")] private float _fadeInSeconds = 0.12f;
        [SerializeField, Min(0.01f), Tooltip("消えるのにかかる秒数")] private float _fadeOutSeconds = 0.6f;

        public bool IsVisible { get; set; }

        private void Awake() => _group.alpha = 0f;

        /// <param name="ratio">残り。0〜1</param>
        /// <param name="isExhausted">使い切って、まだ走れないか</param>
        public void Show(float ratio, bool isExhausted)
        {
            _fill.fillAmount = Mathf.Lerp(_emptyAt, _fullAt, ratio);
            _fill.color = isExhausted ? Blink(_exhaustedColor) : Color.white;
        }

        /// <summary>
        /// ブランデーが効いている間は、緑の液をしまい、満タンのままのブランデーに替える。
        /// 走っても動かないので、疲れないことが見て分かる。
        /// </summary>
        /// <param name="isEnding">もうすぐ切れるか。点滅で知らせる</param>
        public void ShowBrandy(bool isActive, bool isEnding)
        {
            if (_brandyFill == null) return;

            _fill.enabled = !isActive;
            _brandyFill.enabled = _brandyIcon.enabled = isActive;
            _brandyFill.fillAmount = _fullAt;
            _brandyFill.color = _brandyIcon.color = isEnding ? Blink(Color.white) : Color.white;
        }

        private Color Blink(Color color)
        {
            color.a = Mathf.Repeat(Time.time * _blinksPerSecond, 1f) < 0.5f ? 1f : 0.45f;
            return color;
        }

        private void Update()
        {
            float seconds = IsVisible ? _fadeInSeconds : _fadeOutSeconds;
            _group.alpha = Mathf.MoveTowards(_group.alpha, IsVisible ? 1f : 0f, Time.deltaTime / seconds);
        }
    }
}
