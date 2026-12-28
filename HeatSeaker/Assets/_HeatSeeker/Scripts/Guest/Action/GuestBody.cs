namespace HeatSeeker.Guest
{
    /// <summary>行動が使う、Guestの体の部品をまとめたもの。</summary>
    public sealed class GuestBody
    {
        public GuestMover Mover { get; }
        public GuestAnimation Animation { get; }
        public GuestHead Head { get; }
        public GuestGrabSound GrabSound { get; }
        public GuestTension Tension { get; }
        public GuestFeeding Feeding { get; }

        public GuestBody(GuestMover mover, GuestAnimation animation, GuestHead head,
            GuestGrabSound grabSound, GuestTension tension, GuestFeeding feeding)
        {
            Mover = mover;
            Animation = animation;
            Head = head;
            GrabSound = grabSound;
            Tension = tension;
            Feeding = feeding;
        }
    }
}
