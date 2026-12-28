using System;
using HeatSeeker.Notes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>メモ1枚を見せる紙。長い文章は、ホイールか上下の矢印キーで送る。</summary>
    public sealed class NoteView : MonoBehaviour
    {
        [SerializeField] private RectTransform _paper;
        [SerializeField] private Text _title;
        [SerializeField] private Text _date;
        [SerializeField, Tooltip("本文が見える範囲")] private RectTransform _window;
        [SerializeField, Tooltip("本文。上の端を基準に動かす")] private Text _body;
        [SerializeField, Tooltip("まだ下に続きがある印")] private GameObject _more;
        [SerializeField] private Button _close;

        [Header("動き")]
        [SerializeField, Tooltip("遊んでいる途中に出す時、画面の真ん中から左右にずらす量。近づくGuestが見えるようにする")]
        private float _sideOffset = -430f;
        [SerializeField, Min(1f), Tooltip("ホイール1目盛りで動く量")] private float _wheelStep = 100f;
        [SerializeField, Min(1f), Tooltip("矢印キーで1秒に動く量")] private float _keySpeed = 700f;

        private float _scroll;
        private float _maxScroll;

        /// <summary>閉じる所を、マウスで押した。</summary>
        public event Action CloseClicked;

        private void Awake() => _close.onClick.AddListener(() => CloseClicked?.Invoke());

        /// <param name="isAside">端に寄せて、館の中も見えるようにするか</param>
        public void Show(Note note, bool isAside)
        {
            _paper.gameObject.SetActive(true);
            _paper.anchoredPosition = new Vector2(isAside ? _sideOffset : 0f, 0f);
            _title.text = note.Title;
            _date.text = note.Date;
            _body.text = note.Body;

            // 文章の長さは、紙を出した後でないと測れない
            _maxScroll = Mathf.Max(0f, _body.preferredHeight - _window.rect.height);
            ScrollTo(0f);
        }

        public void Hide() => _paper.gameObject.SetActive(false);

        private void Update()
        {
            if (_paper.gameObject.activeSelf) ScrollTo(_scroll + ReadScroll());
        }

        // ポーズ中は時間が止まっているので、止まらない方の時間で動かす
        private float ReadScroll()
        {
            float amount = 0f;
            if (Mouse.current != null)
            {
                // ホイールの値の大きさは、マウスやOSで違う。向きだけを使う
                float wheel = Mouse.current.scroll.ReadValue().y;
                if (wheel != 0f) amount -= Mathf.Sign(wheel) * _wheelStep;
            }
            if (Keyboard.current != null)
            {
                if (Keyboard.current.downArrowKey.isPressed) amount += _keySpeed * Time.unscaledDeltaTime;
                if (Keyboard.current.upArrowKey.isPressed) amount -= _keySpeed * Time.unscaledDeltaTime;
            }
            return amount;
        }

        private void ScrollTo(float scroll)
        {
            _scroll = Mathf.Clamp(scroll, 0f, _maxScroll);
            _body.rectTransform.anchoredPosition = new Vector2(0f, _scroll);
            _more.SetActive(_scroll < _maxScroll - 1f);
        }
    }
}
