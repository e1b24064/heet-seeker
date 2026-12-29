using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Conversations;
using HeatSeeker.Flow;
using HeatSeeker.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace HeatSeeker.Ending
{
    /// <summary>
    /// エンディングの進行役。除雪車で逃げる場面（Timeline）→クレジット→クリア時間→タイトル。
    /// 場面とクレジットは、スペースの長押しで1つずつ飛ばせる。
    /// </summary>
    public sealed class EndingDirector : MonoBehaviour
    {
        [Header("場面")]
        [SerializeField] private PlayableDirector _timeline;
        [SerializeField, Tooltip("場面の中の物の全部。終わったら消す")] private GameObject _stage;
        [SerializeField, Tooltip("追われている間の曲")] private ChaseMusic _chase;
        [SerializeField, Min(0f), Tooltip("Guestを振り落として、曲が途切れる時刻")] private float _chaseEnd;
        [SerializeField, Tooltip("場面が終わった後の、真っ暗なカメラ")] private GameObject _screenCamera;

        [Header("画面")]
        [SerializeField] private Curtain _curtain;
        [SerializeField] private CreditsView _credits;
        [SerializeField, Tooltip("クレジットの文章")] private TextAsset _creditText;
        [SerializeField, Tooltip("クリア時間の画面")] private GameObject _clearTime;
        [SerializeField] private SkipView _skipView;

        [Header("秒数")]
        [SerializeField, Min(0.01f), Tooltip("場面が見えてくるまで。扉が閉まる音と同時に、一気に見せる")] private float _openSeconds = 0.12f;
        [SerializeField, Min(0.01f), Tooltip("最後の場面が、暗くなるまで")] private float _closeSeconds = 2.2f;
        [SerializeField, Min(0f), Tooltip("暗くなってから、クレジットが流れ始めるまでの静けさ")] private float _silenceSeconds = 1.5f;
        [SerializeField, Min(0.1f), Tooltip("飛ばすために、押し続ける秒数")] private float _skipSeconds = 1f;
        [SerializeField, Min(1f), Tooltip("クレジットが1秒に動く長さ。画面の高さが1080")] private float _creditSpeed = 80f;

        private SoundLoop _music;
        private HoldGauge _skip;
        private bool _isStillHeld;

        private IEnumerator Start()
        {
            _music = SoundPlayer.CreateLoop(SoundNames.EndingMusic, transform, isLoop: false);
            _credits.SetText(CreditText.Format(_creditText.text));
            _clearTime.SetActive(false);
            _screenCamera.SetActive(false);

            // 前のシーンからの暗転が明けるまで待つ。始まりの扉の音が、一緒に小さくならないようにする
            while (GameFlowRunner.Current != null && GameFlowRunner.Current.IsChanging) yield return null;
            yield return PlayStage();
            yield return new WaitForSeconds(_silenceSeconds);
            _music.Level = 1f;
            yield return RollCredits();
            yield return ShowClearTime();
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Advance();
        }

        private IEnumerator PlayStage()
        {
            _timeline.Play();
            BeginSkip();
            Coroutine opening = StartCoroutine(_curtain.Open(_openSeconds));
            while (_timeline.time < _timeline.duration - _closeSeconds && !WasSkipped())
            {
                _chase.IsChased = _timeline.time < _chaseEnd;
                yield return null;
            }

            _chase.IsChased = false;
            StopCoroutine(opening);
            _skipView.Hide();
            yield return _curtain.Close(_skip.IsFull ? 0.4f : _closeSeconds);
            _timeline.Stop();
            _stage.SetActive(false);
            _screenCamera.SetActive(true);
        }

        private IEnumerator RollCredits()
        {
            BeginSkip();
            float length = _credits.Length;
            for (float distance = 0f; distance < length && !WasSkipped(); distance += _creditSpeed * Time.deltaTime)
            {
                _credits.ShowAt(distance);
                yield return null;
            }
            _credits.gameObject.SetActive(false);
            _skipView.Hide();
        }

        private IEnumerator ShowClearTime()
        {
            _clearTime.SetActive(true);
            // 飛ばすために押していたキーで、そのまま閉じてしまわないようにする
            yield return null;
            while (Keyboard.current == null || !Keyboard.current.anyKey.wasPressedThisFrame) yield return null;
            SoundPlayer.Play(SoundNames.Submit);
        }

        // 前の長押しのまま、次まで飛ばないように、一度離すまで待つ
        private void BeginSkip()
        {
            _skip = new HoldGauge(_skipSeconds);
            _isStillHeld = IsSkipHeld();
        }

        private bool WasSkipped()
        {
            if (!IsSkipHeld()) _isStillHeld = false;
            _skip.Tick(IsSkipHeld() && !_isStillHeld, Time.deltaTime);
            _skipView.Show(_skip.Ratio);
            return _skip.IsFull;
        }

        private static bool IsSkipHeld() => Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
    }
}
