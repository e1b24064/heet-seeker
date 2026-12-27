using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 彷徨う。行ける場所を選んで滑るように歩き、着いたらしばらく動かずに立つ。
    /// </summary>
    public sealed class WanderBehaviour : IBehaviour
    {
        private readonly GuestBody _body;
        private readonly GuestTuning _tuning;
        private float _waitSeconds;
        private bool _isWaiting;

        public WanderBehaviour(GuestBody body, GuestTuning tuning)
        {
            _body = body;
            _tuning = tuning;
        }

        public void Enter()
        {
            _body.Head.SetTorn(false);
            GoSomewhere();
        }

        public NodeStatus Tick(float deltaTime)
        {
            if (_isWaiting)
            {
                _waitSeconds -= deltaTime;
                if (_waitSeconds <= 0f) GoSomewhere();
            }
            else if (_body.Mover.HasArrived)
            {
                Wait();
            }
            return NodeStatus.Running;
        }

        public void Exit() => _body.Mover.Stop();

        private void GoSomewhere()
        {
            if (!_body.Mover.TryFindRandomPoint(_tuning.WanderMinDistance, _tuning.WanderMaxDistance, out Vector3 point))
            {
                Wait();
                return;
            }

            _isWaiting = false;
            _body.Mover.MoveTo(point, _tuning.WanderSpeed);
            _body.Animation.Play(GuestPose.Glide);
        }

        private void Wait()
        {
            _isWaiting = true;
            _waitSeconds = Random.Range(_tuning.WanderMinWait, _tuning.WanderMaxWait);
            _body.Mover.Stop();
            _body.Animation.Play(GuestPose.Stand);
        }
    }
}
