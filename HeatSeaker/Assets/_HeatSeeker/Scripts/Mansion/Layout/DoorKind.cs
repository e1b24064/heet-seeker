namespace HeatSeeker.Mansion
{
    public enum DoorKind
    {
        /// <summary>扉がなく、そのまま通れる</summary>
        Open,
        Normal,
        /// <summary>凍っていて、溶かすまで通れない</summary>
        Frozen,
        /// <summary>鍵が要る</summary>
        Locked,
        /// <summary>板で打ち付けてあり、開かない。館がまだ続いているように見せる</summary>
        Boarded,
    }
}
