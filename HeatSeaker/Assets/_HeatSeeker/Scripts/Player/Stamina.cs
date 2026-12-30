using System;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 走るためのスタミナ。0〜1で持つ。
    /// Unityの機能に依存しないので、シーンなしでテストできる。
    /// </summary>
    public sealed class Stamina
    {
        private readonly float _drainPerSecond;
        private readonly float _recoverPerSecond;
        private readonly float _resumeRatio;

        /// <summary>残り。0で空、1で満タン。</summary>
        public float Ratio { get; private set; } = 1f;

        /// <summary>使い切って、まだ走れるところまで戻っていない。</summary>
        public bool IsExhausted { get; private set; }

        /// <summary>走っても減らない、残りの秒数。</summary>
        public float KeptSeconds { get; private set; }

        /// <param name="secondsToEmpty">満タンから走り続けて空になるまでの秒数</param>
        /// <param name="secondsToFull">空から満タンに戻るまでの秒数</param>
        /// <param name="resumeRatio">使い切った後、また走れるようになる残り（0〜1）</param>
        public Stamina(float secondsToEmpty, float secondsToFull, float resumeRatio)
        {
            if (secondsToEmpty <= 0f) throw new ArgumentOutOfRangeException(nameof(secondsToEmpty));
            if (secondsToFull <= 0f) throw new ArgumentOutOfRangeException(nameof(secondsToFull));
            if (resumeRatio < 0f || resumeRatio > 1f) throw new ArgumentOutOfRangeException(nameof(resumeRatio));

            _drainPerSecond = 1f / secondsToEmpty;
            _recoverPerSecond = 1f / secondsToFull;
            _resumeRatio = resumeRatio;
        }

        /// <summary>満タンに戻し、しばらく走っても減らないようにする。効いている間に使うと、その分だけ長く続く。</summary>
        public void Keep(float seconds)
        {
            Ratio = 1f;
            IsExhausted = false;
            KeptSeconds += seconds;
        }

        /// <summary>時間を進める。走りたいかどうかを渡すと、実際に走れるかどうかを返す。</summary>
        public bool Tick(bool wantsToRun, float deltaTime)
        {
            bool isRunning = wantsToRun && !IsExhausted;

            // 効き目が切れる時は、切れた後の分だけ減らす
            float drainTime = Math.Max(0f, deltaTime - KeptSeconds);
            KeptSeconds = Math.Max(0f, KeptSeconds - deltaTime);
            if (isRunning)
            {
                Ratio = Math.Max(0f, Ratio - _drainPerSecond * drainTime);
                if (Ratio <= 0f) IsExhausted = true;
            }
            else
            {
                Ratio = Math.Min(1f, Ratio + _recoverPerSecond * deltaTime);
                if (Ratio >= _resumeRatio) IsExhausted = false;
            }

            return isRunning;
        }
    }
}
