using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 体温を吸われた時の、見た目の進み具合。吸われるほど進み、離れた後も少し残って、だんだん元に戻る。
    /// 実際の体温とは別で、シーンがなくてもテストできる。
    /// </summary>
    public sealed class HeatLoss
    {
        private const float FlowSeconds = 0.25f;

        private readonly float _lossSeconds;
        private readonly float _recoverySeconds;

        /// <summary>失った暖かさ。0〜1。</summary>
        public float Amount { get; private set; }

        /// <summary>今流れ出している強さ。0〜1。</summary>
        public float Flow { get; private set; }

        /// <summary>熱が流れた距離。模様を動かすのに使う。</summary>
        public float Travel { get; private set; }

        /// <param name="lossSeconds">一番強く吸われた時に、全部失うまでの秒数</param>
        /// <param name="recoverySeconds">全部失ってから、元に戻るまでの秒数</param>
        public HeatLoss(float lossSeconds, float recoverySeconds)
        {
            _lossSeconds = lossSeconds;
            _recoverySeconds = recoverySeconds;
        }

        /// <param name="suction">吸われている強さ。0〜1。0なら吸われていない</param>
        public void Tick(float suction, float deltaTime)
        {
            Amount = suction > 0f
                ? Mathf.MoveTowards(Amount, 1f, suction * deltaTime / _lossSeconds)
                : Mathf.MoveTowards(Amount, 0f, deltaTime / _recoverySeconds);
            Flow = Mathf.MoveTowards(Flow, suction, deltaTime / FlowSeconds);
            Travel += Mathf.Lerp(0.5f, 1.6f, Flow) * deltaTime;
            // 数が大きくなりすぎると、模様が粗くなる。何も見えない間に戻しておく
            if (Amount <= 0f && Flow <= 0f) Travel = 0f;
        }
    }
}
