using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 文字の大きさを、言語に合わせる。日本語は1文字の画数が多く、英語と同じ大きさでは小さい文字が読めない。
    /// </summary>
    [RequireComponent(typeof(Text))]
    public sealed class LanguageSize : MonoBehaviour
    {
        private Text _text;
        private int _englishSize;
        private HorizontalWrapMode _englishWrap;
        private VerticalWrapMode _englishOverflow;

        /// <summary>この文字の大きさを、言語に合わせるようにする。付いている時は何もしない。</summary>
        public static void Attach(Text text)
        {
            if (text.GetComponent<LanguageSize>() == null) text.gameObject.AddComponent<LanguageSize>();
        }

        private void Awake()
        {
            _text = GetComponent<Text>();
            _englishSize = _text.fontSize;
            _englishWrap = _text.horizontalOverflow;
            _englishOverflow = _text.verticalOverflow;
            GameSettings.LanguageChanged += Fit;
            Fit();
        }

        private void OnDestroy() => GameSettings.LanguageChanged -= Fit;

        private void Fit()
        {
            bool isJapanese = GameSettings.Language == GameLanguage.Japanese;
            _text.fontSize = isJapanese ? ToJapanese(_englishSize) : _englishSize;
            // 大きくした分が、英語に合わせた枠で折り返したり消えたりしないようにする。日本語は、改行を文章に入れてある
            _text.horizontalOverflow = isJapanese ? HorizontalWrapMode.Overflow : _englishWrap;
            _text.verticalOverflow = isJapanese ? VerticalWrapMode.Overflow : _englishOverflow;
        }

        private static int ToJapanese(int size)
        {
            if (size <= 16) return 24;
            return size <= 24 ? 32 : size;
        }
    }
}
