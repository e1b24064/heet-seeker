using HeatSeeker.Core.BehaviourTrees;

namespace HeatSeeker.Guest
{
    /// <summary>Guestができる行動の一式。中身は、判断とは別に差し替えられる。</summary>
    public sealed class GuestBehaviours
    {
        public IBehaviour Stunned { get; set; }
        public IBehaviour Grab { get; set; }
        public IBehaviour WarmHands { get; set; }
        public IBehaviour Chase { get; set; }
        public IBehaviour Search { get; set; }
        public IBehaviour Wander { get; set; }
    }
}
