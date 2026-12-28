namespace HeatSeeker.Audio
{
    /// <summary>音の種類。種類ごとに音量を変えられ、冷えた時にこもるかどうかも決まる。</summary>
    // 一覧には番号で保存されるので、並べ替えず、増やす時は最後に足す
    public enum SoundKind
    {
        /// <summary>風や館のきしみ。</summary>
        Environment,

        /// <summary>足音、扉、火、アイテムなど、Playerがしたことで鳴る音。</summary>
        Action,

        /// <summary>Guestのいる場所から鳴る音。</summary>
        Guest,

        /// <summary>自分の息や心臓。冷えてもこもらず、周りが静かになるほど目立つ。</summary>
        Body,

        /// <summary>見つかった時、追われている間、捕まっている間の音。</summary>
        Tension,

        /// <summary>メニューなどの画面の音。ポーズ中も鳴る。</summary>
        Screen,
    }
}
