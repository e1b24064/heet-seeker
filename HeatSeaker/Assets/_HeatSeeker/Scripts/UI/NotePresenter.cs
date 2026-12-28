using System.Collections.Generic;
using HeatSeeker.Audio;
using HeatSeeker.Flow;
using HeatSeeker.Notes;
using HeatSeeker.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 館でメモを拾った時に、紙を出す。時間は止めず、Playerは見回すことしかできない。
    /// 捕まるか凍えるか、歩き出すと閉じる。
    /// </summary>
    // 閉じるためのEscでポーズ画面まで開かないように、PausePresenterより後に動かす
    [DefaultExecutionOrder(10)]
    public sealed class NotePresenter : MonoBehaviour
    {
        [SerializeField, Tooltip("今の言語のメモ。Data/Notes_（言語）を入れる")] private TextAsset _texts;
        [SerializeField] private NoteView _view;
        [SerializeField] private GameFlowRunner _runner;

        private IReadOnlyList<Note> _notes;
        private PlayerInputReader _input;
        private PlayerCapture _capture;
        private int _openedFrame;

        /// <summary>全部のメモ。読んでいない物も含む。</summary>
        public IReadOnlyList<Note> Notes
        {
            get
            {
                if (_notes == null) _notes = NoteBook.Parse(_texts.text);
                return _notes;
            }
        }

        /// <summary>館で拾ったメモを読んでいる途中か。</summary>
        public bool IsReading { get; private set; }

        private void Start() => _view.Hide();

        private void OnEnable() => WorldNote.PickedUp += Open;

        private void OnDisable() => WorldNote.PickedUp -= Open;

        private void Open(int number)
        {
            _input = FindObjectOfType<PlayerInputReader>();
            _capture = _input.GetComponent<PlayerCapture>();
            _input.IsReading = true;
            IsReading = true;
            _openedFrame = Time.frameCount;
            SoundPlayer.Play(SoundNames.NoteOpen);
            _view.Show(Notes[number], isAside: true);
        }

        private void Update()
        {
            // 拾った時に押したEで、すぐに閉じないようにする
            if (IsReading && Time.frameCount != _openedFrame && ShouldClose()) Close();
        }

        private bool ShouldClose() =>
            _input == null || !_runner.CanPause || _capture.IsCaught || _capture.IsFrozen || _input.WasStopReadingPressed
            || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);

        private void Close()
        {
            IsReading = false;
            SoundPlayer.Play(SoundNames.NoteClose);
            if (_input != null) _input.IsReading = false;
            _view.Hide();
        }
    }
}
