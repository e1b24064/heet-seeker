using System.Linq;
using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.Notes;
using HeatSeeker.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.UI
{
    /// <summary>
    /// タイトルとポーズの画面の操作を受け取り、ゲームを始めたり、止めたり、設定を変えたり、メモを見せたりする。
    /// </summary>
    public sealed class PausePresenter : MonoBehaviour
    {
        [SerializeField] private PauseView _view;
        [SerializeField] private GameFlowRunner _runner;
        [SerializeField] private NotePresenter _notes;
        [SerializeField] private NoteView _noteView;

        private readonly PauseMenu _menu = new PauseMenu();
        private PlayerInputReader _input;

        private void Start()
        {
            _menu.Changed += OnPageChanged;
            _view.StartClicked += StartGame;
            _view.QuitClicked += QuitGame;
            _view.ContinueClicked += _menu.Close;
            _view.NotesClicked += _menu.OpenNotes;
            _view.NoteClicked += _menu.OpenNote;
            _view.SettingsClicked += _menu.OpenSettings;
            _view.TitleClicked += _menu.AskReturnToTitle;
            _view.BackClicked += _menu.Back;
            _view.ConfirmClicked += ReturnToTitle;
            _view.VolumeChanged += value => GameSettings.Volume = value;
            _view.SensitivityChanged += value => GameSettings.Sensitivity = value;
            _view.BrightnessChanged += value => GameSettings.Brightness = value;
            _view.LanguageClicked += SwitchLanguage;
            _noteView.CloseClicked += CloseNote;
            // 時間を止めて読めると、Guestが動く中で読む怖さがなくなる。遊んでいる途中は、拾った時にしか読めない
            _view.RemoveNotesFromPause();
            if (!NoteFeature.IsOn) _view.RemoveNotesFromTitle();
            _view.Show(PausePage.Closed, isAtTitle: false);
        }

        private void Update()
        {
            if (_runner.IsAtTitle && !_menu.IsOpen) _menu.OpenTitle();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                _menu.Toggle(_runner.CanPause && !_notes.IsReading);
        }

        // 館で拾ったメモを閉じるのは、NotePresenterが受け持つ
        private void CloseNote()
        {
            if (_menu.IsOpen) _menu.Back();
        }

        private void OnPageChanged(PausePage page)
        {
            if (page == PausePage.Settings)
                _view.SetValues(GameSettings.Volume, GameSettings.Sensitivity, GameSettings.Brightness);
            if (page == PausePage.Notes)
                _view.SetNotes(_notes.Notes.Select((note, number) => NoteRecord.IsRead(number) ? note.Title : null).ToArray());

            _view.Show(page, _menu.IsAtTitle);
            if (page == PausePage.Note) _noteView.Show(_notes.Notes[_menu.NoteNumber], isAside: false);
            else _noteView.Hide();

            SetPaused(page != PausePage.Closed);
        }

        private void SetPaused(bool isPaused)
        {
            _runner.SetTimeStopped(isPaused && !_menu.IsAtTitle);
            // 止まっている間に押したキーで、歩いたり払ったりしないようにする
            if (_input == null) _input = FindObjectOfType<PlayerInputReader>();
            if (_input != null) _input.enabled = !isPaused;
            Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isPaused;
        }

        private static void SwitchLanguage() =>
            GameSettings.Language = GameSettings.Language == GameLanguage.Japanese ? GameLanguage.English : GameLanguage.Japanese;

        private void StartGame()
        {
            _menu.Close();
            _runner.Flow.Advance();
        }

        private void ReturnToTitle()
        {
            _menu.Close();
            // 暗くなるまでの間に、Guestに襲われないよう止めておく。次のシーンで動き始める
            _runner.SetTimeStopped(true);
            _runner.Flow.Quit();
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
