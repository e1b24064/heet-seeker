using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Flow
{
    /// <summary>
    /// ゲームの段階に合わせて、画面を暗くし、シーンを読み込む。シーンをまたいで1つだけ残る。
    /// どのシーンから再生しても動くように、始まる前に自分で現れる。
    /// </summary>
    public sealed class GameFlowRunner : MonoBehaviour
    {
        private const string PrefabName = "GameFlow";

        [Header("シーンの名前")]
        [SerializeField] private string _titleScene = "Title";
        [SerializeField] private string _introScene = "Intro";
        [SerializeField, Tooltip("館。本物の館ができたら差し替える")] private string _mansionScene = "DarkRoom";
        [SerializeField] private string _endingScene = "Ending";

        [Header("画面")]
        [SerializeField, Tooltip("画面全体を覆う1枚")] private Image _cover;
        [SerializeField, Tooltip("GAME OVERの表示")] private GameObject _gameOver;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.8f;
        [SerializeField, Min(0.01f), Tooltip("脱出した時に、白くなる秒数")] private float _escapeFadeSeconds = 2.5f;

        private bool _isChanging;
        private float _coverAmount;
        private SoundLoop _titleSound;
        private SoundLoop _endingSound;

        /// <summary>今動いているもの。プレハブがない時はnull。</summary>
        public static GameFlowRunner Current { get; private set; }

        public GameFlow Flow { get; private set; }

        /// <summary>遊んでいる途中で、止めてもよい時か。</summary>
        public bool CanPause => Flow != null && Flow.Phase == GamePhase.Playing && !_isChanging;

        /// <summary>タイトルで、メニューを選べる時か。</summary>
        public bool IsAtTitle => Flow != null && Flow.Phase == GamePhase.Title && !_isChanging;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Appear()
        {
            var prefab = Resources.Load<GameFlowRunner>(PrefabName);
            if (prefab == null) return;

            Current = Instantiate(prefab);
            DontDestroyOnLoad(Current.gameObject);
        }

        // 最初のシーンが読み込まれた後に呼ばれる
        private void Start()
        {
            Flow = new GameFlow(PhaseOf(SceneManager.GetActiveScene().name));
            Flow.Changed += OnChanged;
            _gameOver.SetActive(false);
            _titleSound = SoundPlayer.CreateLoop(SoundNames.TitleLoop, transform);
            _titleSound.FadeIn = 3f;
            _endingSound = SoundPlayer.CreateLoop(SoundNames.EndingMusic, transform, isLoop: false);
            PlaySoundOf(Flow.Phase);
            Cover(Color.black, 0f);
        }

        private void OnEnable() => GameSettings.Changed += UpdateVolume;

        private void OnDisable() => GameSettings.Changed -= UpdateVolume;

        /// <summary>時間と音を、止めるか進める。</summary>
        public void SetTimeStopped(bool isStopped)
        {
            Time.timeScale = isStopped ? 0f : 1f;
            AudioListener.pause = isStopped;
        }

        private void Update()
        {
            // タイトルではメニューで選んでもらい、導入は会話が終わってから進む
            if (_isChanging || (Flow.Phase != GamePhase.Frozen && Flow.Phase != GamePhase.Escaped)) return;
            if (Keyboard.current == null || !Keyboard.current.anyKey.wasPressedThisFrame) return;

            SoundPlayer.Play(SoundNames.Submit);
            Flow.Advance();
        }

        private GamePhase PhaseOf(string sceneName)
        {
            if (sceneName == _titleScene) return GamePhase.Title;
            if (sceneName == _introScene) return GamePhase.Intro;
            if (sceneName == _endingScene) return GamePhase.Escaped;
            // 確認用のシーンも、館と同じように遊べるようにする
            return GamePhase.Playing;
        }

        private void OnChanged(GamePhase phase) => StartCoroutine(Change(phase));

        private IEnumerator Change(GamePhase phase)
        {
            _isChanging = true;

            bool isEscaping = phase == GamePhase.Escaped;
            // GAME OVERの後は、もう真っ暗になっている
            if (!_gameOver.activeSelf)
                yield return Fade(isEscaping ? Color.white : Color.black, 0f, 1f, isEscaping ? _escapeFadeSeconds : _fadeSeconds);

            _gameOver.SetActive(phase == GamePhase.Frozen);
            if (phase == GamePhase.Frozen) SoundPlayer.Play(SoundNames.GameOver);
            PlaySoundOf(phase);
            if (phase != GamePhase.Frozen)
            {
                yield return SceneManager.LoadSceneAsync(SceneOf(phase));
                // ポーズからタイトルに戻る時は、止めたまま暗くして、次のシーンで動かし始める
                SetTimeStopped(false);
                yield return Fade(_cover.color, 1f, 0f, _fadeSeconds);
            }

            _isChanging = false;
        }

        private void PlaySoundOf(GamePhase phase)
        {
            _titleSound.Level = phase == GamePhase.Title ? 1f : 0f;
            _endingSound.Level = phase == GamePhase.Escaped ? 1f : 0f;
        }

        private string SceneOf(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.Title: return _titleScene;
                case GamePhase.Intro: return _introScene;
                case GamePhase.Escaped: return _endingScene;
                default: return _mansionScene;
            }
        }

        private IEnumerator Fade(Color color, float from, float to, float seconds)
        {
            for (float elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
            {
                Cover(color, Mathf.Lerp(from, to, elapsed / seconds));
                yield return null;
            }
            Cover(color, to);
        }

        // 画面が見えなくなるのに合わせて、音も消す
        private void Cover(Color color, float amount)
        {
            color.a = amount;
            _cover.color = color;
            _cover.enabled = amount > 0f;
            _coverAmount = amount;
            UpdateVolume();
        }

        private void UpdateVolume() => AudioListener.volume = (1f - _coverAmount) * GameSettings.Volume;
    }
}
