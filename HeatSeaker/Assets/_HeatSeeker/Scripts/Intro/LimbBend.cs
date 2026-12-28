using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>腕や脚の先を決まった場所に届かせる時の、ひじやひざの場所の計算。</summary>
    public static class LimbBend
    {
        /// <param name="root">肩か、脚の付け根</param>
        /// <param name="target">手首か、足首を置きたい場所</param>
        /// <param name="bendTo">ひじやひざを曲げる向き</param>
        /// <param name="upper">付け根から関節までの長さ</param>
        /// <param name="lower">関節から先までの長さ</param>
        /// <returns>関節の場所。届かない時は、まっすぐ伸ばした場所</returns>
        public static Vector3 FindJoint(Vector3 root, Vector3 target, Vector3 bendTo, float upper, float lower)
        {
            Vector3 toTarget = target - root;
            float distance = Mathf.Clamp(toTarget.magnitude, Mathf.Abs(upper - lower) + 0.001f, upper + lower - 0.001f);
            Vector3 along = toTarget.normalized;
            // 三角形の3辺の長さから、関節を下ろした垂線の足の場所を出す
            float foot = (upper * upper - lower * lower + distance * distance) / (2f * distance);
            float height = Mathf.Sqrt(Mathf.Max(upper * upper - foot * foot, 0f));
            Vector3 side = (bendTo - along * Vector3.Dot(bendTo, along)).normalized;
            return root + along * foot + side * height;
        }
    }
}
