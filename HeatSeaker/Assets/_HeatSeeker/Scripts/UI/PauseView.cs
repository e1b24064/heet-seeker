using System;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Flow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>
    /// タイトルとポーズの画面の見た目。押されたボタンと動かされたつまみを伝えるだけで、何が起きるかは決めない。
    /// マウスでも、矢印キーとEnterでも選べる。
    /// </summary>
    [RequireComponent(typeof(EventSystem))]
    public sealed class PauseView : MonoBehaviour
    {
        [SerializeField, Tooltip("後ろを暗くする板。全部の画面の親")] private GameObject _root;

        [SerializeField, Tooltip("後ろを暗くする板の色")] private Image _backdrop;

        [Header("タイトル")]
        [SerializeField] private GameObject _titlePage;
        [SerializeField] private Button _start;
        [SerializeField] private Button _titleNotes;
        [SerializeField] private Button _titleSettings;
        [SerializeField] private Button _quit;

        [Header("ポーズの最初の画面")]
        [SerializeField] private GameObject _mainPage;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _notes;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _title;

        [Header("設定")]
        [SerializeField] private GameObject _settingsPage;
        [SerializeField] private Slider _volume;
        [SerializeField] private Slider _sensitivity;
        [SerializeField] private Slider _brightness;
        [SerializeField, Tooltip("押すたびに、次の言語に替わる")] private Button _language;
        [SerializeField] private Button _back;

        [Header("タイトルに戻る確認")]
        [SerializeField] private GameObject _confirmPage;
        [SerializeField] private Button _cancel;
        [SerializeField] private Button _confirm;

        [Header("メモの一覧")]
        [SerializeField] private GameObject _notesPage;
        [SerializeField, Tooltip("メモの順番に並べる")] private Button[] _noteButtons;
        [SerializeField] private Button _notesBack;

        private EventSystem _events;
        private GameObject _selected;

        public event Action StartClicked;
        public event Action QuitClicked;
        public event Action ContinueClicked;
        public event Action NotesClicked;
        /// <summary>押されたメモの番号。0から数える。</summary>
        public event Action<int> NoteClicked;
        public event Action SettingsClicked;
        public event Action TitleClicked;
        public event Action BackClicked;
        public event Action ConfirmClicked;
        public event Action<float> VolumeChanged;
        public event Action<float> SensitivityChanged;
        public event Action<float> BrightnessChanged;
        public event Action LanguageClicked;

        private void Awake()
        {
            _events = GetComponent<EventSystem>();
            SetUpInput();

            Listen(_start, () => StartClicked?.Invoke());
            Listen(_titleNotes, () => NotesClicked?.Invoke());
            Listen(_titleSettings, () => SettingsClicked?.Invoke());
            Listen(_quit, () => QuitClicked?.Invoke());
            Listen(_continue, () => ContinueClicked?.Invoke());
            Listen(_notes, () => NotesClicked?.Invoke());
            Listen(_settings, () => SettingsClicked?.Invoke());
            Listen(_title, () => TitleClicked?.Invoke());
            // 言語の項目を足す前のプレハブでは、空になっている
            if (_language != null) Listen(_language, () => LanguageClicked?.Invoke());
            Listen(_back, () => BackClicked?.Invoke());
            Listen(_cancel, () => BackClicked?.Invoke());
            Listen(_confirm, () => ConfirmClicked?.Invoke());

            Listen(_notesBack, () => BackClicked?.Invoke());
            for (int i = 0; i < _noteButtons.Length; i++)
            {
                int number = i;
                Listen(_noteButtons[i], () => NoteClicked?.Invoke(number));
            }

            SetUpSlider(_volume, 0f, 1f, value => VolumeChanged?.Invoke(value));
            SetUpSlider(_sensitivity, GameSettings.MinSensitivity, GameSettings.MaxSensitivity, value => SensitivityChanged?.Invoke(value));
            SetUpSlider(_brightness, GameSettings.MinBrightness, GameSettings.MaxBrightness, value => BrightnessChanged?.Invoke(value));
        }

        /// <summary>タイトルから、メモを開く項目をなくす。空いた所は、下の項目を繰り上げて詰める。</summary>
        public void RemoveNotesFromTitle() => Remove(_titleNotes, _titleSettings, _quit);

        /// <summary>ポーズから、メモを開く項目をなくす。</summary>
        public void RemoveNotesFromPause() => Remove(_notes, _settings, _title);

        /// <param name="below">消す項目の下にある項目。上から順に渡す</param>
        private static void Remove(Button removed, params Button[] below)
        {
            var rect = (RectTransform)removed.transform;
            float height = rect.anchoredPosition.y;
            foreach (Button button in below)
            {
                var next = (RectTransform)button.transform;
                float old = next.anchoredPosition.y;
                next.anchoredPosition = new Vector2(next.anchoredPosition.x, height);
                height = old;
            }
            removed.gameObject.SetActive(false);
        }

        /// <summary>画面を切り替える。Closedなら全部隠す。</summary>
        /// <param name="isAtTitle">タイトルから開いているか</param>
        public void Show(PausePage page, bool isAtTitle)
        {
            _root.SetActive(page != PausePage.Closed);
            _backdrop.color = new Color(0f, 0f, 0f, BackdropAlpha(page, isAtTitle));
            _titlePage.SetActive(page == PausePage.Title);
            _mainPage.SetActive(page == PausePage.Main);
            _settingsPage.SetActive(page == PausePage.Settings);
            _confirmPage.SetActive(page == PausePage.ConfirmTitle);
            _notesPage.SetActive(page == PausePage.Notes);

            // キーだけで選べるように、初めの1つを選んでおく。確認では、間違えて押しても戻れる方にする
            _events.SetSelectedGameObject(null);
            Selectable first = FirstOf(page);
            if (first != null) _events.SetSelectedGameObject(first.gameObject);
            // 画面が開いた時の、初めの1つでは鳴らさない
            _selected = _events.currentSelectedGameObject;
        }

        private void Update()
        {
            GameObject selected = _events.currentSelectedGameObject;
            if (selected == _selected) return;

            _selected = selected;
            if (selected != null) SoundPlayer.Play(SoundNames.MenuMove);
        }

        /// <summary>つまみを今の設定に合わせる。</summary>
        public void SetValues(float volume, float sensitivity, float brightness)
        {
            _volume.SetValueWithoutNotify(volume);
            _sensitivity.SetValueWithoutNotify(sensitivity);
            _brightness.SetValueWithoutNotify(brightness);
        }

        /// <summary>メモの一覧に、題名を並べる。</summary>
        /// <param name="titles">メモの順番に並べた題名。まだ見つけていない物はnull</param>
        public void SetNotes(string[] titles)
        {
            for (int i = 0; i < _noteButtons.Length; i++)
            {
                string title = i < titles.Length ? titles[i] : null;
                _noteButtons[i].gameObject.SetActive(i < titles.Length);
                _noteButtons[i].interactable = title != null;
                _noteButtons[i].GetComponent<Text>().text = $"{i + 1}.  {title ?? "? ? ?"}";
            }
        }

        // タイトルの奥の画面では、後ろの題名が文字と重ならないように隠す
        private static float BackdropAlpha(PausePage page, bool isAtTitle)
        {
            if (!isAtTitle) return 0.78f;
            return page == PausePage.Title ? 0f : 1f;
        }

        private Selectable FirstOf(PausePage page)
        {
            switch (page)
            {
                case PausePage.Title: return _start;
                case PausePage.Main: return _continue;
                case PausePage.Notes: return _notesBack;
                case PausePage.Settings: return _volume;
                case PausePage.ConfirmTitle: return _cancel;
                default: return null;
            }
        }

        private static void Listen(Button button, Action onClicked)
        {
            button.onClick.AddListener(() =>
            {
                SoundPlayer.Play(SoundNames.Submit);
                onClicked();
            });
        }

        private void SetUpInput()
        {
            var module = gameObject.AddComponent<InputSystemUIInputModule>();
            // 決まった操作（マウス、矢印キー、Enter）を入れてから動かし始める
            module.enabled = false;
            module.AssignDefaultActions();
            // 何もない所を押しても、選んでいる物が外れないようにする
            module.deselectOnBackgroundClick = false;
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
