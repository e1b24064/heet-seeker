using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 玄関から奥へ伸び、途中で横にずれる廊下。まっすぐ見通せると、先に何がいるか分かってしまう。
    /// 手前と奥の左右に、部屋を並べる4つの列ができる。
    /// </summary>
    internal sealed class CorridorShape
    {
        public const int RowCount = 4;

        private readonly int _frontLength;
        private readonly int _backLength;
        private readonly int _bend;

        public IReadOnlyList<Vector2Int> Cells { get; }

        /// <param name="frontLength">曲がるまでの長さ</param>
        /// <param name="backLength">曲がった後の長さ</param>
        /// <param name="bend">横にずれるマス数。負なら左</param>
        public CorridorShape(int frontLength, int backLength, int bend)
        {
            _frontLength = frontLength;
            _backLength = backLength;
            _bend = bend;

            var cells = new List<Vector2Int>();
            for (int y = 0; y <= frontLength; y++) cells.Add(new Vector2Int(0, y));
            for (int step = 1; step <= Math.Abs(bend); step++)
                cells.Add(new Vector2Int(step * Math.Sign(bend), frontLength));
            for (int y = 1; y <= backLength; y++) cells.Add(new Vector2Int(bend, frontLength + y));
            Cells = cells;
        }

        public static bool IsBack(int row) => row >= 2;

        public int LengthOf(int row) => IsBack(row) ? _backLength : _frontLength;

        /// <summary>列の中で、始まりからoffsetマス進んだ所に置いた部屋の範囲。</summary>
        public RectInt PlaceIn(int row, int offset, RoomKind room)
        {
            int depth = RoomCatalog.DepthOf(room);
            int corridorX = IsBack(row) ? _bend : 0;
            int startY = IsBack(row) ? _frontLength + 1 : 0;
            bool isLeft = row % 2 == 0;
            return new RectInt(isLeft ? corridorX - depth : corridorX + 1, startY + offset,
                depth, RoomCatalog.LengthOf(room));
        }
    }
}
