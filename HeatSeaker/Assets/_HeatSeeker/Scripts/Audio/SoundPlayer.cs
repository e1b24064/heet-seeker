using System.Collections.Generic;
using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatSeeker.Audio
{
    /// <summary>
    /// 音を鳴らす、ただ1つの入口。名前を渡すと、一覧の設定どおりに鳴らす。
    /// 一覧や素材がない時は、何も鳴らさないだけで、ゲームは止まらない。
    /// </summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const string CatalogName = "Sounds";
        private const int OneShotCount = 20;
        private const int ScreenCount = 3;
        private const float NearDistance = 1.2f;
        private const float BehindVolume = 0.6f;
        private const float ReturnSeconds = 0.3f;

        private static SoundPlayer _current;
        private static float _muffling;

        private readonly List<SoundSource> _oneShots = new List<SoundSource>();
        private readonly List<SoundSource> _screens = new List<SoundSource>();
        private SoundCatalog _catalog;
        private SoundSource _front;

        /// <summary>周りの音のこもり具合。0で普通、1で一番こもる。</summary>
        public static float Muffling
        {
            get => _muffling;
            set => _muffling = Mathf.Clamp(value, 0f, 1f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Appear()
        {
            _muffling = 0f;
            var catalog = Resources.Load<SoundCatalog>(CatalogName);
            if (catalog == null)
            {
                Debug.LogWarning("音の一覧がない。メニューの「HeatSeeker/音を付ける」で作る");
                return;
            }

            _current = new GameObject("SoundPlayer").AddComponent<SoundPlayer>();
            _current.SetUp(catalog);
            DontDestroyOnLoad(_current.gameObject);
        }

        private void SetUp(SoundCatalog catalog)
        {
            _catalog = catalog;
            for (int i = 0; i < OneShotCount; i++) _oneShots.Add(SoundSource.Create(transform));
            for (int i = 0; i < ScreenCount; i++) _screens.Add(SoundSource.Create(transform));
        }

        private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

        private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Muffling = 0f;
            foreach (SoundSource source in _oneShots) source.Stop();

            var listener = FindObjectOfType<AudioListener>();
            if (listener != null && listener.GetComponent<SoundLimiter>() == null)
                listener.gameObject.AddComponent<SoundLimiter>();
        }

        /// <summary>場所に関係なく、1回鳴らす。</summary>
        /// <param name="level">一覧の大きさに掛ける倍率。0〜1</param>
        public static void Play(string soundName, float level = 1f) => PlayAt(soundName, Vector3.zero, level, isPlaced: false);

        /// <summary>1回鳴らし、鳴り終わるまで、1回だけ鳴る他の音を下げる。埋もれると困る声に使う。</summary>
        public static void PlayInFront(string soundName)
        {
            SoundSource source = PlayAt(soundName, Vector3.zero, 1f, isPlaced: false);
            if (source != null) _current._front = source;
        }

        /// <summary>その場所から、1回鳴らす。</summary>
        public static void PlayAt(string soundName, Vector3 position, float level = 1f) =>
            PlayAt(soundName, position, level, isPlaced: true);

        /// <summary>くり返す音や、途中で止める音を作る。初めは鳴っていない。</summary>
        /// <param name="parent">この場所から鳴り、これが消えると一緒に消える</param>
        public static SoundLoop CreateLoop(string soundName, Transform parent, bool isLoop = true)
        {
            SoundSource source = SoundSource.Create(parent);
            var loop = source.gameObject.AddComponent<SoundLoop>();
            loop.SetUp(source, Find(soundName), isLoop);
            return loop;
        }

        /// <summary>鳴らす間隔や重ね方を、自分で決めたい時の音源を作る。</summary>
        public static SoundSource CreateSource(Transform parent) => SoundSource.Create(parent);

        /// <summary>一覧から探す。なければnull。</summary>
        public static Sound Find(string soundName) => _current == null ? null : _current._catalog.Find(soundName);

        /// <summary>種類の音量まで掛けた大きさ。</summary>
        public static float VolumeOf(Sound sound) => _current == null ? 0f : _current._catalog.VolumeOf(sound);

        private static SoundSource PlayAt(string soundName, Vector3 position, float level, bool isPlaced)
        {
            Sound sound = Find(soundName);
            if (sound == null) return null;

            // 画面の音は、ポーズ中と真っ暗な間も鳴る。止まっている音の席を取らないよう、分けておく
            bool isScreen = sound.Kind == SoundKind.Screen;
            SoundSource source = PickSource(isScreen ? _current._screens : _current._oneShots);
            source.transform.position = position;
            source.Play(sound, level, isPlaced);
            return source;
        }

        /// <summary>前に出した音がある間、他の音に掛ける大きさ。終わりぎわに、滑らかに元へ戻る。</summary>
        internal static float VolumeBehind(SoundSource source)
        {
            if (_current == null || _current._front == null || _current._front == source) return 1f;

            float left = _current._front.EndTime - Time.time;
            return Mathf.Lerp(1f, BehindVolume, left / ReturnSeconds);
        }

        // 空いている物がなければ、一番早く鳴り終わる物を使う
        private static SoundSource PickSource(List<SoundSource> sources)
        {
            SoundSource best = sources[0];
            foreach (SoundSource source in sources)
                if (source.EndTime < best.EndTime) best = source;
            return best;
        }

        /// <summary>場所から鳴る時に、大きさが変わらない距離（m）。</summary>
        internal static float Near => NearDistance;

        /// <summary>画面の音は全体の音量に従わないので、自分で掛ける。</summary>
        internal static float ScreenVolume => GameSettings.Volume;
    }
}
