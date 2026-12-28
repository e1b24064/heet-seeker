using System;
using System.Linq;
using HeatSeeker.Audio;
using HeatSeeker.Conversations;
using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 会話の進み具合を画面に伝え、押されたキーを会話に伝える。
    /// 場面で何が起きるかは知らず、合図（Cue）を外へ知らせるだけ。
    /// </summary>
    public sealed class ConversationPresenter : MonoBehaviour
    {
        [SerializeField] private ConversationView _view;
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField] private ConversationScript _script;
        [SerializeField, Min(0.1f), Tooltip("飛ばすために、押し続ける秒数")] private float _skipSeconds = 1f;

        private Conversation _conversation;
        private HoldGauge _skip;
        private readonly LetterBeat _beat = new LetterBeat();
        private string _voice;
        private bool _isClosed;

        /// <summary>セリフの番が来た時に、起こすことを知らせる。文字が出るより前。</summary>
        public event Action<ConversationCue> CueReached;

        /// <summary>誰かが話し始めた時に、その人の名前（Key）を知らせる。</summary>
        public event Action<string> SpeakerChanged;

        /// <summary>最後まで読んだ。</summary>
        public event Action Finished;

        /// <summary>長押しで飛ばした。</summary>
        public event Action Skipped;

        /// <summary>今、文字が出ている途中か。</summary>
        public bool IsTalking => _conversation != null && _conversation.Index >= 0 && !_conversation.IsFinished
            && !_conversation.IsPausing && !_conversation.IsWaiting;

        private void Awake()
        {
            _skip = new HoldGauge(_skipSeconds);
            _conversation = new Conversation(
                _script.Lines.Select(line => _texts.Get(line.TextKey)).ToArray(),
                _script.Lines.Select(line => line.Pause).ToArray());
            _conversation.Reached += OnReached;
            _conversation.Started += OnStarted;
            _conversation.Finished += OnFinished;
            _view.Clear();
            _view.ShowSkip(0f);
        }

        /// <summary>最初のセリフから始める。</summary>
        public void Begin() => _conversation.Begin();

        private void Update()
        {
            if (_isClosed) return;

            _skip.Tick(IsSkipHeld(), Time.deltaTime);
            _view.ShowSkip(_skip.Ratio);
            if (_skip.IsFull)
            {
                Close();
                Skipped?.Invoke();
                return;
            }

            if (WasNextPressed()) Press();
            _conversation.Tick(Time.deltaTime);
            if (_isClosed || _conversation.Index < 0 || _conversation.IsPausing) return;
            _view.ShowLetters(_conversation.VisibleCount);
            if (_beat.MoveTo(_conversation.VisibleCount)) SoundPlayer.Play(_voice);
            _view.ShowMarker(_conversation.IsWaiting);
        }

        // 残りの文字を全部出しただけの時は、決定音を鳴らさない
        private void Press()
        {
            bool isNext = _conversation.IsWaiting;
            _conversation.Press();
            if (isNext) SoundPlayer.Play(SoundNames.Submit);
            else _beat.MoveTo(_conversation.VisibleCount);
        }

        private static bool WasNextPressed()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);
        }

        private static bool IsSkipHeld() => Keyboard.current != null && Keyboard.current.spaceKey.isPressed;

        private void OnReached(int index)
        {
            _view.Clear();
            CueReached?.Invoke(_script.Lines[index].Cue);
        }

        private void OnStarted(int index)
        {
            ConversationScript.Line line = _script.Lines[index];
            _view.SetLine(_texts.Get(line.SpeakerKey), _texts.Get(line.TextKey));
            _beat.Begin(_texts.Get(line.TextKey));
            _voice = line.SpeakerKey == TextKeys.SpeakerDaniel ? SoundNames.TalkDaniel : SoundNames.TalkBob;
            SpeakerChanged?.Invoke(line.SpeakerKey);
        }

        private void OnFinished()
        {
            Close();
            Finished?.Invoke();
        }

        private void Close()
        {
            _isClosed = true;
            _view.Clear();
            _view.HideSkip();
        }
    }
}
