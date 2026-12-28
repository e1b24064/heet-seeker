using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Escape
{
    /// <summary>
    /// キャタピラの通り道。前後の車輪に巻き付いた輪で、横から見て、xが前、yが上（m）。
    /// 0から始めて、底を後ろへ、後ろの車輪を回って、上を前へ進む。
    /// </summary>
    public static class TrackLoop
    {
        /// <summary>前後の車輪の、真ん中からの距離。</summary>
        public const float WheelDistance = 1.3f;
        /// <summary>前後の車輪の高さ。</summary>
        public const float WheelHeight = 0.29f;
        /// <summary>帯の外側の半径。</summary>
        public const float Radius = 0.25f;
        /// <summary>鉄の歯の数。</summary>
        public const int CleatCount = 52;

        private const float Straight = WheelDistance * 2f;
        private const float Turn = Mathf.PI * Radius;
        private const float CleatHeight = 0.04f;
        private const float CleatLength = 0.036f;

        /// <summary>1周の長さ（m）。</summary>
        public const float Length = (Straight + Turn) * 2f;

        /// <param name="distance">輪に沿って進んだ距離（m）。1周を超えてもよい</param>
        /// <param name="outward">その場所での、輪の外の向き</param>
        public static Vector2 PointAt(float distance, out Vector2 outward)
        {
            float along = Mathf.Repeat(distance, Length);
            if (along < Straight)
            {
                outward = new Vector2(0f, -1f);
                return new Vector2(WheelDistance - along, WheelHeight - Radius);
            }
            along -= Straight;
            if (along < Turn) return OnWheel(-WheelDistance, -Mathf.PI / 2f - along / Radius, out outward);
            along -= Turn;
            if (along < Straight)
            {
                outward = new Vector2(0f, 1f);
                return new Vector2(along - WheelDistance, WheelHeight + Radius);
            }
            return OnWheel(WheelDistance, Mathf.PI / 2f - (along - Straight) / Radius, out outward);
        }

        private static Vector2 OnWheel(float center, float angle, out Vector2 outward)
        {
            outward = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            return new Vector2(center, WheelHeight) + outward * Radius;
        }

        /// <summary>
        /// 鉄の歯の、面の角を並べる。1面4つで、外から見て左下、右下、右上、左上の順。
        /// 数と順番はいつも同じなので、進んだ距離だけを変えて呼び直すと、歯が回って見える。
        /// </summary>
        /// <param name="distance">進んだ距離（m）</param>
        /// <param name="halfWidth">歯の幅の半分（m）</param>
        public static void WriteCleats(float distance, float halfWidth, List<Vector3> corners)
        {
            corners.Clear();
            for (int i = 0; i < CleatCount; i++)
            {
                Vector2 root = PointAt(distance + i * Length / CleatCount, out Vector2 outward);
                // 進む向き。底では後ろへ進む
                Vector2 ahead = new Vector2(outward.y, -outward.x) * (CleatLength / 2f);
                Vector2 tip = root + outward * CleatHeight;
                Vector3 a = At(root + ahead, -halfWidth), b = At(root + ahead, halfWidth);
                Vector3 c = At(tip + ahead, halfWidth), d = At(tip + ahead, -halfWidth);
                Vector3 e = At(root - ahead, -halfWidth), f = At(root - ahead, halfWidth);
                Vector3 g = At(tip - ahead, halfWidth), h = At(tip - ahead, -halfWidth);
                AddFace(corners, b, a, d, c);
                AddFace(corners, e, f, g, h);
                AddFace(corners, h, g, c, d);
                AddFace(corners, a, e, h, d);
                AddFace(corners, f, b, c, g);
            }
        }

        private static Vector3 At(Vector2 side, float x) => new Vector3(x, side.y, side.x);

        private static void AddFace(List<Vector3> corners, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            corners.Add(a);
            corners.Add(b);
            corners.Add(c);
            corners.Add(d);
        }
    }
}
