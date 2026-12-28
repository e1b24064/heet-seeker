using System;

namespace HeatSeeker.Audio
{
    /// <summary>冷えた時に、周りの音の高い所をどれだけ削るか。</summary>
    public static class SoundMuffling
    {
        /// <summary>こもっていない時。人の耳に聞こえる一番上なので、何も削らない（Hz）。</summary>
        public const float Clear = 22000f;

        /// <summary>一番こもった時。水の中のように聞こえる（Hz）。</summary>
        public const float Muffled = 650f;

        /// <summary>こもらせる種類か。自分の体と、危険を伝える音は、はっきり聞こえるままにする。</summary>
        public static bool Affects(SoundKind kind) =>
            kind == SoundKind.Environment || kind == SoundKind.Action || kind == SoundKind.Guest;

        /// <summary>これより高い音を削る（Hz）。</summary>
        /// <param name="amount">こもり具合。0〜1</param>
        // 耳は、高さの差ではなく比で感じるので、同じ割合ずつ下げる
        public static float CutoffAt(float amount) =>
            Clear * (float)Math.Pow(Muffled / Clear, Math.Max(0f, Math.Min(1f, amount)));
    }
}
