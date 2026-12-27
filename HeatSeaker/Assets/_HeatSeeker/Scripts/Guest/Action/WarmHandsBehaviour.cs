using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 暖炉で暖まる。安全な範囲のすぐ外で屈み、火に手をかざす。
    /// 火が弱まって範囲が狭くなるたびに、立ち上がって少しずつ近づく。
    /// </summary>
    public sealed class WarmHandsBehaviour : IBehaviour
    {
        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private bool _isWalking;
        private Vector3 _crouchSpot;

        public WarmHandsBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
        }

        // 屈む場所。暖炉の正面で、安全な範囲より少し外
        private Vector3 Spot => _memory.FireplacePosition
            + _memory.FireplaceForward * (_memory.FireplaceSafeRadius + _tuning.FireplaceMargin);

        public void Enter()
        {
            _body.Head.SetTorn(false);
            // Playerではなく、火の方を見る
            _body.Head.LooksAtTarget = false;
            Walk();
        }

        public NodeStatus Tick(float deltaTime)
        {
            if (_isWalking)
            {
                if (_body.Mover.HasArrived) Crouch();
                else _body.Mover.MoveTo(Spot, _tuning.FireplaceWalkSpeed);
                return NodeStatus.Running;
            }

            _body.Mover.TurnTowards(_memory.FireplacePosition - _body.Mover.transform.position, deltaTime);
            if ((Spot - _crouchSpot).magnitude > _tuning.FireplaceStep) Walk();
            return NodeStatus.Running;
        }

        public void Exit() => _body.Mover.Stop();

        private void Walk()
        {
            _isWalking = true;
            _body.Mover.MoveTo(Spot, _tuning.FireplaceWalkSpeed);
            _body.Animation.Play(GuestPose.Glide);
        }

        private void Crouch()
        {
            _isWalking = false;
            _crouchSpot = Spot;
            _body.Mover.Stop();
            _body.Animation.Play(GuestPose.WarmHands, _tuning.CrouchBlendSeconds);
        }
    }
}
