using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>下から上へ流れるクレジット。どこまで流すかは、外から決める。流し始めるまでは見えない。</summary>
    [RequireComponent(typeof(Text))]
    public sealed class CreditsView : MonoBehaviour
    {
        [SerializeField, Tooltip("画面の高さ。土台の大きさと同じにする")] private float _screenHeight = 1080f;
        [SerializeField, Min(0f), Tooltip("画面の端から離して隠す長さ。文字は枠の上へ少しはみ出すので、ぴったりだと端が見える")] private float _margin = 60f;

        private Text _text;

        /// <summary>全部流れきるまでに動く長さ。</summary>
        public float Length => _screenHeight + _text.preferredHeight + _margin * 2f;

        private void Awake()
        {
            _text = GetComponent<Text>();
            _text.enabled = false;
        }

        public void SetText(string text) => _text.text = text;

        /// <param name="distance">流れた長さ。0で、画面のすぐ下に隠れている</param>
        public void ShowAt(float distance)
        {
            _text.enabled = true;
            _text.rectTransform.anchoredPosition = new Vector2(0f, distance - _screenHeight / 2f - _margin);
        }
    }
}
