namespace HeatSeeker.Conversations
{
    /// <summary>キーの長押しで貯まるゲージ。離すと、すぐに空へ戻っていく。</summary>
    public sealed class HoldGauge
    {
        private const float ReturnSpeed = 3f;

        private readonly float _seconds;

        /// <summary>0〜1。</summary>
        public float Ratio { get; private set; }

        public bool IsFull => Ratio >= 1f;

        /// <param name="seconds">いっぱいになるまで押し続ける秒数</param>
        public HoldGauge(float seconds) => _seconds = seconds;

        public void Tick(bool isHeld, float seconds)
        {
            if (IsFull) return;
            float ratio = Ratio + (isHeld ? seconds : -seconds * ReturnSpeed) / _seconds;
            Ratio = ratio < 0f ? 0f : ratio > 1f ? 1f : ratio;
        }
    }
}
