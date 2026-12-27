using System;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 捕まった時のもがき。1回払うと、短い間だけ押し返せる。手を止めると、口が迫ってくる。
    /// 押し返している間に払っても力は増えないので、速く連打しても早くは剥がれない。
    /// </summary>
    public sealed class Struggle
    {
        private readonly float _requiredSeconds;
        private readonly float _pushSeconds;
        private readonly float _slipRate;
        private readonly float _approachSeconds;
        private float _pushRemaining;
        private float _pushedSeconds;

        /// <param name="requiredSeconds">剥がれるまでに、押し返し続ける必要がある秒数</param>
        /// <param name="pushSeconds">1回押すと、押し返せる秒数</param>
        /// <param name="slipRate">押していない時に、1秒で何秒ぶん押し戻されるか</param>
        /// <param name="approachSeconds">手を止めてから、口がすぐ前に来るまでの秒数</param>
        public Struggle(float requiredSeconds, float pushSeconds, float slipRate, float approachSeconds)
        {
            if (requiredSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(requiredSeconds));
            if (pushSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(pushSeconds));
            if (approachSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(approachSeconds));

            _requiredSeconds = requiredSeconds;
            _pushSeconds = pushSeconds;
            _slipRate = slipRate;
            _approachSeconds = approachSeconds;
        }

        /// <summary>剥がれるまでの進み具合。0〜1。</summary>
        public float Progress => _pushedSeconds / _requiredSeconds;

        /// <summary>今押し返している強さ。押した瞬間が1で、すぐに弱まる。</summary>
        public float Power => _pushRemaining / _pushSeconds;

        /// <summary>口がどれだけ迫っているか。0が離れた状態、1がすぐ前。</summary>
        public float Threat { get; private set; }

        public bool IsFree => _pushedSeconds >= _requiredSeconds;

        /// <summary>押し返す。</summary>
        public void Push() => _pushRemaining = _pushSeconds;

        public void Tick(float deltaTime)
        {
            if (IsFree) return;

            float pushing = Math.Min(deltaTime, _pushRemaining);
            float slipping = deltaTime - pushing;
            _pushRemaining -= pushing;
            Threat = Math.Min(1f, Math.Max(0f, Threat + (slipping - pushing) / _approachSeconds));
            _pushedSeconds = Math.Min(_requiredSeconds,
                Math.Max(0f, _pushedSeconds + pushing - slipping * _slipRate));
        }
    }
}
