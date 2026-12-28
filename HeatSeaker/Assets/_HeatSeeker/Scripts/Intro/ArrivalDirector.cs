using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Flow;
using HeatSeeker.Player;
using HeatSeeker.UI;
using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 導入の後半の進行役。車が館に着く→上から見たまま話す→降ろされて、歩けるようになる→扉から館へ入る。
    /// 有効にした時から始まる。
    /// </summary>
    public sealed class ArrivalDirector : MonoBehaviour
    {
        [SerializeField] private ConversationPresenter _conversation;
        [SerializeField] private Curtain _curtain;
        [SerializeField] private CarDrive _car;
        [SerializeField, Tooltip("車を上から見るカメラ")] private GameObject _overhead;
        [SerializeField, Tooltip("主人公。初めは消しておき、降ろされた時に出す")] private PlayerInputReader _player;
        [SerializeField, Tooltip("主人公のカメラ")] private Transform _eyes;
        [SerializeField] private FrontDoor _door;
        [SerializeField, Tooltip("照準とスタミナ。歩ける間だけ出す")] private GameObject _hud;

        [Header("秒数")]
        [SerializeField, Min(0.01f), Tooltip("上からの画が見えてくるまで")] private float _openSeconds = 2f;
        [SerializeField, Min(0f), Tooltip("暗い中で、車のドアが閉まる音を聞かせる時間")] private float _doorSeconds = 1.1f;
        [SerializeField, Min(0.01f), Tooltip("主人公の目線が見えてくるまで")] private float _wakeSeconds = 1.2f;
        [SerializeField, Min(0.01f), Tooltip("扉を開けてから、暗くなるまで")] private float _enterSeconds = 0.9f;
        [SerializeField, Min(0f), Tooltip("暗い中で、扉が閉まる音を聞かせる時間")] private float _insideSeconds = 2.6f;

        private SoundLoop _wind;

        private void Awake()
        {
            _conversation.Finished += () => StartCoroutine(GetOut());
            _conversation.Skipped += Leave;
            _door.Opened += () => StartCoroutine(Enter());
        }

        private IEnumerator Start()
        {
            _wind = SoundPlayer.CreateLoop(SoundNames.OutsideBlizzard, _overhead.transform);
            _wind.FadeIn = 2f;
            _wind.Level = 0.6f;
            _car.Approach();
            StartCoroutine(_curtain.Open(_openSeconds));

            while (!_car.IsStopped) yield return null;
            _conversation.Begin();
        }

        // ドアの音から、そのまま走り去る音につながっている
        private IEnumerator GetOut()
        {
            yield return _curtain.Close(0.2f);
            SoundPlayer.Play(SoundNames.CarLeave);
            _player.gameObject.SetActive(true);
            _wind.transform.SetParent(_eyes, false);
            _wind.Level = 1f;
            _overhead.SetActive(false);
            yield return new WaitForSeconds(_doorSeconds);

            _car.Depart();
            _hud.SetActive(true);
            yield return _curtain.Open(_wakeSeconds);
        }

        private IEnumerator Enter()
        {
            _player.IsLocked = true;
            _hud.SetActive(false);
            SoundPlayer.Play(SoundNames.FrontDoor);
            _wind.FadeOut = 1.6f;
            _wind.Level = 0f;
            yield return _curtain.Close(_enterSeconds);
            yield return new WaitForSeconds(_insideSeconds);
            Leave();
        }

        private static void Leave()
        {
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Advance();
        }
    }
}
