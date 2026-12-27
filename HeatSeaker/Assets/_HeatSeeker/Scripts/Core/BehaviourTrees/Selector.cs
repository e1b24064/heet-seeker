namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>
    /// 上から順に試し、最初にできたものを選ぶ。上にあるほど優先される。
    /// 毎回一番上から調べ直すので、優先度の高いことが起きればすぐに切り替わる。
    /// </summary>
    public sealed class Selector : Node
    {
        private readonly Node[] _children;

        public Selector(params Node[] children) => _children = children;

        internal override NodeStatus Tick(BehaviourTree tree, float deltaTime)
        {
            foreach (Node child in _children)
            {
                NodeStatus status = child.Tick(tree, deltaTime);
                if (status != NodeStatus.Failure) return status;
            }
            return NodeStatus.Failure;
        }
    }
}
