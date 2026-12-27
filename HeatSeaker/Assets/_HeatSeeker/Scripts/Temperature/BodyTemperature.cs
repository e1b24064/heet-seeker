using System;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// 体温。0〜100%で持ち、何もしなくても減り続ける。
    /// Unityの機能に依存しないので、シーンなしでテストできる。
    /// </summary>
    public sealed class BodyTemperature
    {
        public const float MaxPercent = 100f;

        private const double SecondsPerMinute = 60.0;

        private readonly double _lossPerSecond;
        private readonly double _lossPerSecondWithLighter;

        // 毎フレームごく小さな値を引き続けるので、floatだと誤差がたまって凍死の時刻がずれる
        private double _percent = MaxPercent;

        /// <summary>今の体温。0〜100。</summary>
        public float Percent => (float)_percent;

        /// <summary>凍死したか。一度凍死すると、暖めても戻らない。</summary>
        public bool IsFrozen { get; private set; }

        /// <summary>凍死した瞬間に1回だけ呼ばれる。</summary>
        public event Action Frozen;

        /// <param name="lossPerMinute">火がない時に1分で減る量（%）</param>
        /// <param name="lossPerMinuteWithLighter">ライターが点いている時に1分で減る量（%）</param>
        public BodyTemperature(float lossPerMinute, float lossPerMinuteWithLighter)
        {
            if (lossPerMinute < 0f) throw new ArgumentOutOfRangeException(nameof(lossPerMinute));
            if (lossPerMinuteWithLighter < 0f) throw new ArgumentOutOfRangeException(nameof(lossPerMinuteWithLighter));

            _lossPerSecond = lossPerMinute / SecondsPerMinute;
            _lossPerSecondWithLighter = lossPerMinuteWithLighter / SecondsPerMinute;
        }

        /// <summary>時間を進める。ライターは暖めるのではなく、減りを遅らせるだけ。</summary>
        public void Tick(bool isLighterLit, float deltaTime)
        {
            double loss = isLighterLit ? _lossPerSecondWithLighter : _lossPerSecond;
            ChangeBy(-loss * deltaTime);
        }

        /// <summary>外から増減する（%）。暖炉や缶は正、Guestや屋外は負の値を渡す。</summary>
        public void Change(float amount) => ChangeBy(amount);

        private void ChangeBy(double amount)
        {
            if (IsFrozen) return;

            _percent = Math.Min(MaxPercent, Math.Max(0.0, _percent + amount));
            if (_percent > 0.0) return;

            IsFrozen = true;
            Frozen?.Invoke();
        }
    }
}
