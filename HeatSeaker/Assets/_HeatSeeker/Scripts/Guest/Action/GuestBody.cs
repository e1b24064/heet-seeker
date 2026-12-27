namespace HeatSeeker.Guest
{
    /// <summary>行動が使う、Guestの体の部品をまとめたもの。</summary>
    public sealed class GuestBody
    {
        public GuestMover Mover { get; }
        public GuestAnimation Animation { get; }
        public GuestHead Head { get; }

        public GuestBody(GuestMover mover, GuestAnimation animation, GuestHead head)
        {
            Mover = mover;
            Animation = animation;
            Head = head;
        }
    }
}
