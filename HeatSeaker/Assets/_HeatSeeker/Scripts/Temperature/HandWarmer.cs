using System;

namespace HeatSeeker.Temperature
{
    /// <summary>使ったカイロの暖かさ。決まった秒数の間、少しずつ体温を戻す。シーンがなくてもテストできる。</summary>
    public sealed class HandWarmer
    {
        private readonly float _percentPerSecond;
        private readonly float _seconds;

        /// <summary>まだ暖かい秒数。</summary>
        public float Remaining { get; private set; }

        public bool IsWarm => Remaining > 0f;

        /// <param name="percentPerSecond">1秒で戻る体温（%）</param>
        /// <param name="seconds">1つで暖かい秒数</param>
        public HandWarmer(float percentPerSecond, float seconds)
        {
            _percentPerSecond = percentPerSecond;
            _seconds = seconds;
        }

        /// <summary>1つ使う。まだ暖かい間に使うと、その分だけ長く続く。</summary>
        public void Use() => Remaining += _seconds;

        /// <summary>時間を進める。</summary>
        /// <returns>その間に戻る体温（%）</returns>
        public float Tick(float deltaTime)
        {
            float warmed = Math.Min(deltaTime, Remaining);
            Remaining -= warmed;
            return warmed * _percentPerSecond;
        }
    }
}
