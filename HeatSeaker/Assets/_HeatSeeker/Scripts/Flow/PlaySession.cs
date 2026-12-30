using System.Collections;
using HeatSeeker.Escape;
using HeatSeeker.Player;
using HeatSeeker.Records;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Flow
{
    /// <summary>
    /// 館で遊んでいる間の終わり方（凍死、脱出）を、ゲームの流れに伝える。
    /// Playerや除雪車の側は、その後何が起きるかを知らない。
    /// </summary>
    public sealed class PlaySession : MonoBehaviour
    {
        [SerializeField] private PlayerTemperature _temperature;
        [SerializeField] private PlayerInputReader _input;

        private float _startTime;

        private void Start()
        {
            // ポーズ中は時刻も止まるので、遊んでいた時間だけが数えられる。死んで遊び直すと、0から数え直す
            _startTime = Time.time;
            gameObject.AddComponent<PlayRecorder>().Begin(_temperature);
            _temperature.Frozen += OnFrozen;
            foreach (Snowcat snowcat in Snowcat.All) snowcat.Departed += OnDeparted;
        }

        private void OnFrozen() => StartCoroutine(Freeze());

        private IEnumerator Freeze()
        {
            yield return gameObject.AddComponent<DeathScene>().Play(_temperature.GetComponent<PlayerCapture>(), _input);
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Freeze();
        }

        private void OnDeparted()
        {
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Escape(Time.time - _startTime);
        }
    }
}
