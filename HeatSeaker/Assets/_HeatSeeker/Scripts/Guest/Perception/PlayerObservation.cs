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

        /// <summary>Guestの正面から何度ずれているか。0が正面、180が真後ろ。</summary>
        public float AngleFromFront { get; }

        /// <summary>間に壁や家具があって見えないか。</summary>
        public bool IsBlocked { get; }

        /// <summary>ライターが点いているか。</summary>
        public bool IsLighterLit { get; }

        /// <summary>この瞬間の時刻（秒）。</summary>
        public float Time { get; }

        public PlayerObservation(Vector3 position, float distance, float angleFromFront,
            bool isBlocked, bool isLighterLit, float time)
        {
            Position = position;
            Distance = distance;
            AngleFromFront = angleFromFront;
            IsBlocked = isBlocked;
            IsLighterLit = isLighterLit;
            Time = time;
        }
    }
}
