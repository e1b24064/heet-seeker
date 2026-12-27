using UnityEngine;

namespace HeatSeeker.Core
{
    /// <summary>
    /// 2階建ての館での距離。同じ階や階段の途中なら、高さの違いを無視する。
    /// 違う階なら、床を挟んで熱も手も届かないように、ずっと遠いことにする。
    /// </summary>
    public static class FloorDistance
    {
        // 階段の途中にいる人同士は、これくらいの高さの差がつく
        private const float SameFloorHeight = 2f;
        private const float GapPerMeter = 10f;

        /// <summary>足元の場所どうしの距離（m）。</summary>
        public static float Between(Vector3 from, Vector3 to)
        {
            Vector3 offset = to - from;
            float height = offset.y;
            offset.y = 0f;
            return Measure(offset.magnitude, height);
        }

        /// <param name="flat">高さを無視した距離（m）</param>
        /// <param name="height">高さの違い（m）</param>
        public static float Measure(float flat, float height)
        {
            float gap = Mathf.Abs(height) - SameFloorHeight;
            return gap > 0f ? flat + gap * GapPerMeter : flat;
        }
    }
}
