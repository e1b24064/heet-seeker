using System;

namespace HeatSeeker.Flow
{
    /// <summary>クリアまでにかかった時間を、画面に出す形に直す。</summary>
    public static class ClearTime
    {
        /// <summary>1時間より短ければ「23:05」、長ければ「1:02:05」。秒より細かい所は切り捨てる。</summary>
        public static string Format(float seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds((int)Math.Max(0f, seconds));
            int hours = (int)time.TotalHours;
            return hours > 0 ? $"{hours}:{time.Minutes:00}:{time.Seconds:00}" : $"{time.Minutes:00}:{time.Seconds:00}";
        }
    }
}
