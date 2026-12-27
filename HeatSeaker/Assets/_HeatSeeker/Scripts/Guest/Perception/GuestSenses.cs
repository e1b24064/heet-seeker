namespace HeatSeeker.Guest
{
    /// <summary>
    /// 見える、熱を感じるの決まり。結果を記憶に書くだけで、どう動くかは決めない。
    /// シーンがなくてもテストできる。
    /// </summary>
    public sealed class GuestSenses
    {
        private readonly float _sightDistanceInDark;
        private readonly float _sightDistanceOfFlame;
        private readonly float _sightAngle;
        private readonly float _heatDistance;
        private readonly float _bodyHeatDistance;

        /// <param name="sightDistanceInDark">火が消えている時に見える距離（m）</param>
        /// <param name="sightDistanceOfFlame">火が点いている時に見える距離（m）</param>
        /// <param name="sightAngle">見える範囲の角度。左右の合計</param>
        /// <param name="heatDistance">壁越しでもライターの熱を感じる距離（m）</param>
        /// <param name="bodyHeatDistance">火がなくても、体の熱を感じる距離（m）。壁越しには感じない</param>
        public GuestSenses(float sightDistanceInDark, float sightDistanceOfFlame, float sightAngle,
            float heatDistance, float bodyHeatDistance)
        {
            _sightDistanceInDark = sightDistanceInDark;
            _sightDistanceOfFlame = sightDistanceOfFlame;
            _sightAngle = sightAngle;
            _heatDistance = heatDistance;
            _bodyHeatDistance = bodyHeatDistance;
        }

        /// <summary>今の状況から、気づいているかを調べて記憶に書く。</summary>
        public void Update(in PlayerObservation observation, GuestMemory memory)
        {
            // 暗い館なので、火を持っている人だけが遠くから見える
            float sightDistance = observation.IsLighterLit ? _sightDistanceOfFlame : _sightDistanceInDark;

            bool canSee = !observation.IsBlocked
                && observation.Distance <= sightDistance
                && observation.AngleFromFront <= _sightAngle / 2f;

            // 熱は、壁があっても後ろからでも伝わる。その代わり、近くにいる時だけ
            bool feelsLighterHeat = observation.IsLighterLit && observation.Distance <= _heatDistance;
            bool feelsBodyHeat = !observation.IsBlocked && observation.Distance <= _bodyHeatDistance;

            memory.Write(canSee, canSee && observation.IsLighterLit, feelsLighterHeat || feelsBodyHeat, observation);
            UpdateDistraction(memory, feelsBodyHeat);
        }

        // 暖炉の火より、Playerに気を取られるかどうか
        private static void UpdateDistraction(GuestMemory memory, bool feelsBodyHeat)
        {
            if (memory.IsPlayerInSafeZone || !memory.KnowsWherePlayerIs)
                memory.IsDistractedByPlayer = false;
            else if (memory.CanSeeFlame || feelsBodyHeat)
                memory.IsDistractedByPlayer = true;
            // どちらでもない時は変えない。一度気を取られたら、見失うまで追い続ける
        }
    }
}
