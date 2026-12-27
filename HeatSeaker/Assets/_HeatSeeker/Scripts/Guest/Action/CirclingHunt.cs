using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 大きな物の周りをぐるぐる回る相手の追い詰め方。
    /// 普段はゆっくり詰め、不規則に急に速くなり、時々逆回りで待ち伏せる。
    /// 同じ速さで追い続けると、必ず捕まるか、読まれて捕まらないかのどちらかになるため。
    /// </summary>
    public sealed class CirclingHunt
    {
        // 相手が反対側にいる時だけ、逆に回っても近づける
        private const float MinFeintAngle = 100f;
        private const float WaypointRadius = 2.3f;

        private readonly GuestTuning _tuning;
        private Mode _mode;
        private float _seconds;
        private float _feintSide;

        /// <summary>今の速さ（m/秒）。</summary>
        public float Speed => _mode == Mode.Rush ? _tuning.CircleRushSpeed : _tuning.CircleSpeed;

        public CirclingHunt(GuestTuning tuning)
        {
            _tuning = tuning;
            Reset();
        }

        /// <summary>ゆっくり詰めるところから始める。</summary>
        public void Reset()
        {
            _mode = Mode.Stalk;
            _seconds = Random.Range(_tuning.CircleStalkMin, _tuning.CircleStalkMax);
        }

        /// <summary>次に向かう場所を決める。</summary>
        /// <param name="self">Guestの場所</param>
        /// <param name="prey">相手の場所</param>
        /// <param name="center">周りを回っている物の真ん中</param>
        public Vector3 Tick(float deltaTime, Vector3 self, Vector3 prey, Vector3 center)
        {
            Vector3 fromCenter = self - center;
            fromCenter.y = 0f;
            Vector3 toPrey = prey - center;
            toPrey.y = 0f;
            // 正なら、時計回りの方が近い
            float angle = Vector3.SignedAngle(fromCenter, toPrey, Vector3.up);

            _seconds -= deltaTime;
            if (_seconds <= 0f) ChangeMode(angle);
            if (_mode != Mode.Feint) return prey;

            return center + Quaternion.Euler(0f, 90f * _feintSide, 0f) * fromCenter.normalized * WaypointRadius;
        }

        private void ChangeMode(float angle)
        {
            if (_mode == Mode.Rush)
            {
                Reset();
                return;
            }

            bool canFeint = _mode == Mode.Stalk && Mathf.Abs(angle) >= MinFeintAngle;
            if (canFeint && Random.value < _tuning.CircleFeintChance)
            {
                _mode = Mode.Feint;
                _seconds = Random.Range(0.7f, 1.3f);
                _feintSide = angle > 0f ? -1f : 1f;
                return;
            }

            _mode = Mode.Rush;
            _seconds = _tuning.CircleRushSeconds;
        }

        private enum Mode
        {
            Stalk,
            Rush,
            Feint,
        }
    }
}
