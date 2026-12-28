using System.Collections;
using HeatSeeker.Escape;
using HeatSeeker.Player;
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
        [SerializeField, Min(0f), Tooltip("凍死してから、画面が暗くなり始めるまでの秒数。飲み込まれる演出が終わるまで待つ")]
        private float _freezeSeconds = 1.8f;

        private float _startTime;

        private void Start()
        {
            // ポーズ中は時刻も止まるので、遊んでいた時間だけが数えられる。死んで遊び直すと、0から数え直す
            _startTime = Time.time;
            _temperature.Frozen += OnFrozen;
            foreach (Snowcat snowcat in Snowcat.All) snowcat.Departed += OnDeparted;
        }

        private void OnFrozen() => StartCoroutine(Freeze());

        private IEnumerator Freeze()
        {
            // 体が動かなくなる
            _input.IsLocked = true;
            yield return new WaitForSeconds(_freezeSeconds);
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Freeze();
        }

        private void OnDeparted()
        {
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Flow.Escape(Time.time - _startTime);
        }
    }
}
