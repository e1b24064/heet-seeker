using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// Guestの声と、寒さで顎がガクガク鳴る音。今している行動に合わせて、間を空けながら鳴らす。
    /// 頭の場所から鳴るので、見えなくても方向と距離が分かる。
    /// </summary>
    [RequireComponent(typeof(GuestBrain), typeof(GuestHead))]
    public sealed class GuestVoice : MonoBehaviour
    {
        [Header("セリフ")]
        [SerializeField, Tooltip("彷徨っている時の独り言")] private AudioClip[] _wanderLines = Array.Empty<AudioClip>();
        [SerializeField, Tooltip("怪しんで探している時")] private AudioClip[] _searchLines = Array.Empty<AudioClip>();
        [SerializeField, Tooltip("暖炉の前で震えている時")] private AudioClip[] _warmLines = Array.Empty<AudioClip>();
        [SerializeField, Tooltip("見つけた瞬間に、一言だけ")] private AudioClip[] _spotLines = Array.Empty<AudioClip>();
        [SerializeField, Tooltip("捕まえて目が合っている時に、一言だけ")] private AudioClip[] _grabLines = Array.Empty<AudioClip>();
        [SerializeField, Range(0f, 1f)] private float _lineVolume = 0.8f;
        [SerializeField, Tooltip("独り言の間隔（秒）。xが最短、yが最長")]
        private Vector2 _wanderGap = new Vector2(7f, 16f);
        [SerializeField, Tooltip("怪しんでいる時の間隔（秒）")]
        private Vector2 _searchGap = new Vector2(3f, 5f);
        [SerializeField, Tooltip("暖炉の前での間隔（秒）")]
        private Vector2 _warmGap = new Vector2(3f, 7f);
        [SerializeField, Min(0f), Tooltip("捕まえてから、ささやくまでの秒数。衝撃の音が切れて、静かになった直後にする")]
        private float _whisperDelay = 1.35f;
        [SerializeField, Range(0f, 1f), Tooltip("見つけた時に、声を出す割合。いつも言うと慣れてしまう")]
        private float _spotChance = 0.6f;

        [Header("顎の震え（xとyは、次に鳴るまでの最短と最長の秒数。zは大きさ）")]
        [SerializeField] private AudioClip[] _jaw = Array.Empty<AudioClip>();
        [SerializeField] private Vector3 _jawWander = new Vector3(1.2f, 4f, 0.4f);
        [SerializeField] private Vector3 _jawSearch = new Vector3(0.8f, 2.2f, 0.45f);
        [SerializeField] private Vector3 _jawWarmHands = new Vector3(0.05f, 0.35f, 0.85f);
        [SerializeField] private Vector3 _jawGrab = new Vector3(0.05f, 0.4f, 0.9f);
        [SerializeField] private Vector3 _jawStunned = new Vector3(0f, 0.15f, 1f);

        [Header("聞こえる範囲")]
        [SerializeField, Min(0.1f), Tooltip("これより近いと、大きさが変わらない（m）")] private float _nearDistance = 1.2f;
        [SerializeField, Min(1f), Tooltip("これより遠いと、聞こえない（m）")] private float _farDistance = 16f;

        // 次が来ない間隔。その行動の間に、一言だけ言う
        private static readonly Vector2 Once = new Vector2(float.PositiveInfinity, float.PositiveInfinity);

        private GuestBrain _brain;
        private GuestHead _head;
        private Transform _mouth;
        private AudioSource _lineSource;
        private AudioSource _jawSource;
        private AudioClip _lastLine;
        private AudioClip _lastJaw;
        private string _action;
        private float _nextLineTime;
        private float _nextJawTime;

        private void Awake()
        {
            _brain = GetComponent<GuestBrain>();
            _head = GetComponent<GuestHead>();
            _mouth = new GameObject("Mouth").transform;
            _mouth.SetParent(transform, false);
            _lineSource = CreateSource();
            _jawSource = CreateSource();
        }

        private void Update()
        {
            _mouth.position = _head.Position;
            if (_action != _brain.CurrentAction) ChangeAction(_brain.CurrentAction);

            UpdateLine();
            UpdateJaw();
        }

        private void ChangeAction(string action)
        {
            _action = action;
            // 話の途中でも急に黙る。黙ったことで、気づかれたと分かる
            _lineSource.Stop();
            // 動きが変わってすぐは言わず、一呼吸おく
            _nextLineTime = Time.time + Random.Range(0.7f, 1.5f);
            _nextJawTime = Time.time + Random.Range(0f, 0.4f);

            if (action == GuestDecision.Grab) _nextLineTime = Time.time + _whisperDelay;
            // 黙ってから一瞬おいて言うと、こちらを見た後に言ったように聞こえる
            if (action == GuestDecision.Chase)
                _nextLineTime = Random.value < _spotChance ? Time.time + 0.25f : float.PositiveInfinity;
        }

        private void UpdateLine()
        {
            if (Time.time < _nextLineTime || _lineSource.isPlaying) return;

            AudioClip[] lines;
            Vector2 gap;
            switch (_action)
            {
                case GuestDecision.Wander: lines = _wanderLines; gap = _wanderGap; break;
                case GuestDecision.Search: lines = _searchLines; gap = _searchGap; break;
                case GuestDecision.WarmHands: lines = _warmLines; gap = _warmGap; break;
                case GuestDecision.Chase: lines = _spotLines; gap = Once; break;
                case GuestDecision.Grab: lines = _grabLines; gap = Once; break;
                default: return;
            }
            if (lines.Length == 0) return;

            _lastLine = Pick(lines, _lastLine);
            _lineSource.PlayOneShot(_lastLine, _lineVolume);
            _nextLineTime = Time.time + _lastLine.length + (float.IsInfinity(gap.x) ? float.PositiveInfinity : Random.Range(gap.x, gap.y));
        }

        private void UpdateJaw()
        {
            if (Time.time < _nextJawTime || _jaw.Length == 0) return;
            // 追っている間は、GuestTensionが鼓動に合わせて鳴らす。重ねると拍が崩れる
            if (_action == GuestDecision.Chase) return;

            Vector3 rhythm = JawRhythm();
            _lastJaw = Pick(_jaw, _lastJaw);
            _jawSource.pitch = Random.Range(0.92f, 1.08f);
            // 話している間は、言葉が聞こえるように小さくする
            float volume = rhythm.z * (_lineSource.isPlaying ? 0.4f : 1f);
            _jawSource.PlayOneShot(_lastJaw, volume * Random.Range(0.75f, 1f));
            _nextJawTime = Time.time + _lastJaw.length + Random.Range(rhythm.x, rhythm.y);
        }

        private Vector3 JawRhythm()
        {
            switch (_action)
            {
                case GuestDecision.Stunned: return _jawStunned;
                case GuestDecision.Grab: return _jawGrab;
                case GuestDecision.WarmHands: return _jawWarmHands;
                case GuestDecision.Search: return _jawSearch;
                default: return _jawWander;
            }
        }

        // 同じ音が続くと、録音だと気づかれてしまう
        private static AudioClip Pick(AudioClip[] clips, AudioClip last)
        {
            int index = Random.Range(0, clips.Length);
            if (clips[index] == last) index = (index + 1) % clips.Length;
            return clips[index];
        }

        private AudioSource CreateSource()
        {
            var source = _mouth.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.minDistance = _nearDistance;
            source.maxDistance = _farDistance;
            source.rolloffMode = AudioRolloffMode.Linear;
            return source;
        }
    }
}
