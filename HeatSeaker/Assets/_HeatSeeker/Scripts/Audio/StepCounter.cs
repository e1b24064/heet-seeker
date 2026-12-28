namespace HeatSeeker.Audio
{
    /// <summary>進んだ距離から、足を着く瞬間を決める。シーンがなくてもテストできる。</summary>
    public sealed class StepCounter
    {
        // 1フレームでこれより進んだら、歩いたのではなく置き直された（m）
        private const float LongestMove = 0.6f;

        // 立ち止まって、また歩き出した時は、すぐに1歩目が鳴る
        private const float FirstStep = 0.6f;

        private float _progress = FirstStep;

        /// <summary>距離を進める。足を着いた時にtrueを返す。</summary>
        /// <param name="distance">このフレームで進んだ距離（m）</param>
        /// <param name="stride">歩幅（m）</param>
        public bool Move(float distance, float stride)
        {
            if (distance > LongestMove) return false;
            if (distance < 0.0005f)
            {
                _progress = FirstStep;
                return false;
            }

            _progress += distance / stride;
            if (_progress < 1f) return false;

            _progress -= 1f;
            return true;
        }
    }
}
