using UnityEngine;

namespace HeatSeeker.Audio
{
    /// <summary>毎回違う間隔で、時が来たことを知らせる。</summary>
    public sealed class RandomInterval
    {
        private float _left;

        /// <param name="gap">xが最短、yが最長の秒数</param>
        public RandomInterval(Vector2 gap) => _left = Random.Range(gap.x, gap.y);

        /// <summary>時間を進める。時が来たらtrueを返し、次の時を決める。</summary>
        public bool Tick(float deltaTime, Vector2 gap)
        {
            _left -= deltaTime;
            if (_left > 0f) return false;

            _left = Random.Range(gap.x, gap.y);
            return true;
        }
    }
}
