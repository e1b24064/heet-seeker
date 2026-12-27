using System;

namespace HeatSeeker.Interaction
{
    /// <summary>氷がどれだけ溶けたか。途中でやめても、溶けた分は残る。</summary>
    public sealed class Thaw
    {
        private readonly float _seconds;
        private float _elapsed;

        /// <summary>0で全部凍っている、1で溶けきった。</summary>
        public float Progress => Math.Min(_elapsed / _seconds, 1f);

        public bool IsDone => _elapsed >= _seconds;

        /// <param name="seconds">溶けきるまでに、火を当て続ける秒数</param>
        public Thaw(float seconds) => _seconds = seconds;

        /// <summary>火を当てる。</summary>
        public void Heat(float deltaTime) => _elapsed += deltaTime;
    }
}
