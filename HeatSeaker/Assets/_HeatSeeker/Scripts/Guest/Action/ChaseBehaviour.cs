using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 追う。普段の顔で見つけた時は、立ち止まって顔が裂けてから走り出す。
    /// 探している途中でまた見つけた時は、すぐに走り出す。
    /// 暖炉で屈んでいた時は、ゆっくり立ち上がりながら振り向く。
    /// </summary>
    public sealed class ChaseBehaviour : IBehaviour
    {
        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private float _revealSeconds;
        private bool _isRising;

        public ChaseBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
        }

        public void Enter()
        {
            _body.Head.LooksAtTarget = true;
            _isRising = _body.Animation.Current == GuestPose.WarmHands;
            if (_isRising)
            {
                // 普段の顔のまま振り向き、向き終わる頃に裂ける
                _revealSeconds = _tuning.RiseSeconds;
                _body.Mover.Stop();
                _body.Animation.Play(GuestPose.Stand, _tuning.RiseSeconds * 0.6f);
                return;
            }

            _revealSeconds = _body.Head.IsTorn ? 0f : _tuning.RevealSeconds;
            _body.Head.SetTorn(true);
            if (_revealSeconds <= 0f) return;
            _body.Mover.Stop();
            _body.Animation.Play(GuestPose.Stand);
        }

        public NodeStatus Tick(float deltaTime)
        {
            Vector3 toPlayer = _memory.LastKnownPosition - _body.Mover.transform.position;

            if (_revealSeconds > 0f)
            {
                _revealSeconds -= deltaTime;
                if (_isRising) Rise(toPlayer, deltaTime);
                else _body.Mover.TurnTowards(toPlayer, deltaTime);
                return NodeStatus.Running;
            }

            // すぐ目の前まで来た。捕まえる処理（#12）ができるまでは、ここで止まる
            if (_memory.PlayerDistance <= _tuning.ReachDistance)
            {
                _body.Mover.Stop();
                _body.Mover.TurnTowards(toPlayer, deltaTime);
                _body.Animation.Play(GuestPose.Stand);
                return NodeStatus.Running;
            }

            _body.Mover.MoveTo(_memory.LastKnownPosition, _tuning.ChaseSpeed);
            _body.Animation.Play(GuestPose.Chase);
            return NodeStatus.Running;
        }

        public void Exit() => _body.Mover.Stop();

        private void Rise(Vector3 toPlayer, float deltaTime)
        {
            _body.Mover.TurnTowards(toPlayer, deltaTime, _tuning.RiseTurnSpeed);
            if (_revealSeconds <= _tuning.RevealSeconds) _body.Head.SetTorn(true);
        }
    }
}
