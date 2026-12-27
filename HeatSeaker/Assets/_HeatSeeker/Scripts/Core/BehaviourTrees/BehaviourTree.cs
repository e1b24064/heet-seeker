namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>
    /// ビヘイビアツリー。毎回一番上から調べ、選ばれた行動を1つだけ動かす。
    /// 行動が変わる時は、必ず前の行動を終わらせてから次を始める。
    /// </summary>
    public sealed class BehaviourTree
    {
        private readonly Node _root;
        private ActionNode _running;
        private bool _hasRun;

        public BehaviourTree(Node root) => _root = root;

        /// <summary>今続いている行動の名前。何もしていなければ空。</summary>
        public string RunningActionName => _running != null ? _running.Name : string.Empty;

        public void Tick(float deltaTime)
        {
            _hasRun = false;
            _root.Tick(this, deltaTime);

            // 前の行動がどの条件にも合わなくなり、代わりも選ばれなかった
            if (!_hasRun) Stop();
        }

        /// <summary>続いている行動を終わらせる。</summary>
        public void Stop()
        {
            if (_running == null) return;

            ActionNode finished = _running;
            _running = null;
            finished.Behaviour.Exit();
        }

        internal NodeStatus Run(ActionNode node, float deltaTime)
        {
            _hasRun = true;
            if (_running != node)
            {
                Stop();
                _running = node;
                node.Behaviour.Enter();
            }

            NodeStatus status = node.Behaviour.Tick(deltaTime);
            if (status != NodeStatus.Running) Stop();
            return status;
        }
    }
}
