using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// 冷えた手の肌の色。指先から赤、紫、黒と変わり、冷えるほど手のひらの方へ広がる。
    /// 数字を読まなくても、色だけで危ないと分かるようにする。
    /// </summary>
    public static class HandSkin
    {
        // これより温かければ、普段の肌の色のまま
        private const float HealthyPercent = 75f;
        private const float FrostPercent = 25f;

        // 色の境目のぼけ具合と、まだらのでこぼこ具合。手首から指先までを1とした長さ
        private const float Blur = 0.28f;
        private const float Patchiness = 0.12f;

        private static readonly Color Skin = new Color(0.8f, 0.58f, 0.47f);
        private static readonly Color Pale = new Color(0.66f, 0.62f, 0.62f);
        private static readonly Color Red = new Color(0.78f, 0.2f, 0.17f);
        private static readonly Color Purple = new Color(0.3f, 0.13f, 0.33f);
        private static readonly Color Black = new Color(0.07f, 0.055f, 0.07f);
        private static readonly Color Frost = new Color(0.78f, 0.86f, 0.92f);

        /// <param name="percent">体温。0〜100</param>
        /// <param name="tipness">指先への近さ。0が手首、1が指先</param>
        /// <param name="patch">まだら。場所ごとに決まった0〜1の値</param>
        public static Color At(float percent, float tipness, float patch)
        {
            float cold = Mathf.InverseLerp(HealthyPercent, 0f, percent);
            Color skin = Color.Lerp(Skin, Pale, Mathf.InverseLerp(HealthyPercent, 15f, percent));
            if (cold <= 0f) return skin;

            // 傷みが始まる所。冷えるほど、指先から手首へ下がる
            float start = Mathf.Lerp(0.95f, -0.1f, cold) + (patch - 0.5f) * Patchiness;
            float damage = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, start + Blur, tipness));
            Color color = Color.Lerp(skin, DamageAt(percent), damage);

            bool hasFrost = patch > 1f - 0.45f * Mathf.InverseLerp(FrostPercent, 0f, percent);
            return hasFrost ? Color.Lerp(color, Frost, 0.75f * damage) : color;
        }

        private static Color DamageAt(float percent)
        {
            if (percent > 62f) return Red;
            if (percent > 37f) return Color.Lerp(Purple, Red, Mathf.InverseLerp(37f, 62f, percent));
            return Color.Lerp(Black, Purple, Mathf.InverseLerp(17f, 37f, percent));
        }
    }
}
