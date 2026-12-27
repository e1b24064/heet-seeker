namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>行動を実行するノード。</summary>
    public sealed class ActionNode : Node
    {
        /// <summary>行動の名前。画面に出したり、テストで確かめたりするのに使う。</summary>
        public string Name { get; }

        internal IBehaviour Behaviour { get; }

        public ActionNode(string name, IBehaviour behaviour)
        {
            Name = name;
            Behaviour = behaviour;
        }

        internal override NodeStatus Tick(BehaviourTree tree, float deltaTime) => tree.Run(this, deltaTime);
    }
}
