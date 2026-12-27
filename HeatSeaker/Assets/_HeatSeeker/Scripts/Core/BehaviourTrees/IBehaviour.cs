namespace HeatSeeker.Core.BehaviourTrees
{
    /// <summary>ツリーの先端で実行する、1つの行動。</summary>
    public interface IBehaviour
    {
        /// <summary>この行動が選ばれた時に1回だけ呼ばれる。</summary>
        void Enter();

        /// <summary>選ばれている間、毎フレーム呼ばれる。</summary>
        NodeStatus Tick(float deltaTime);

        /// <summary>終わった時か、他の行動に切り替わる時に1回だけ呼ばれる。</summary>
        void Exit();
    }
}
