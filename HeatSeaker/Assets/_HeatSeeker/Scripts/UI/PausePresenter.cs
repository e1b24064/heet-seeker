using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.UI
{
    /// <summary>Escとポーズ画面の操作を受け取り、ゲームを止めたり、設定を変えたり、タイトルに戻したりする。</summary>
    public sealed class PausePresenter : MonoBehaviour
    {
        [SerializeField] private PauseView _view;
        [SerializeField] private GameFlowRunner _runner;

        private readonly PauseMenu _menu = new PauseMenu();
        private PlayerInputReader _input;

        private void Start()
        {
            _menu.Changed += OnPageChanged;
            _view.ContinueClicked += _menu.Close;
            _view.SettingsClicked += _menu.OpenSettings;
            _view.TitleClicked += _menu.AskReturnToTitle;
            _view.BackClicked += _menu.Back;
            _view.ConfirmClicked += ReturnToTitle;
            _view.VolumeChanged += value => GameSettings.Volume = value;
            _view.SensitivityChanged += value => GameSettings.Sensitivity = value;
            _view.BrightnessChanged += value => GameSettings.Brightness = value;
            _view.Show(PausePage.Closed);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) _menu.Toggle(_runner.CanPause);
        }

        private void OnPageChanged(PausePage page)
        {
            if (page == PausePage.Settings)
                _view.SetValues(GameSettings.Volume, GameSettings.Sensitivity, GameSettings.Brightness);
            _view.Show(page);
            SetPaused(page != PausePage.Closed);
        }

        private void SetPaused(bool isPaused)
        {
            _runner.SetTimeStopped(isPaused);
            // 止まっている間に押したキーで、歩いたり払ったりしないようにする
            if (_input == null) _input = FindObjectOfType<PlayerInputReader>();
            if (_input != null) _input.enabled = !isPaused;
            Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isPaused;
        }

        private void ReturnToTitle()
        {
            _menu.Close();
            // 暗くなるまでの間に、Guestに襲われないよう止めておく。次のシーンで動き始める
            _runner.SetTimeStopped(true);
            _runner.Flow.Quit();
        }
    }
}
