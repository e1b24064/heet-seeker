using System;

namespace HeatSeeker.Ending
{
    /// <summary>窓を叩く手の動き。叩く時刻の一覧から、手がどこまで伸びているかを決める。</summary>
    public static class Pounding
    {
        private const float StrikeSeconds = 0.08f;
        private const float PullSeconds = 0.13f;

        /// <param name="time">今の時刻</param>
        /// <param name="bangs">叩く時刻。早い順</param>
        /// <param name="hand">0が左手、1が右手</param>
        /// <param name="usesBoth">左右の手で、代わる代わる叩くか。falseなら、右手だけで叩く</param>
        /// <returns>0で振りかぶり、1で窓に当たっている</returns>
        public static float ReachAt(float time, float[] bangs, int hand, bool usesBoth)
        {
            float reach = 0f;
            for (int i = 0; i < bangs.Length; i++)
            {
                int striking = usesBoth ? i % 2 : 1;
                if (striking != hand) continue;

                float away = time - bangs[i];
                reach = Math.Max(reach, 1f - Math.Abs(away) / (away < 0f ? StrikeSeconds : PullSeconds));
            }
            return reach;
        }

        /// <summary>前のフレームから今までの間に、叩いた回数。</summary>
        public static int CountBetween(float before, float now, float[] bangs)
        {
            int count = 0;
            foreach (float bang in bangs)
                if (bang > before && bang <= now) count++;
            return count;
        }
    }
}
