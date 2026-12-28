using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>体温から、心臓の速さと強さを決める。冷えるほど、遅く弱くなる。</summary>
    public static class HeartRate
    {
        // 怖くて速く打っている時と、止まりかけの時の、1回ごとの間隔（秒）
        private const float FastestSeconds = 0.45f;
        private const float SlowestSeconds = 1.6f;
        private const float WeakestVolume = 0.4f;

        /// <param name="percent">体温。0〜100</param>
        /// <returns>次に打つまでの秒数</returns>
        public static float SecondsAt(float percent) => Mathf.Lerp(SlowestSeconds, FastestSeconds, percent / 100f);

        /// <param name="percent">体温。0〜100</param>
        /// <returns>音の大きさ。0〜1</returns>
        public static float VolumeAt(float percent) => Mathf.Lerp(WeakestVolume, 1f, percent / 100f);
    }
}
