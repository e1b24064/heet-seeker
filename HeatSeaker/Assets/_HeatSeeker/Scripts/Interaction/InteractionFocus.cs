namespace HeatSeeker.Interaction
{
    /// <summary>今見ている物について、画面に伝えること。</summary>
    public readonly struct InteractionFocus
    {
        /// <summary>出す文章の名前（TextKeys）。伝えることがなければnull。</summary>
        public string TextKey { get; }

        /// <summary>今、使うキーで何かが起きるか。</summary>
        public bool CanInteract { get; }

        /// <summary>押し続ける物か。</summary>
        public bool IsHold { get; }

        public InteractionFocus(string textKey, bool canInteract, bool isHold)
        {
            TextKey = textKey;
            CanInteract = canInteract;
            IsHold = isHold;
        }

        public bool Equals(in InteractionFocus other) =>
            TextKey == other.TextKey && CanInteract == other.CanInteract && IsHold == other.IsHold;
    }
}
