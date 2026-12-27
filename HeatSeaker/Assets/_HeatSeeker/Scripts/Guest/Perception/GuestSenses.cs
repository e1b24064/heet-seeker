namespace HeatSeeker.Guest
{
    /// <summary>
    /// 見える、熱を感じるの決まり。結果を記憶に書くだけで、どう動くかは決めない。
    /// シーンがなくてもテストできる。
    /// </summary>
    public sealed class GuestSenses
    {
        private readonly float _sightDistanceInDark;
        private readonly float _sightDistanceOfCrouching;
        private readonly float _sightDistanceOfFlame;
        private readonly float _sightAngle;
        private readonly float _heatDistance;
        private readonly float _bodyHeatDistance;
        private readonly float _touchDistance;

        /// <param name="sightDistanceInDark">火が消えている時に見える距離（m）</param>
        /// <param name="sightDistanceOfCrouching">火を消してしゃがんでいる時に見える距離（m）</param>
        /// <param name="sightDistanceOfFlame">火が点いている時に見える距離（m）</param>
        /// <param name="sightAngle">見える範囲の角度。左右の合計</param>
        /// <param name="heatDistance">壁越しでもライターの熱を感じる距離（m）</param>
        /// <param name="bodyHeatDistance">火がなくても、体の熱を感じる距離（m）。壁越しには感じない</param>
        /// <param name="touchDistance">暖炉に夢中でも気づく、体に触れそうな距離（m）</param>
        public GuestSenses(float sightDistanceInDark, float sightDistanceOfCrouching, float sightDistanceOfFlame,
            float sightAngle, float heatDistance, float bodyHeatDistance, float touchDistance)
        {
            _sightDistanceInDark = sightDistanceInDark;
            _sightDistanceOfCrouching = sightDistanceOfCrouching;
            _sightDistanceOfFlame = sightDistanceOfFlame;
            _sightAngle = sightAngle;
            _heatDistance = heatDistance;
            _bodyHeatDistance = bodyHeatDistance;
            _touchDistance = touchDistance;
        }

        /// <summary>今の状況から、気づいているかを調べて記憶に書く。</summary>
        public void Update(in PlayerObservation observation, GuestMemory memory)
        {
            // 暗い館なので、火を持っている人だけが遠くから見える。火があれば、しゃがんでも目立つ
            float sightDistance = observation.IsLighterLit ? _sightDistanceOfFlame
                : observation.IsCrouching ? _sightDistanceOfCrouching
                : _sightDistanceInDark;

            bool canSee = !observation.IsBlocked
                && observation.Distance <= sightDistance
                && observation.AngleFromFront <= _sightAngle / 2f;

            // 熱は、壁があっても後ろからでも伝わる。その代わり、近くにいる時だけ
            bool feelsLighterHeat = observation.IsLighterLit && observation.Distance <= _heatDistance;
            bool feelsBodyHeat = !observation.IsBlocked && observation.Distance <= _bodyHeatDistance;

            memory.Write(canSee, canSee && observation.IsLighterLit, feelsLighterHeat || feelsBodyHeat, observation);
            UpdateDistraction(memory, !observation.IsBlocked && observation.DistanceFromBody <= _touchDistance);
        }

        // 暖炉の火より、Playerに気を取られるかどうか。
        // 暖炉の方がずっと熱いので、ライターの火にも、近くを通る人にも
        // 気を取られない。体に触れそうになった時だけ
        private static void UpdateDistraction(GuestMemory memory, bool isAlmostTouched)
        {
            if (memory.IsPlayerInSafeZone || !memory.KnowsWherePlayerIs)
                memory.IsDistractedByPlayer = false;
            else if (isAlmostTouched)
                memory.IsDistractedByPlayer = true;
            // どちらでもない時は変えない。一度気を取られたら、見失うまで追い続ける
        }
    }
}
