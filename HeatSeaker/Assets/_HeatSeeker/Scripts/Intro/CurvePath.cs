using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>4つの点で決まる、なめらかな道（3次ベジェ曲線）。</summary>
    public static class CurvePath
    {
        /// <param name="points">始まり、始まりの向き、終わりの向き、終わりの4つ</param>
        /// <param name="ratio">0で始まり、1で終わり</param>
        public static Vector3 PointAt(Vector3[] points, float ratio)
        {
            float rest = 1f - ratio;
            return points[0] * (rest * rest * rest) + points[1] * (3f * rest * rest * ratio)
                + points[2] * (3f * rest * ratio * ratio) + points[3] * (ratio * ratio * ratio);
        }

        /// <summary>その場所での、進む向き。長さは決まっていない。</summary>
        public static Vector3 DirectionAt(Vector3[] points, float ratio)
        {
            float rest = 1f - ratio;
            return (points[1] - points[0]) * (rest * rest) + (points[2] - points[1]) * (2f * rest * ratio)
                + (points[3] - points[2]) * (ratio * ratio);
        }
    }
}
