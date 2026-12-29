using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>階段の寸法（m）。当たり判定と見た目で、同じ値を使う。両端の1マスは踊り場にする。</summary>
    internal readonly struct StairsShape
    {
        public const int StepCount = 16;

        public readonly float Left, Right, Front, Back;

        public float StepDepth => (Back - Front) / StepCount;

        public float StepHeight => RoomCatalog.FloorHeight / StepCount;

        private StairsShape(RectInt area)
        {
            Left = area.xMin * RoomCatalog.CellSize;
            Right = area.xMax * RoomCatalog.CellSize;
            Front = (area.yMin + 1) * RoomCatalog.CellSize;
            Back = (area.yMax - 1) * RoomCatalog.CellSize;
        }

        public static StairsShape Of(RectInt area) => new StairsShape(area);
    }
}
