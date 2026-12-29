namespace HeatSeeker.Interaction
{
    /// <summary>今、使うキーでできることについて、画面に伝えること。</summary>
    public readonly struct InteractionFocus
    {
        /// <summary>出す文章の名前（TextKeys）。伝えることがなければnull。</summary>
        public string TextKey { get; }

        /// <summary>今、使うキーで何かが起きるか。</summary>
        public bool CanInteract { get; }

        /// <summary>押し続ける物か。</summary>
        public bool IsHold { get; }

        /// <summary>見ている物ではなく、手に持っている物を使うのか。</summary>
        public bool IsInHand { get; }

        /// <summary>時間のかかる作業の進み具合。0〜1。始まっていなければ0。</summary>
        public float Progress { get; }

        public InteractionFocus(string textKey, bool canInteract, bool isHold, bool isInHand = false, float progress = 0f)
        {
            TextKey = textKey;
            CanInteract = canInteract;
            IsHold = isHold;
            IsInHand = isInHand;
            Progress = progress;
        }

        /// <summary>文章と点の見た目が同じか。進み具合は、毎フレーム変わるので比べない。</summary>
        public bool LooksSame(in InteractionFocus other) =>
            TextKey == other.TextKey && CanInteract == other.CanInteract && IsHold == other.IsHold
            && IsInHand == other.IsInHand;
    }
}
