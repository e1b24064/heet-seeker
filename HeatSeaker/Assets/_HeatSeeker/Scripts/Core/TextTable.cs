using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Core
{
    /// <summary>画面に出す文章の、1言語ぶんの一覧。</summary>
    [CreateAssetMenu(menuName = "HeatSeeker/Text Table", fileName = "Texts")]
    public sealed class TextTable : ScriptableObject
    {
        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

        private Dictionary<string, string> _texts;

        /// <summary>文章を取り出す。書き忘れにすぐ気づけるように、なければ名前をそのまま返す。</summary>
        public string Get(string key)
        {
            if (_texts == null) Load();
            return _texts.TryGetValue(key, out string text) ? text : key;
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
