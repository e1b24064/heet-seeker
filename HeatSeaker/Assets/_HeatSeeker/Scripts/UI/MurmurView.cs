using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>画面の下に出る、主人公の独り言。言われた通りに見せるだけで、いつ何を言うかは決めない。</summary>
    public sealed class MurmurView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Text _text;
        [SerializeField, Min(0.01f), Tooltip("現れるのにかかる秒数")] private float _appearSeconds = 0.25f;
        [SerializeField, Min(0.01f), Tooltip("消えるのにかかる秒数")] private float _vanishSeconds = 0.7f;
        [SerializeField, Min(0f), Tooltip("短い文でも、これだけは出しておく秒数")] private float _shortestSeconds = 2.2f;
        [SerializeField, Min(0f), Tooltip("1文字ごとに、長く出しておく秒数")] private float _secondsPerLetter = 0.06f;

        private float _remaining;
        private float _shown;

        /// <summary>独り言を見せてよいか。隠している間は、残りの秒数も減らない。</summary>
        public bool IsVisible { get; set; } = true;

        private void Awake()
        {
            LanguageSize.Attach(_text);
            _group.alpha = 0f;
        }

        /// <summary>新しい独り言を出す。前の物が残っていれば、入れ替える。</summary>
        public void Show(string text)
        {
            _text.text = text;
            _remaining = _shortestSeconds + _secondsPerLetter * text.Length;
        }

        /// <summary>出ている独り言をやめる。</summary>
        public void Hide() => _remaining = 0f;

        private void Update()
        {
            if (IsVisible) _remaining -= Time.deltaTime;
            float seconds = _remaining > 0f ? _appearSeconds : _vanishSeconds;
            _shown = Mathf.MoveTowards(_shown, _remaining > 0f ? 1f : 0f, Time.deltaTime / seconds);
            _group.alpha = IsVisible ? _shown : 0f;
        }
    }
}
