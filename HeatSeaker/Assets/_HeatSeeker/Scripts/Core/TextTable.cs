using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Core
{
    /// <summary>画面に出す文章の、1言語ぶんの一覧。画面は英語の一覧だけを知っていて、選んだ言語の文章は、そこから取り出す。</summary>
    [CreateAssetMenu(menuName = "HeatSeeker/Text Table", fileName = "Texts")]
    public sealed class TextTable : ScriptableObject
    {
        [SerializeField, Tooltip("日本語の一覧。英語の一覧にだけ入れる")] private TextTable _japanese;
        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

        private Dictionary<string, string> _texts;

        /// <summary>
        /// 選んでいる言語の文章を取り出す。その言語になければ、この一覧の文章を返す。
        /// 書き忘れにすぐ気づけるように、どこにもなければ名前をそのまま返す。
        /// </summary>
        public string Get(string key)
        {
            if (_japanese != null && GameSettings.Language == GameLanguage.Japanese && _japanese.TryGet(key, out string translated))
                return translated;
            return TryGet(key, out string text) ? text : key;
        }

        private bool TryGet(string key, out string text)
        {
            if (_texts == null) Load();
            return _texts.TryGetValue(key, out text);
        }

        // Inspectorで書き換えた時に、読み直す
        private void OnValidate() => _texts = null;

        private void Load()
        {
            _texts = new Dictionary<string, string>();
            foreach (Entry entry in _entries) _texts[entry.Key] = entry.Text;
        }

        [Serializable]
        private struct Entry
        {
            public string Key;
            public string Text;
        }
    }
}
