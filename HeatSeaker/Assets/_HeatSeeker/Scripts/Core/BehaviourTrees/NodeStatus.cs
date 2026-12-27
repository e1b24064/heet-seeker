namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>ノードを1回調べた結果。</summary>
    public enum NodeStatus
    {
        /// <summary>終わった、または条件に合った。</summary>
        Success,
        /// <summary>できなかった、または条件に合わなかった。</summary>
        Failure,
        /// <summary>まだ続いている。</summary>
        Running
    }
}
