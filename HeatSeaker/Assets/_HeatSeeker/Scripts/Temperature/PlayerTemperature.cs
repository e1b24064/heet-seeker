using System;
using HeatSeeker.Fire;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// プレイヤーの体温を、ゲームの時間に合わせて進める。計算はBodyTemperatureが受け持つ。
    /// </summary>
    public sealed class PlayerTemperature : MonoBehaviour
    {
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる")]
        private Lighter _lighter;

        [Header("1分で減る量（%）")]
        [SerializeField, Min(0f)] private float _lossPerMinute = 8f;
        [SerializeField, Min(0f)] private float _lossPerMinuteWithLighter = 6.5f;

        [Header("カイロ")]
        [SerializeField, Min(0f), Tooltip("1秒で戻る体温（%）")] private float _warmerPerSecond = 4f;
        [SerializeField, Min(0f), Tooltip("1つで暖かい秒数")] private float _warmerSeconds = 15f;

        [Header("ブランデー")]
        [SerializeField, Min(0f), Tooltip("効いている間に、1秒で余計に減る体温（%）。暖かく感じても、体の熱は逃げている")]
        private float _brandyLossPerSecond = 0.55f;

        [Header("確認用")]
        [SerializeField, Min(0f), Tooltip("減る速さの倍率。確認が終わったら必ず1に戻す")]
        private float _debugSpeed = 1f;
#pragma warning disable 0414 // Inspectorに見せるだけで、コードからは読まない
        [SerializeField, Tooltip("今の体温（見るだけ。書き換えても変わらない）")]
        private float _currentPercent = BodyTemperature.MaxPercent;
#pragma warning restore 0414

        private BodyTemperature _temperature;
        private HandWarmer _warmer;
        private float _brandySeconds;
        private PlayerInputReader _input;

        /// <summary>今の体温。0〜100。</summary>
        public float Percent => _temperature.Percent;

        /// <summary>画面に出す、整数の体温。0になるのは、凍死した時だけ。</summary>
        public int WholePercent => Mathf.CeilToInt(_temperature.Percent);

        /// <summary>凍死したか。</summary>
        public bool IsFrozen => _temperature.IsFrozen;

        /// <summary>凍死した瞬間に1回だけ呼ばれる。</summary>
        public event Action Frozen;

        private void Awake()
        {
            _temperature = new BodyTemperature(_lossPerMinute, _lossPerMinuteWithLighter);
            _temperature.Frozen += OnFrozen;
            _warmer = new HandWarmer(_warmerPerSecond, _warmerSeconds);
            _input = GetComponent<PlayerInputReader>();
        }

        private void Update()
        {
            // 長いメモも焦らずに読めるように、読んでいる間は寒さで減らさない。Guestに吸われる分は減る
            float deltaTime = _input != null && _input.IsReading ? 0f : Time.deltaTime * _debugSpeed;
            _temperature.Tick(_lighter.IsLit, deltaTime);
            _temperature.Change(-ColdAir.LossPerSecondAt(transform.position) * deltaTime);
            _temperature.Change(_warmer.Tick(Time.deltaTime));
            _temperature.Change(-TickBrandy(deltaTime));
            _currentPercent = _temperature.Percent;
        }

        /// <summary>外から増減する（%）。暖炉や缶は正、Guestや屋外は負の値を渡す。</summary>
        public void Change(float amount) => _temperature.Change(amount);

        /// <summary>カイロを1つ使う。体温は、しばらくの間、少しずつ戻る。</summary>
        public void UseWarmer() => _warmer.Use();

        /// <summary>ブランデーを飲む。効いている間は、体温が早く減る。</summary>
        public void DrinkBrandy(float seconds) => _brandySeconds += seconds;

        private float TickBrandy(float deltaTime)
        {
            float passed = Mathf.Min(deltaTime, _brandySeconds);
            _brandySeconds -= passed;
            return passed * _brandyLossPerSecond;
        }

        private void OnFrozen()
        {
            // ゲームオーバーの処理（#26、#31）ができるまでの確認用
            Debug.Log("凍死した", this);
            Frozen?.Invoke();
        }
    }
}
