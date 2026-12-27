using System;
using System.Collections.Generic;
using HeatSeeker.Items;

namespace HeatSeeker.Escape
{
    /// <summary>
    /// 除雪車のエンジンの状態。部品が揃うと暖機が始まり、終わると乗れる。シーンがなくてもテストできる。
    /// </summary>
    public sealed class Engine
    {
        private readonly HashSet<ItemKind> _missing;
        private readonly float _warmSeconds;
        private float _elapsed;

        public EnginePhase Phase { get; private set; } = EnginePhase.Broken;

        /// <summary>暖機の進み具合。0〜1。</summary>
        public float WarmProgress => Math.Min(_elapsed / _warmSeconds, 1f);

        /// <param name="parts">動かすのに要る部品</param>
        /// <param name="warmSeconds">暖機にかかる秒数</param>
        public Engine(IEnumerable<ItemKind> parts, float warmSeconds)
        {
            _missing = new HashSet<ItemKind>(parts);
            _warmSeconds = warmSeconds;
        }

        /// <summary>まだ取り付けていない部品か。</summary>
        public bool Needs(ItemKind part) => _missing.Contains(part);

        /// <summary>取り付ける。最後の1つなら、そのまま暖機が始まる。</summary>
        public void Install(ItemKind part)
        {
            if (_missing.Remove(part) && _missing.Count == 0) Phase = EnginePhase.Warming;
        }

        public void Tick(float deltaTime)
        {
            if (Phase != EnginePhase.Warming) return;

            _elapsed += deltaTime;
            if (_elapsed >= _warmSeconds) Phase = EnginePhase.Ready;
        }

        /// <summary>乗って出発する。暖機が終わるまでは何も起きない。</summary>
        public void Depart()
        {
            if (Phase == EnginePhase.Ready) Phase = EnginePhase.Departed;
        }
    }
}
