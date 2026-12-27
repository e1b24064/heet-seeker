using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>相手の頭の前に、Guestの顔をどう置くか。</summary>
    public readonly struct FaceHold
    {
        /// <summary>相手の頭から顔までの距離（m）。</summary>
        public float Distance { get; }

        /// <summary>視線の先に置く所。0が口、1が目。</summary>
        public float Focus { get; }

        /// <summary>顔の傾き。identityなら、まっすぐ向き合う。</summary>
        public Quaternion Tilt { get; }

        /// <summary>視線の先から、右と上へどれだけずらすか（m）。</summary>
        public Vector2 Aside { get; }

        public FaceHold(float distance, float focus, Quaternion tilt, Vector2 aside)
        {
            Distance = distance;
            Focus = focus;
            Tilt = tilt;
            Aside = aside;
        }
    }
}
