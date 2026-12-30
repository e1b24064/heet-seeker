using System;
using HeatSeeker.Notes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>メモ1枚を見せる紙。長い文章は、W・Sキー、ホイール、上下の矢印キー、右のつまみで送る。</summary>
    public sealed class NoteView : MonoBehaviour
    {
        [SerializeField] private RectTransform _paper;
        [SerializeField] private Text _title;
        [SerializeField] private Text _date;
        [SerializeField, Tooltip("本文が見える範囲")] private RectTransform _window;
        [SerializeField, Tooltip("本文。上の端を基準に動かす")] private Text _body;
        [SerializeField, Tooltip("まだ下に続きがある印")] private GameObject _more;
        [SerializeField, Tooltip("右のつまみ。上の端が0、下の端が1")] private Scrollbar _scrollbar;
        [SerializeField] private Button _close;

        [Header("動き")]
        [SerializeField, Tooltip("遊んでいる途中に出す時、画面の真ん中から左右にずらす量。近づくGuestが見えるようにする")]
        private float _sideOffset = -430f;
        [SerializeField, Min(1f), Tooltip("ホイール1目盛りで動く量")] private float _wheelStep = 100f;
        [SerializeField, Min(1f), Tooltip("W・Sか矢印のキーで、1秒に動く量")] private float _keySpeed = 700f;

        // 長い文章でも、つまみを押しやすい大きさにする
        private const float MinHandleSize = 0.1f;

        private float _scroll;
        private float _maxScroll;
        // 歩きながら拾った時に、押したままのWで送られないよう、一度離すまで待つ
        private bool _waitsForRelease;

        /// <summary>閉じる所を、マウスで押した。</summary>
        public event Action CloseClicked;

        private void Awake()
        {
            _close.onClick.AddListener(() => CloseClicked?.Invoke());
            _scrollbar.onValueChanged.AddListener(value => ScrollTo(value * _maxScroll));
        }

        /// <param name="isAside">端に寄せて、館の中も見えるようにするか</param>
        public void Show(Note note, bool isAside)
        {
            _paper.gameObject.SetActive(true);
            _paper.anchoredPosition = new Vector2(isAside ? _sideOffset : 0f, 0f);
            _title.text = note.Title;
            _date.text = note.Date;
            _body.text = note.Body;

            // 文章の長さは、紙を出した後でないと測れない
            float length = _body.preferredHeight;
            // 高さが0のままだと、枠の外にあると見なされて、1文字も描かれない
            _body.rectTransform.sizeDelta = new Vector2(0f, length);
            _maxScroll = Mathf.Max(0f, length - _window.rect.height);
            _scrollbar.gameObject.SetActive(_maxScroll > 0f);
            if (_maxScroll > 0f) _scrollbar.size = Mathf.Max(MinHandleSize, _window.rect.height / length);
            _waitsForRelease = true;
            ScrollTo(0f);
        }

        public void Hide() => _paper.gameObject.SetActive(false);

        private void Update()
        {
            if (!_paper.gameObject.activeSelf) return;

            // つまみを選んだままだと、キーを押した時に、つまみも別に動いてしまう
            EventSystem events = EventSystem.current;
            if (events.currentSelectedGameObject == _scrollbar.gameObject) events.SetSelectedGameObject(null);
            ScrollTo(_scroll + ReadScroll());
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
                bool isDown = Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed;
                bool isUp = Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed;
                if (!isDown && !isUp) _waitsForRelease = false;
                if (isDown && !_waitsForRelease) amount += _keySpeed * Time.unscaledDeltaTime;
                if (isUp && !_waitsForRelease) amount -= _keySpeed * Time.unscaledDeltaTime;
            }
            return amount;
        }

        private void ScrollTo(float scroll)
        {
            _scroll = Mathf.Clamp(scroll, 0f, _maxScroll);
            _body.rectTransform.anchoredPosition = new Vector2(0f, _scroll);
            if (_maxScroll > 0f) _scrollbar.SetValueWithoutNotify(_scroll / _maxScroll);
            _more.SetActive(_scroll < _maxScroll - 1f);
        }
    }
}
