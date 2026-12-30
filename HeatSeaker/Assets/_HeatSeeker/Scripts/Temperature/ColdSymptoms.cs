using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// 冷えた体に出る症状の強さ。どれも0〜1。体温の値だけから決まり、シーンがなくてもテストできる。
    /// </summary>
    public readonly struct ColdSymptoms
    {
        // 症状が出始める体温（%）
        private const float BreathPercent = 75f;
        private const float FrostPercent = 50f;
        private const float NarrowPercent = 25f;

        // 霜は、出始めた瞬間に端に見え、凍死する直前でも真ん中は残す。全部を覆うのは凍死した時だけ
        private const float FirstFrost = 0.16f;
        /// <summary>凍死する直前の、霜の広がり。</summary>
        public const float LastFrost = 0.64f;

        /// <summary>画面の青み。</summary>
        public float Tint { get; }

        /// <summary>白い息の濃さ。</summary>
        public float Breath { get; }

        /// <summary>端から広がる霜。1で画面の全部を覆う。</summary>
        public float Frost { get; }

        /// <summary>手の震え。</summary>
        public float Tremble { get; }

        /// <summary>視界の狭さ。</summary>
        public float Narrowing { get; }

        /// <summary>周りの音のこもり具合。</summary>
        public float Muffling { get; }

        private ColdSymptoms(float tint, float breath, float frost, float tremble, float narrowing, float muffling)
        {
            Tint = tint;
            Breath = breath;
            Frost = frost;
            Tremble = tremble;
            Narrowing = narrowing;
            Muffling = muffling;
        }

        /// <param name="percent">体温。0〜100</param>
        /// <param name="isInColdAir">外の冷気の中にいるか。体温が高くても、急に寒くなったと分かるようにする</param>
        public static ColdSymptoms At(float percent, bool isInColdAir)
        {
            float frost = percent <= 0f ? 1f
                : percent < FrostPercent ? FirstFrost + (LastFrost - FirstFrost) * Progress(percent, FrostPercent, 0f)
                : 0f;
            var symptoms = new ColdSymptoms(
                Progress(percent, BreathPercent, 5f),
                percent < BreathPercent ? 0.4f + 0.6f * Progress(percent, BreathPercent, NarrowPercent) : 0f,
                frost,
                Progress(percent, FrostPercent, 15f),
                Progress(percent, NarrowPercent, 5f),
                Progress(percent, FrostPercent, 0f));

            return isInColdAir
                ? new ColdSymptoms(Mathf.Max(symptoms.Tint, 0.45f), Mathf.Max(symptoms.Breath, 0.8f),
                    Mathf.Max(symptoms.Frost, 0.22f), Mathf.Max(symptoms.Tremble, 0.4f), symptoms.Narrowing, symptoms.Muffling)
                : symptoms;
        }

        /// <summary>目標の強さへ、少しずつ近づける。</summary>
        public ColdSymptoms MoveTo(ColdSymptoms target, float step) => new ColdSymptoms(
            Mathf.MoveTowards(Tint, target.Tint, step), Mathf.MoveTowards(Breath, target.Breath, step),
            Mathf.MoveTowards(Frost, target.Frost, step), Mathf.MoveTowards(Tremble, target.Tremble, step),
            Mathf.MoveTowards(Narrowing, target.Narrowing, step), Mathf.MoveTowards(Muffling, target.Muffling, step));

        // startで0、endで1になる
        private static float Progress(float percent, float start, float end) =>
            Mathf.Clamp((start - percent) / (start - end), 0f, 1f);
    }
}
