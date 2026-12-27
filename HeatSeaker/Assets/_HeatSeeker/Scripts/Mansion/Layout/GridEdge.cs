using System;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>隣り合う2マスの境目。壁か扉が立つ所。</summary>
    public readonly struct GridEdge : IEquatable<GridEdge>
    {
        /// <summary>境目の、手前か左の端。マスの角で数える。</summary>
        public readonly Vector2Int Start;
        /// <summary>左右に伸びているか。falseなら奥へ伸びている。</summary>
        public readonly bool IsAlongX;

        public GridEdge(Vector2Int start, bool isAlongX)
        {
            Start = start;
            IsAlongX = isAlongX;
        }

        /// <summary>隣り合う2マスの境目。</summary>
        public static GridEdge Between(Vector2Int a, Vector2Int b) =>
            new GridEdge(new Vector2Int(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)), a.x == b.x);

        /// <summary>同じ向きに、いくつか先の境目。</summary>
        public GridEdge Next(int steps) =>
            new GridEdge(Start + (IsAlongX ? new Vector2Int(steps, 0) : new Vector2Int(0, steps)), IsAlongX);

        public bool Equals(GridEdge other) =>
            Start.x == other.Start.x && Start.y == other.Start.y && IsAlongX == other.IsAlongX;

        public override bool Equals(object other) => other is GridEdge edge && Equals(edge);

        public override int GetHashCode() => (Start.x * 397 ^ Start.y) * 2 + (IsAlongX ? 1 : 0);
    }
}
