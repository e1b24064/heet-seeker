using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>決まった文章を、文章の一覧から取り出して出す。</summary>
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField, Tooltip("出す文章の名前（TextKeys）")] private string _key;
        [SerializeField, Tooltip("英語を全部大文字にするか")] private bool _isUpperCase;

        private void Awake() => LanguageSize.Attach(GetComponent<Text>());

        private void OnEnable()
        {
            GameSettings.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable() => GameSettings.LanguageChanged -= Refresh;

        private void Refresh()
        {
            string text = _texts.Get(_key);
            GetComponent<Text>().text = _isUpperCase ? text.ToUpperInvariant() : text;
        }
    }
}
