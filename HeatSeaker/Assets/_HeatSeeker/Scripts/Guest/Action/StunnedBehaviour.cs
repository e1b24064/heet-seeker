using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 怯む。剥がされた勢いで後ろへよろけ、しばらく震えて動けない。
    /// </summary>
    public sealed class StunnedBehaviour : IBehaviour
    {
        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private Vector3 _away;
        private float _seconds;

        public StunnedBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
        }

        public void Enter()
        {
            _seconds = 0f;
            _away = _body.Mover.transform.position - _memory.LastKnownPosition;
            _away.y = 0f;
            _away.Normalize();

            _body.Mover.Stop();
            _body.Animation.Play(GuestPose.Stand);
            // 顔を上げて激しく震える。這いつくばっている時と同じ震え方
            _body.Head.LooksAtTarget = false;
            _body.Head.IsLying = true;
        }

        public NodeStatus Tick(float deltaTime)
        {
            _seconds += deltaTime;
            if (_seconds < _tuning.StaggerSeconds)
                _body.Mover.Slide(_away * (_tuning.StaggerDistance / _tuning.StaggerSeconds * deltaTime));

            if (_seconds < _tuning.StunSeconds) return NodeStatus.Running;

            _memory.IsStunned = false;
            return NodeStatus.Success;
        }

        public void Exit() => _body.Head.IsLying = false;
    }
}
