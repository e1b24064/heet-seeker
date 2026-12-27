using System;

namespace HeatSeeker.Fire
{
    /// <summary>
    /// 暖炉の火の強さ。薪をくべると一定時間燃え、弱まるほど安全な範囲が狭くなる。
    /// Unityの機能に依存しないので、シーンなしでテストできる。
    /// </summary>
    public sealed class HearthFire
    {
        private readonly float _burnSeconds;
        private readonly float _safeRadiusAtEnd;
        private readonly float _safeRadiusAtStart;
        private float _remainingSeconds;

        /// <param name="burnSeconds">薪1つで燃える秒数</param>
        /// <param name="safeRadiusAtStart">燃え始めの、安全な範囲の半径（m）</param>
        /// <param name="safeRadiusAtEnd">消える直前の、安全な範囲の半径（m）</param>
        public HearthFire(float burnSeconds, float safeRadiusAtStart, float safeRadiusAtEnd)
        {
            if (burnSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(burnSeconds));

            _burnSeconds = burnSeconds;
            _safeRadiusAtStart = safeRadiusAtStart;
            _safeRadiusAtEnd = safeRadiusAtEnd;
        }

        public bool IsBurning => _remainingSeconds > 0f;

        /// <summary>火の残り。1が燃え始め、0が消えた時。</summary>
        public float Ratio => _remainingSeconds / _burnSeconds;

        /// <summary>Guestが入ってこない範囲の半径（m）。消えていれば0。</summary>
        public float SafeRadius => IsBurning
            ? _safeRadiusAtEnd + (_safeRadiusAtStart - _safeRadiusAtEnd) * Ratio
            : 0f;

        /// <summary>薪をくべる。燃えている途中なら、元の強さに戻る。</summary>
        public void AddWood() => _remainingSeconds = _burnSeconds;

        public void Tick(float deltaTime) => _remainingSeconds = Math.Max(0f, _remainingSeconds - deltaTime);
    }
}
