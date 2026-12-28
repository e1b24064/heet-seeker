using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Conversations;
using HeatSeeker.Core;
using HeatSeeker.Flow;
using HeatSeeker.UI;
using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 導入の前半、車の中の進行役。会話の合図を、カメラ、運転する人、たばこ、暗転に割り振る。
    /// それぞれがどう動くかは知らない。
    /// </summary>
    public sealed class IntroDirector : MonoBehaviour
    {
        [SerializeField] private ConversationPresenter _conversation;
        [SerializeField] private PassengerView _view;
        [SerializeField] private DriverPose _driver;
        [SerializeField] private Cigarette _cigarette;
        [SerializeField] private Curtain _curtain;
        [SerializeField, Tooltip("車の中の物の全部。到着したら消す")] private GameObject _stage;
        [SerializeField, Tooltip("車の中の後に続く場面")] private ArrivalDirector _arrival;

        [Header("秒数")]
        [SerializeField, Min(0f), Tooltip("車の音だけが聞こえてから、最初のセリフまで")] private float _startSeconds = 2f;
        [SerializeField, Min(0.01f), Tooltip("車の中が見えてくるまで")] private float _revealSeconds = 3f;
        [SerializeField, Min(0.01f), Tooltip("最後のセリフの後、暗くなるまで")] private float _closeSeconds = 1.4f;
        [SerializeField, Min(0f), Tooltip("暗くなってから、車の音だけが続く時間")] private float _afterSeconds = 2.2f;

        private SoundLoop _carSound;
        private bool _isDriverSpeaking;

        private void Awake()
        {
            _conversation.CueReached += OnCue;
            _conversation.SpeakerChanged += OnSpeakerChanged;
            _conversation.Finished += () => StartCoroutine(MoveOn());
            _conversation.Skipped += Leave;
        }

        private IEnumerator Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _carSound = SoundPlayer.CreateLoop(SoundNames.CarInterior, _view.transform);
            _carSound.FadeIn = 1.5f;
            _carSound.FadeOut = 1.2f;
            _carSound.Level = 1f;

            yield return new WaitForSeconds(_startSeconds);
            _conversation.Begin();
        }

        private void Update()
        {
            if (_driver != null) _driver.IsTalking = _isDriverSpeaking && _conversation.IsTalking;
        }

        private void OnCue(ConversationCue cue)
        {
            switch (cue)
            {
                case ConversationCue.Reveal: StartCoroutine(_curtain.Open(_revealSeconds)); break;
                case ConversationCue.LookAtRoad: _view.LookAtRoad(); break;
                case ConversationCue.LookAtDriver: _view.LookAtDriver(); break;
                case ConversationCue.LightCigarette: _cigarette.LightUp(); break;
                case ConversationCue.FallSilent: if (_driver != null) _driver.LookAhead(); break;
            }
        }

        private void OnSpeakerChanged(string speakerKey)
        {
            _isDriverSpeaking = speakerKey == TextKeys.SpeakerBob;
            // 運転中なので、話しかける時に少し見るだけにする
            if (_isDriverSpeaking && _driver != null) _driver.Glance();
        }

        private IEnumerator MoveOn()
        {
            yield return _curtain.Close(_closeSeconds);
            yield return new WaitForSeconds(_afterSeconds);
            _carSound.Level = 0f;
            yield return new WaitForSeconds(_carSound.FadeOut);

            _stage.SetActive(false);
            enabled = false;
            _arrival.gameObject.SetActive(true);
        }

        private static void Leave()
        {
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Advance();
        }
    }
}
