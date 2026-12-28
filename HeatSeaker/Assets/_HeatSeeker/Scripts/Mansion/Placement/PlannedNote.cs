namespace HeatSeeker.Mansion
{
    /// <summary>どの部屋に、何枚目のメモを置くか。</summary>
    public readonly struct PlannedNote
    {
        /// <summary>0から数える</summary>
        public readonly int Number;
        public readonly RoomKind Room;

        public PlannedNote(int number, RoomKind room)
        {
            Number = number;
            Room = room;
        }
    }
}
