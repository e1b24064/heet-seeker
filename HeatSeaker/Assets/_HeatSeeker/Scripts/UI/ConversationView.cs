using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>画面の下の、話す人の名前とセリフ。言われた通りに見せるだけで、いつ進むかは決めない。</summary>
    public sealed class ConversationView : MonoBehaviour
    {
        private const string HiddenStart = "<color=#00000000>";
        private const string HiddenEnd = "</color>";

        [SerializeField] private Text _speaker;
        [SerializeField] private Text _body;
        [SerializeField, Tooltip("文字の後ろの黒い板。明るい景色の前でも読めるようにする")] private CanvasGroup _plate;
        [SerializeField, Tooltip("押すと進める合図")] private Graphic _marker;
        [SerializeField, Tooltip("飛ばすキーの案内")] private CanvasGroup _skip;
        [SerializeField, Tooltip("長押しで伸びる線")] private RectTransform _skipGauge;
        [SerializeField, Min(0.1f), Tooltip("合図が1回点滅する秒数")] private float _blinkSeconds = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("押していない時の、案内の濃さ")] private float _skipAlpha = 0.35f;

        [SerializeField, Min(0.01f), Tooltip("黒い板が、出たり消えたりする秒数")] private float _plateSeconds = 0.25f;

        private string _text = "";
        private bool _hasLine;

        // セリフの間が短い時は、板が消えきる前に次が始まるので、ちらつかない
        private void Update()
        {
            if (_plate != null) _plate.alpha = Mathf.MoveTowards(_plate.alpha, _hasLine ? 1f : 0f, Time.deltaTime / _plateSeconds);
        }

        /// <summary>文字を何も出さない。</summary>
        public void Clear()
        {
            _hasLine = false;
            _speaker.text = "";
            _body.text = "";
            _marker.enabled = false;
        }

        /// <summary>次のセリフの用意をする。まだ1文字も見えない。</summary>
        public void SetLine(string speaker, string text)
        {
            _hasLine = true;
            _speaker.text = speaker.ToUpperInvariant();
            _text = text.ToUpperInvariant();
            ShowLetters(0);
        }

        /// <param name="count">見せる文字の数</param>
        public void ShowLetters(int count)
        {
            // 残りも透明にして置いておき、途中で行の切れ目が動かないようにする
            _body.text = count >= _text.Length ? _text : _text.Substring(0, count) + HiddenStart + _text.Substring(count) + HiddenEnd;
        }

        public void ShowMarker(bool isShown) => _marker.enabled = isShown && Mathf.Repeat(Time.time, _blinkSeconds) < _blinkSeconds * 0.6f;

        /// <param name="ratio">長押しの進み具合。0〜1</param>
        public void ShowSkip(float ratio)
        {
            _skip.alpha = Mathf.Lerp(_skipAlpha, 1f, ratio * 4f);
            _skipGauge.localScale = new Vector3(ratio, 1f, 1f);
        }

        public void HideSkip() => _skip.alpha = 0f;
    }
}
