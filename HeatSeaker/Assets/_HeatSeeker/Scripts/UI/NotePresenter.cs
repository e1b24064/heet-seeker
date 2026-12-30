using System.Collections.Generic;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.Notes;
using HeatSeeker.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 館でメモを拾った時に、紙を出す。体温は減らないが、Guestは動き続ける。
    /// つまみを押せるようにマウスの矢印を出すので、その間は見回せない。
    /// 捕まるか凍えるか、走り出すと閉じる。
    /// </summary>
    // 閉じるためのEscでポーズ画面まで開かないように、PausePresenterより後に動かす
    [DefaultExecutionOrder(10)]
    public sealed class NotePresenter : MonoBehaviour
    {
        [SerializeField, Tooltip("Data/Notes_Japaneseを入れる")] private TextAsset _japanese;
        [SerializeField, Tooltip("Data/Notes_Englishを入れる。順番と枚数は、日本語と同じにする")] private TextAsset _english;
        [SerializeField] private NoteView _view;
        [SerializeField] private GameFlowRunner _runner;

        private IReadOnlyList<Note> _japaneseNotes;
        private IReadOnlyList<Note> _englishNotes;
        private PlayerInputReader _input;
        private PlayerCapture _capture;
        private int _openedFrame;

        /// <summary>選んでいる言語の、全部のメモ。読んでいない物も含む。</summary>
        public IReadOnlyList<Note> Notes
        {
            get
            {
                if (GameSettings.Language == GameLanguage.Japanese) return Read(_japanese, ref _japaneseNotes);
                return Read(_english, ref _englishNotes);
            }
        }

        /// <summary>館で拾ったメモを読んでいる途中か。</summary>
        public bool IsReading { get; private set; }

        private static IReadOnlyList<Note> Read(TextAsset texts, ref IReadOnlyList<Note> notes)
        {
            if (notes == null) notes = NoteBook.Parse(texts.text);
            return notes;
        }

        private void Start() => _view.Hide();

        private void OnEnable()
        {
            WorldNote.PickedUp += Open;
            _view.CloseClicked += CloseIfReading;
        }

        private void OnDisable()
        {
            WorldNote.PickedUp -= Open;
            _view.CloseClicked -= CloseIfReading;
        }

        private void Open(int number)
        {
            _input = FindObjectOfType<PlayerInputReader>();
            _capture = _input.GetComponent<PlayerCapture>();
            _input.IsReading = true;
            IsReading = true;
            _openedFrame = Time.frameCount;
            SetCursor(isShown: true);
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

        private void CloseIfReading()
        {
            if (IsReading) Close();
        }

        private void Close()
        {
            IsReading = false;
            SetCursor(isShown: false);
            SoundPlayer.Play(SoundNames.NoteClose);
            if (_input != null) _input.IsReading = false;
            _view.Hide();
        }

        private static void SetCursor(bool isShown)
        {
            Cursor.lockState = isShown ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isShown;
        }
    }
}
