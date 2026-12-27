using System;

namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>条件に合うかを調べるだけのノード。</summary>
    public sealed class Condition : Node
    {
        private readonly Func<bool> _isMet;

        public Condition(Func<bool> isMet) => _isMet = isMet;

        internal override NodeStatus Tick(BehaviourTree tree, float deltaTime) =>
            _isMet() ? NodeStatus.Success : NodeStatus.Failure;
    }
}
