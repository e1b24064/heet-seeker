using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// Guestが今知っていること。知覚が書き込み、判断が読む。
    /// </summary>
    public sealed class GuestMemory
    {
        /// <summary>Playerが見えているか。</summary>
        public bool CanSeePlayer { get; private set; }

        /// <summary>熱を感じているか。近くのライター（壁越しでも）か、すぐそばの体の熱。</summary>
        public bool FeelsHeat { get; private set; }

        /// <summary>火の点いたライターが見えているか。</summary>
        public bool CanSeeFlame { get; private set; }

        /// <summary>動いているエンジンの熱に取り憑かれているか。trueの間は、どこにいてもPlayerの場所が分かる。</summary>
        public bool IsObsessed { get; private set; }

        /// <summary>取り憑かれているエンジンの場所。IsObsessedがtrueの時だけ意味がある。</summary>
        public Vector3 EnginePosition { get; private set; }

        /// <summary>見えているか、熱を感じていて、今どこにいるか分かっている。</summary>
        public bool KnowsWherePlayerIs => CanSeePlayer || FeelsHeat || IsObsessed;

        /// <summary>最後にいた場所を覚えているか。</summary>
        public bool HasLastKnownPosition { get; private set; }

        /// <summary>Playerが最後にいた場所。HasLastKnownPositionがtrueの時だけ意味がある。</summary>
        public Vector3 LastKnownPosition { get; private set; }

        /// <summary>最後に気づいていた時刻（秒）。</summary>
        public float LastKnownTime { get; private set; }

        /// <summary>さっきまで気づいていたのに、今はどこにいるか分からない。</summary>
        public bool HasLostPlayer => HasLastKnownPosition && !KnowsWherePlayerIs;

        /// <summary>Playerとの距離（m）。</summary>
        public float PlayerDistance { get; private set; } = float.PositiveInfinity;

        /// <summary>暖炉よりPlayerを優先するか。見失うか、安全圏に入られるまで続く。</summary>
        public bool IsDistractedByPlayer { get; set; }

        /// <summary>火の点いた暖炉に気づいているか。</summary>
        public bool IsFireplaceBurning { get; set; }

        /// <summary>気づいている暖炉の場所。IsFireplaceBurningがtrueの時だけ意味がある。</summary>
        public Vector3 FireplacePosition { get; private set; }

        /// <summary>気づいている暖炉の前の向き。</summary>
        public Vector3 FireplaceForward { get; private set; }

        /// <summary>近づけない範囲の半径（m）。</summary>
        public float FireplaceSafeRadius { get; private set; }

        /// <summary>Playerが暖炉の安全圏にいるか。</summary>
        public bool IsPlayerInSafeZone { get; set; }

        /// <summary>剥がされて怯んでいるか。捕まえる行動が始め、怯む行動が終わらせる。</summary>
        public bool IsStunned { get; set; }

        /// <summary>Playerを捕まえているか。追う行動が始め、捕まえる行動が終わらせる。</summary>
        public bool IsGrabbingPlayer { get; set; }

        /// <summary>知覚の結果を書き込む。</summary>
        public void Write(bool canSeePlayer, bool canSeeFlame, bool feelsHeat, in PlayerObservation observation)
        {
            CanSeePlayer = canSeePlayer;
            CanSeeFlame = canSeeFlame;
            FeelsHeat = feelsHeat;
            PlayerDistance = observation.Distance;

            if (!KnowsWherePlayerIs) return;

            HasLastKnownPosition = true;
            LastKnownPosition = observation.Position;
            LastKnownTime = observation.Time;
        }

        /// <summary>燃えている暖炉に気づいたことを書き込む。</summary>
        public void WriteFireplace(Vector3 position, Vector3 forward, float safeRadius)
        {
            IsFireplaceBurning = true;
            FireplacePosition = position;
            FireplaceForward = forward;
            FireplaceSafeRadius = safeRadius;
        }

        /// <summary>エンジンの熱に取り憑かれる。やめるまで、Playerを見失わない。</summary>
        public void Obsess(Vector3 enginePosition)
        {
            IsObsessed = true;
            EnginePosition = enginePosition;
        }

        /// <summary>取り憑かれた状態を終わらせる。</summary>
        public void CalmDown() => IsObsessed = false;

        /// <summary>最後にいた場所を忘れる。探し終えて、いなかった時に使う。</summary>
        public void ForgetLastKnownPosition() => HasLastKnownPosition = false;
    }
}
