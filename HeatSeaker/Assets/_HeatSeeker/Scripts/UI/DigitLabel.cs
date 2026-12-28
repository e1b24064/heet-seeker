using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>ドット絵の数字。文字の代わりに、0〜9の絵を並べて出す。</summary>
    public sealed class DigitLabel : MonoBehaviour
    {
        [SerializeField, Tooltip("0から9まで、順に並べる")] private Sprite[] _sprites;
        [SerializeField, Tooltip("左の桁から順に並べる。足りない桁は隠れる")] private Image[] _digits;
        [SerializeField, Range(0.1f, 1f), Tooltip("高さを1とした、数字の幅")] private float _aspect = 0.69f;
        [SerializeField, Range(0f, 0.5f), Tooltip("隣の数字と重ねる幅。縁取りどうしを重ねる")] private float _overlap = 0.1f;

        private int _number = -1;
        private int _count;
        private float _height;
        private bool _isCentered;

        /// <summary>数字の大きさと寄せ方を変える。</summary>
        /// <param name="height">数字の高さ</param>
        /// <param name="isCentered">真ん中にそろえるか。falseなら、左にそろえる</param>
        public void SetLayout(float height, bool isCentered)
        {
            _height = height;
            _isCentered = isCentered;
            Arrange();
        }

        public void SetNumber(int number)
        {
            if (number == _number) return;

            _number = number;
            string text = number.ToString();
            _count = Mathf.Min(text.Length, _digits.Length);
            for (int i = 0; i < _digits.Length; i++)
            {
                _digits[i].enabled = i < _count;
                if (i < _count) _digits[i].sprite = _sprites[text[i] - '0'];
            }
            Arrange();
        }

        public void SetColor(Color color)
        {
            foreach (Image digit in _digits) digit.color = color;
        }

        private void Arrange()
        {
            float width = _height * _aspect;
            float step = width - _height * _overlap;
            float left = _isCentered ? -(step * (_count - 1) + width) / 2f : 0f;
            for (int i = 0; i < _count; i++)
            {
                RectTransform rect = _digits[i].rectTransform;
                rect.sizeDelta = new Vector2(width, _height);
                rect.anchoredPosition = new Vector2(left + step * i + width / 2f, 0f);
            }
        }
    }
}
