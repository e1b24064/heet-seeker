using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>これから歩く道が、出入り口を通るか調べる。</summary>
    public static class DoorRoute
    {
        // 壁の角ぎりぎりを通る道も、通るうちに入れる（m）
        private const float SideMargin = 0.1f;
        private const float SameFloorHeight = 1.5f;

        /// <summary>出入り口を通るまでに歩く長さ（m）。通らなければnull。</summary>
        /// <param name="corners">今いる場所から始まる、道の曲がり角</param>
        /// <param name="count">曲がり角の数</param>
        /// <param name="center">出入り口の真ん中の、床の場所</param>
        /// <param name="along">壁に沿った向き</param>
        /// <param name="width">出入り口の幅（m）</param>
        public static float? DistanceTo(Vector3[] corners, int count, Vector3 center, Vector3 along, float width)
        {
            Vector3 across = new Vector3(-along.z, 0f, along.x);
            float walked = 0f;
            for (int i = 0; i + 1 < count; i++)
            {
                Vector3 step = corners[i + 1] - corners[i];
                float length = new Vector2(step.x, step.z).magnitude;
                float from = Vector3.Dot(corners[i] - center, across);
                float to = Vector3.Dot(corners[i + 1] - center, across);
                if (from * to <= 0f && !Mathf.Approximately(from, to))
                {
                    float ratio = from / (from - to);
                    Vector3 crossing = corners[i] + step * ratio - center;
                    if (Mathf.Abs(Vector3.Dot(crossing, along)) <= width / 2f + SideMargin && Mathf.Abs(crossing.y) < SameFloorHeight)
                        return walked + length * ratio;
                }
                walked += length;
            }
            return null;
        }
    }
}
