using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Records;
using UnityEngine;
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
        [SerializeField, Tooltip("GAME OVERの「どれかのキーを押す」。押せるようになってから出す")] private GameObject _gameOverHint;
        [SerializeField, Min(0f), Tooltip("GAME OVERを出してから、押せるようになるまで。死ぬ直前の連打で、すぐ閉じないようにする")] private float _gameOverSeconds = 1f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.8f;

        private bool _isChanging;
        private float _coverAmount;
        private float _silence;
        private SoundLoop _titleSound;

        /// <summary>今動いているもの。プレハブがない時はnull。</summary>
        public static GameFlowRunner Current { get; private set; }

        public GameFlow Flow { get; private set; }

        /// <summary>画面を暗くして、シーンを替えている途中か。</summary>
        public bool IsChanging => _isChanging;

        /// <summary>遊んでいる途中で、止めてもよい時か。</summary>
        public bool CanPause => Flow != null && Flow.Phase == GamePhase.Playing && !_isChanging && !IsDying;

        /// <summary>死ぬ場面を見せている途中か。終わったら、自分で元に戻る。</summary>
        public bool IsDying { get; set; }

        /// <summary>タイトルで、メニューを選べる時か。</summary>
        public bool IsAtTitle => Flow != null && Flow.Phase == GamePhase.Title && !_isChanging;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Appear()
        {
            var prefab = Resources.Load<GameFlowRunner>(PrefabName);
            if (prefab == null) return;

            Current = Instantiate(prefab);
            DontDestroyOnLoad(Current.gameObject);
            Current.AddStandbyCamera();
        }

        // シーンが替わる間は、どのシーンのカメラもない瞬間がある。いつも一番後ろに、真っ黒を映しておく
        private void AddStandbyCamera()
        {
            var standby = new GameObject("StandbyCamera").AddComponent<Camera>();
            standby.transform.SetParent(transform, false);
            standby.depth = -100f;
            standby.cullingMask = 0;
            standby.clearFlags = CameraClearFlags.SolidColor;
            standby.backgroundColor = Color.black;
        }

        // 最初のシーンが読み込まれた後に呼ばれる
        private void Start()
        {
            Flow = new GameFlow(PhaseOf(SceneManager.GetActiveScene().name));
            Flow.Changed += OnChanged;
            _gameOver.SetActive(false);
            _titleSound = SoundPlayer.CreateLoop(SoundNames.TitleLoop, transform);
            _titleSound.FadeIn = 3f;
            PlaySoundOf(Flow.Phase);
            Cover(0f);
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
            // タイトル、導入、エンディングは、それぞれの画面が自分で進める
            if (_isChanging || Flow.Phase != GamePhase.Frozen) return;
            if (!AnyPress.WasPressedThisFrame) return;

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

            // GAME OVERの後と、死ぬ場面の後は、もう真っ暗になっている
            if (!_gameOver.activeSelf && _coverAmount < 1f) yield return Fade(0f, 1f);
            Cover(1f);
            IsDying = false;

            _gameOver.SetActive(phase == GamePhase.Frozen);
            PlaySoundOf(phase);
            if (phase == GamePhase.Intro)
            {
                // 別の人が、続けて遊び始めることがある
                Murmur.Forget();
                RecordFile.StartNew();
            }
            if (phase == GamePhase.Frozen)
            {
                SoundPlayer.Play(SoundNames.GameOver);
                _gameOverHint.SetActive(false);
                yield return new WaitForSecondsRealtime(_gameOverSeconds);
                _gameOverHint.SetActive(true);
            }
            else
            {
                yield return SceneManager.LoadSceneAsync(SceneOf(phase));
                // ポーズからタイトルに戻る時は、止めたまま暗くして、次のシーンで動かし始める
                SetTimeStopped(false);
                yield return Fade(1f, 0f);
            }

            _isChanging = false;
        }

        private void PlaySoundOf(GamePhase phase)
        {
            _titleSound.Level = phase == GamePhase.Title ? 1f : 0f;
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

        private IEnumerator Fade(float from, float to)
        {
            for (float elapsed = 0f; elapsed < _fadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                Cover(Mathf.Lerp(from, to, elapsed / _fadeSeconds));
                yield return null;
            }
            Cover(to);
        }

        /// <summary>場面の途中で、画面を暗くする。1を渡したままにすると、次の画面へそのまま続く。</summary>
        /// <param name="amount">0で全部見えて、1で真っ暗</param>
        /// <param name="silence">0で普段の音、1で無音</param>
        public void Darken(float amount, float silence)
        {
            Cover(amount);
            _silence = silence;
            UpdateVolume();
        }

        // 画面が見えなくなるのに合わせて、音も消す
        private void Cover(float amount)
        {
            _cover.color = new Color(0f, 0f, 0f, amount);
            _cover.enabled = amount > 0f;
            _coverAmount = amount;
            _silence = amount;
            UpdateVolume();
        }

        private void UpdateVolume() => AudioListener.volume = (1f - _silence) * GameSettings.Volume;
    }
}
