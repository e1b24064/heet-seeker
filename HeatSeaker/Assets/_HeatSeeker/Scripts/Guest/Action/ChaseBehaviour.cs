using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 追う。普段の顔で見つけた時は、衝撃の音と一緒に顔が裂け、それから走り出す。
    /// 探している途中でまた見つけた時は、すぐに走り出す。
    /// 暖炉で這いつくばっていた時は、ゆっくり立ち上がりながら振り向く。
    /// </summary>
    public sealed class ChaseBehaviour : IBehaviour
    {
        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private float _revealSeconds;
        private bool _isRising;
        private float _secondsToHit;
        private bool _hasHit;

        public ChaseBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
        }

        public void Enter()
        {
            _body.Head.LooksAtTarget = true;
            _hasHit = false;
            _secondsToHit = 0f;
            _isRising = _body.Animation.Current == GuestPose.WarmHands;
            if (_isRising)
            {
                // 裂けた顔だけが先にゆっくりこちらを向き、体が後から付いてくる
                _body.Head.LookSpeedScale = _tuning.RiseLookScale;
                _revealSeconds = _tuning.RiseSeconds;
                // 立ち上がる間は静かなままにして、走り出す瞬間に鳴らす
                _secondsToHit = _revealSeconds;
                _body.Tension.Rise(_secondsToHit);
                _body.Mover.Stop();
                _body.Animation.Play(GuestPose.Stand);
                return;
            }

            _revealSeconds = _body.Head.IsTorn ? 0f : _tuning.RevealSeconds;
            _body.Head.SetTorn(true);
            if (_revealSeconds <= 0f) return;
            _secondsToHit = Mathf.Min(_tuning.ShockDelay, _revealSeconds);
            _body.Tension.Rise(_secondsToHit);
            _body.Mover.Stop();
            _body.Animation.Play(GuestPose.Stand);
        }

        public NodeStatus Tick(float deltaTime)
        {
            Vector3 toPlayer = _memory.LastKnownPosition - _body.Mover.transform.position;

            UpdateHit(deltaTime);

            if (_revealSeconds > 0f)
            {
                _revealSeconds -= deltaTime;
                if (_isRising) _body.Mover.TurnTowards(toPlayer, deltaTime, _tuning.RiseTurnSpeed);
                else _body.Mover.TurnTowards(toPlayer, deltaTime);
                if (_revealSeconds <= 0f) _body.Head.LookSpeedScale = 1f;
                return NodeStatus.Running;
            }

            // 壁越しに熱を感じているだけの時は、近くても捕まえられない
            if (_memory.PlayerDistance <= _tuning.ReachDistance && _memory.CanSeePlayer)
            {
                _memory.IsGrabbingPlayer = true;
                return NodeStatus.Success;
            }

            _body.Mover.MoveTo(_memory.LastKnownPosition, _tuning.ChaseSpeed);
            _body.Animation.Play(GuestPose.Chase);
            return NodeStatus.Running;
        }

        private void UpdateHit(float deltaTime)
        {
            if (_hasHit) return;
            _secondsToHit -= deltaTime;
            if (_secondsToHit > 0f) return;

            _hasHit = true;
            _body.Tension.Hit();
        }

        public void Exit()
        {
            _body.Head.LookSpeedScale = 1f;
            _body.Mover.Stop();
        }
    }
}
