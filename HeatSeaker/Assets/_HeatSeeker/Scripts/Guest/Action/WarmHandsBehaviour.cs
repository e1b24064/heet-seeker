using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 暖炉で暖まる。安全な範囲のすぐ外で床に這いつくばり、裂けた顔のまま火へ手を伸ばして震える。
    /// 火が弱まって範囲が狭くなるたびに、這ったまま少しずつ近づく。
    /// </summary>
    public sealed class WarmHandsBehaviour : IBehaviour
    {
        private enum Step { Walking, Lying, Crawling }

        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private Step _step;
        private float _reachedRadius;

        public WarmHandsBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
        }

        // 這いつくばる場所。暖炉の正面で、安全な範囲より少し外
        private Vector3 Spot => _memory.FireplacePosition
            + _memory.FireplaceForward * (_memory.FireplaceSafeRadius + _tuning.FireplaceMargin);

        public void Enter()
        {
            // Playerではなく、火の方を見る
            _body.Head.LooksAtTarget = false;
            Walk();
        }

        public NodeStatus Tick(float deltaTime)
        {
            switch (_step)
            {
                case Step.Walking:
                    if (_body.Mover.HasArrived) LieDown();
                    else _body.Mover.MoveTo(Spot, _tuning.FireplaceWalkSpeed);
                    break;

                case Step.Crawling:
                    if (_body.Mover.HasArrived) Rest();
                    break;

                case Step.Lying:
                    _body.Mover.TurnTowards(_memory.FireplacePosition - _body.Mover.transform.position, deltaTime);
                    float closer = _reachedRadius - _memory.FireplaceSafeRadius;
                    if (closer > _tuning.CrawlStep) Crawl();
                    // 薪を足されて範囲が広がった。這ったままでは下がれないので、立って離れる
                    else if (closer < -_tuning.CrawlStep) Walk();
                    break;
            }
            return NodeStatus.Running;
        }

        public void Exit()
        {
            _body.Head.IsLying = false;
            _body.Mover.Stop();
        }

        private void Walk()
        {
            _step = Step.Walking;
            _body.Head.IsLying = false;
            _body.Mover.MoveTo(Spot, _tuning.FireplaceWalkSpeed);
            _body.Animation.Play(GuestPose.Glide);
        }

        private void LieDown()
        {
            _body.Head.SetTorn(true);
            _body.Head.IsLying = true;
            _body.Animation.Play(GuestPose.WarmHands);
            Rest();
        }

        private void Rest()
        {
            _step = Step.Lying;
            _reachedRadius = _memory.FireplaceSafeRadius;
            _body.Mover.Stop();
        }

        private void Crawl()
        {
            _step = Step.Crawling;
            _body.Mover.MoveTo(Spot, _tuning.CrawlSpeed);
        }
    }
}
