using System;
using HeatSeeker.Core;
using HeatSeeker.Flow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>
    /// ポーズ画面の見た目。押されたボタンと動かされたつまみを伝えるだけで、何が起きるかは決めない。
    /// マウスでも、矢印キーとEnterでも選べる。
    /// </summary>
    [RequireComponent(typeof(EventSystem))]
    public sealed class PauseView : MonoBehaviour
    {
        [SerializeField, Tooltip("後ろを暗くする板。全部の画面の親")] private GameObject _root;

        [Header("最初の画面")]
        [SerializeField] private GameObject _mainPage;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _title;

        [Header("設定")]
        [SerializeField] private GameObject _settingsPage;
        [SerializeField] private Slider _volume;
        [SerializeField] private Slider _sensitivity;
        [SerializeField] private Slider _brightness;
        [SerializeField] private Button _back;

        [Header("タイトルに戻る確認")]
        [SerializeField] private GameObject _confirmPage;
        [SerializeField] private Button _cancel;
        [SerializeField] private Button _confirm;

        private EventSystem _events;

        public event Action ContinueClicked;
        public event Action SettingsClicked;
        public event Action TitleClicked;
        public event Action BackClicked;
        public event Action ConfirmClicked;
        public event Action<float> VolumeChanged;
        public event Action<float> SensitivityChanged;
        public event Action<float> BrightnessChanged;

        private void Awake()
        {
            _events = GetComponent<EventSystem>();
            SetUpInput();

            _continue.onClick.AddListener(() => ContinueClicked?.Invoke());
            _settings.onClick.AddListener(() => SettingsClicked?.Invoke());
            _title.onClick.AddListener(() => TitleClicked?.Invoke());
            _back.onClick.AddListener(() => BackClicked?.Invoke());
            _cancel.onClick.AddListener(() => BackClicked?.Invoke());
            _confirm.onClick.AddListener(() => ConfirmClicked?.Invoke());

            SetUpSlider(_volume, 0f, 1f, value => VolumeChanged?.Invoke(value));
            SetUpSlider(_sensitivity, GameSettings.MinSensitivity, GameSettings.MaxSensitivity, value => SensitivityChanged?.Invoke(value));
            SetUpSlider(_brightness, GameSettings.MinBrightness, GameSettings.MaxBrightness, value => BrightnessChanged?.Invoke(value));
        }

        /// <summary>画面を切り替える。Closedなら全部隠す。</summary>
        public void Show(PausePage page)
        {
            _root.SetActive(page != PausePage.Closed);
            _mainPage.SetActive(page == PausePage.Main);
            _settingsPage.SetActive(page == PausePage.Settings);
            _confirmPage.SetActive(page == PausePage.ConfirmTitle);

            // キーだけで選べるように、初めの1つを選んでおく。確認では、間違えて押しても戻れる方にする
            _events.SetSelectedGameObject(null);
            Selectable first = FirstOf(page);
            if (first != null) _events.SetSelectedGameObject(first.gameObject);
        }

        /// <summary>つまみを今の設定に合わせる。</summary>
        public void SetValues(float volume, float sensitivity, float brightness)
        {
            _volume.SetValueWithoutNotify(volume);
            _sensitivity.SetValueWithoutNotify(sensitivity);
            _brightness.SetValueWithoutNotify(brightness);
        }

        private Selectable FirstOf(PausePage page)
        {
            switch (page)
            {
                case PausePage.Main: return _continue;
                case PausePage.Settings: return _volume;
                case PausePage.ConfirmTitle: return _cancel;
                default: return null;
            }
        }

        private void SetUpInput()
        {
            var module = gameObject.AddComponent<InputSystemUIInputModule>();
            // 決まった操作（マウス、矢印キー、Enter）を入れてから動かし始める
            module.enabled = false;
            module.AssignDefaultActions();
            module.enabled = true;
        }

        private static void SetUpSlider(Slider slider, float min, float max, Action<float> onChanged)
        {
            slider.minValue = min;
            slider.maxValue = max;
            slider.onValueChanged.AddListener(value => onChanged(value));
        }
    }
}
