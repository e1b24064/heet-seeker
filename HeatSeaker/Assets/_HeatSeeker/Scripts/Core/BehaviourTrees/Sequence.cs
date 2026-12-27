namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>
    /// 上から順に全部をやる。途中で1つでもできなければ、そこでやめる。
    /// 「条件」と「行動」を並べて、条件に合う時だけ行動させるのに使う。
    /// </summary>
    public sealed class Sequence : Node
    {
        private readonly Node[] _children;

        public Sequence(params Node[] children) => _children = children;

        internal override NodeStatus Tick(BehaviourTree tree, float deltaTime)
        {
            foreach (Node child in _children)
            {
                NodeStatus status = child.Tick(tree, deltaTime);
                if (status != NodeStatus.Success) return status;
            }
            return NodeStatus.Success;
        }
    }
}
