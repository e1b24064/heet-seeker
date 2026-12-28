using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>長押しで飛ばせることを知らせる案内。会話の画面の物と、同じ見た目。</summary>
    public sealed class SkipView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Tooltip("長押しで伸びる線")] private RectTransform _gauge;
        [SerializeField, Range(0f, 1f), Tooltip("押していない時の、案内の濃さ")] private float _alpha = 0.35f;

        /// <param name="ratio">長押しの進み具合。0〜1</param>
        public void Show(float ratio)
        {
            _group.alpha = Mathf.Lerp(_alpha, 1f, ratio * 4f);
            _gauge.localScale = new Vector3(ratio, 1f, 1f);
        }

        public void Hide() => _group.alpha = 0f;
    }
}
