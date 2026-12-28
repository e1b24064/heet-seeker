using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>置く場所が決まった窓。館の外に面した、1マス分の壁に付く。</summary>
    public readonly struct PlacedWindow
    {
        /// <summary>窓のある部屋。廊下のこともある。</summary>
        public readonly RoomKind Space;
        /// <summary>窓の内側のマス</summary>
        public readonly Vector2Int Cell;
        /// <summary>窓の外側のマス。どこでもない場所</summary>
        public readonly Vector2Int Outside;
        /// <summary>床の近くから天井まである、大きい窓か</summary>
        public readonly bool IsTall;
        public readonly bool IsBroken;

        /// <summary>壁の上の、窓の真ん中。マスで数える。</summary>
        public Vector2 Center => new Vector2(Cell.x + Outside.x + 1f, Cell.y + Outside.y + 1f) * 0.5f;

        /// <summary>館の内側の向き。</summary>
        public Vector2 Inward => new Vector2(Cell.x - Outside.x, Cell.y - Outside.y);

        public GridEdge Edge => GridEdge.Between(Cell, Outside);

        public PlacedWindow(RoomKind space, Vector2Int cell, Vector2Int outside, bool isTall, bool isBroken)
        {
            Space = space;
            Cell = cell;
            Outside = outside;
            IsTall = isTall;
            IsBroken = isBroken;
        }

        public PlacedWindow Break() => new PlacedWindow(Space, Cell, Outside, IsTall, isBroken: true);
    }
}
