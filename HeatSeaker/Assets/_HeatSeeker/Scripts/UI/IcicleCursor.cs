using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 選んでいる項目の下に引く、氷の線。左から右へ凍っていき、右の端から氷柱が伸びる。
    /// 項目は、同じ親の中にあるボタンだけを見る。
    /// </summary>
    public sealed class IcicleCursor : MonoBehaviour
    {
        [SerializeField, Tooltip("線。左の端を軸にして伸ばす")] private RawImage _line;
        [SerializeField, Tooltip("氷柱。上の端を軸にして伸ばす")] private RawImage _icicles;
        [SerializeField, Tooltip("項目の真ん中から、線までの高さ")] private float _below = -36f;
        [SerializeField, Min(0.01f), Tooltip("線が引かれる秒数")] private float _lineSeconds = 0.14f;
        [SerializeField, Min(0.01f), Tooltip("氷柱が伸びる秒数")] private float _icicleSeconds = 0.35f;
        [SerializeField, Min(1f), Tooltip("絵の1ドットの、画面での大きさ。この幅ずつ伸ばして、ドット絵に見せる")] private float _dot = 3f;

        private RectTransform _rect;
        private GameObject _target;
        private float _width;
        private float _time;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _width = _line.rectTransform.sizeDelta.x;
        }

        // 画面を開き直した時も、初めから凍らせる
        private void OnEnable()
        {
            _target = null;
            Draw(0f, 0f);
        }

        private void LateUpdate()
        {
            Follow();
            if (_target == null) return;

            // ポーズ中のように時間が止まっていても動かす
            _time += Time.unscaledDeltaTime;
            Draw(Mathf.Clamp(_time / _lineSeconds, 0f, 1f), Mathf.Clamp((_time - _lineSeconds) / _icicleSeconds, 0f, 1f));
        }

        private void Follow()
        {
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selected == null || selected == _target || selected.transform.parent != transform.parent) return;

            _target = selected;
            _time = 0f;
            _rect.anchoredPosition = new Vector2(_rect.anchoredPosition.x, ((RectTransform)selected.transform).anchoredPosition.y + _below);
        }

        private void Draw(float line, float icicles)
        {
            float drawn = Mathf.Round(_width * line / _dot) * _dot;
            _line.rectTransform.sizeDelta = new Vector2(drawn, _line.rectTransform.sizeDelta.y);
            Rect area = _line.uvRect;
            _line.uvRect = new Rect(area.x, area.y, drawn / _width, area.height);

            // 初めは速く、先が細くなるほどゆっくり伸びる
            float grown = 1f - (1f - icicles) * (1f - icicles);
            float height = _icicles.rectTransform.sizeDelta.y;
            _icicles.rectTransform.localScale = new Vector3(1f, Mathf.Round(height * grown / _dot) * _dot / height, 1f);
        }
    }
}
