using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>2つの場所をつなぐ扉。隣り合う2マスの境目にある。</summary>
    public readonly struct Doorway
    {
        public readonly RoomKind Room;
        /// <summary>扉の向こう側</summary>
        public readonly RoomKind Beyond;
        /// <summary>Room側のマス</summary>
        public readonly Vector2Int Cell;
        /// <summary>Beyond側のマス</summary>
        public readonly Vector2Int BeyondCell;
        public readonly DoorKind Kind;

        public Doorway(RoomKind room, RoomKind beyond, Vector2Int cell, Vector2Int beyondCell, DoorKind kind)
        {
            Room = room;
            Beyond = beyond;
            Cell = cell;
            BeyondCell = beyondCell;
            Kind = kind;
        }

        public bool Touches(RoomKind room) => Room == room || Beyond == room;

        public Doorway As(DoorKind kind) => new Doorway(Room, Beyond, Cell, BeyondCell, kind);
    }
}
