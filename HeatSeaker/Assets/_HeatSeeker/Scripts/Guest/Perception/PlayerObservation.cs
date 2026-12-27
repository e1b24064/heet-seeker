using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>ある瞬間の、Guestから見たPlayerの状況。</summary>
    public readonly struct PlayerObservation
    {
        /// <summary>Playerの場所。</summary>
        public Vector3 Position { get; }

        /// <summary>Playerまでの距離（m）。</summary>
        public float Distance { get; }

        /// <summary>Guestの体の一番近い所からの距離（m）。這いつくばっている時は、足の先までが体になる。</summary>
        public float DistanceFromBody { get; }

        /// <summary>Guestの正面から何度ずれているか。0が正面、180が真後ろ。</summary>
        public float AngleFromFront { get; }

        /// <summary>間に壁や家具があって見えないか。</summary>
        public bool IsBlocked { get; }

        /// <summary>ライターが点いているか。</summary>
        public bool IsLighterLit { get; }

        /// <summary>しゃがんでいるか。</summary>
        public bool IsCrouching { get; }

        /// <summary>この瞬間の時刻（秒）。</summary>
        public float Time { get; }

        public PlayerObservation(Vector3 position, float distance, float distanceFromBody, float angleFromFront,
            bool isBlocked, bool isLighterLit, bool isCrouching, float time)
        {
            Position = position;
            Distance = distance;
            DistanceFromBody = distanceFromBody;
            AngleFromFront = angleFromFront;
            IsBlocked = isBlocked;
            IsLighterLit = isLighterLit;
            IsCrouching = isCrouching;
            Time = time;
        }
    }
}
