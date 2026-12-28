using HeatSeeker.Core;

namespace HeatSeeker.Temperature
{
    /// <summary>体温ごとの、主人公のひとこと。</summary>
    public static class ColdFeeling
    {
        /// <param name="percent">画面に出す体温。0〜100</param>
        /// <returns>文章の名前（TextKeys）</returns>
        public static string KeyOf(int percent)
        {
            if (percent >= 75) return TextKeys.FeelsFine;
            if (percent >= 50) return TextKeys.FeelsCold;
            if (percent >= 25) return TextKeys.FeelsNumb;
            if (percent >= 10) return TextKeys.FeelsSleepy;
            return TextKeys.FeelsNothing;
        }
    }
}
