namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>ツリーを作る部品。</summary>
    public abstract class Node
    {
        internal abstract NodeStatus Tick(BehaviourTree tree, float deltaTime);
    }
}
