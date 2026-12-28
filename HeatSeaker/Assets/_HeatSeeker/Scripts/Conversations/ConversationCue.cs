namespace HeatSeeker.Conversations
{
    /// <summary>セリフの番が来た時に、場面で起こすこと。</summary>
    public enum ConversationCue
    {
        None,

        /// <summary>暗い画面から、車の中が見えてくる。</summary>
        Reveal,

        /// <summary>前の道を見る。</summary>
        LookAtRoad,

        /// <summary>運転している人を見る。</summary>
        LookAtDriver,

        /// <summary>たばこに火を点ける。</summary>
        LightCigarette,

        /// <summary>運転している人が、前を向いたまま黙る。</summary>
        FallSilent,
    }
}
