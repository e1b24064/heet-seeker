using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 探す。最後に気づいた場所まで行き、左右を見回す。いなければ忘れて終わる。
    /// </summary>
    public sealed class SearchBehaviour : IBehaviour
    {
        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private bool _hasArrived;
        private float _lookSeconds;
        private Vector3 _lookCenter;

        public SearchBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
        }

        public void Enter()
        {
            _hasArrived = false;
            _lookSeconds = 0f;
            // どこにいるか分からないので、顔も相手を追わない
            _body.Head.LooksAtTarget = false;
            _body.Mover.MoveTo(_memory.LastKnownPosition, _tuning.ChaseSpeed);
            _body.Animation.Play(GuestPose.Chase);
        }

        public NodeStatus Tick(float deltaTime)
        {
            if (!_hasArrived)
            {
                if (!_body.Mover.HasArrived) return NodeStatus.Running;

                _hasArrived = true;
                _lookCenter = _body.Mover.transform.forward;
                _body.Mover.Stop();
                _body.Animation.Play(GuestPose.Stand);
            }

            _lookSeconds += deltaTime;
            if (_lookSeconds >= _tuning.SearchSeconds)
            {
                _memory.ForgetLastKnownPosition();
                return NodeStatus.Success;
            }

            // 見回す時間の間に、左と右へ1回ずつ向く
            float swing = Mathf.Sin(_lookSeconds / _tuning.SearchSeconds * 2f * Mathf.PI) * _tuning.SearchAngle;
            _body.Mover.TurnTowards(Quaternion.Euler(0f, swing, 0f) * _lookCenter, deltaTime);
            return NodeStatus.Running;
        }

        public void Exit() => _body.Mover.Stop();
    }
}
