using System;
using System.Collections.Generic;

namespace HeatSeeker.Conversations
{
    /// <summary>
    /// 押して進む会話の決まり。間が空く→1文字ずつ出る→全部出て待つ、をくり返す。
    /// 画面のことは知らないので、シーンがなくてもテストできる。
    /// </summary>
    public sealed class Conversation
    {
        private readonly IReadOnlyList<string> _texts;
        private readonly IReadOnlyList<float> _pauses;
        private readonly Typewriter _typewriter = new Typewriter();
        private float _pause;

        /// <summary>今のセリフの番号。始まる前は-1。</summary>
        public int Index { get; private set; } = -1;

        public bool IsFinished { get; private set; }

        /// <summary>セリフの前の間か。文字は出さない。</summary>
        public bool IsPausing => _pause > 0f;

        /// <summary>見せてよい文字の数。</summary>
        public int VisibleCount => _typewriter.Count;

        /// <summary>全部出て、押すのを待っているか。</summary>
        public bool IsWaiting => Index >= 0 && !IsFinished && !IsPausing && _typewriter.IsComplete;

        /// <summary>そのセリフの番が来た時に呼ばれる。間が空くより前で、カメラを動かし始めるのに使う。</summary>
        public event Action<int> Reached;

        /// <summary>そのセリフの文字が出始めた時に呼ばれる。</summary>
        public event Action<int> Started;

        /// <summary>最後のセリフを読み終わった時に呼ばれる。</summary>
        public event Action Finished;

        /// <param name="pauses">それぞれのセリフの前に空ける秒数</param>
        public Conversation(IReadOnlyList<string> texts, IReadOnlyList<float> pauses)
        {
            _texts = texts;
            _pauses = pauses;
        }

        /// <summary>最初のセリフから始める。</summary>
        public void Begin() => MoveTo(0);

        public void Tick(float seconds)
        {
            if (Index < 0 || IsFinished) return;
            if (IsPausing)
            {
                _pause -= seconds;
                if (!IsPausing) Started?.Invoke(Index);
                return;
            }
            _typewriter.Tick(seconds);
        }

        /// <summary>進むキーを押した。途中なら全部出し、出終わっていれば次へ進む。間の間は、何もしない。</summary>
        public void Press()
        {
            if (Index < 0 || IsFinished || IsPausing) return;
            if (_typewriter.IsComplete) MoveTo(Index + 1);
            else _typewriter.Complete();
        }

        private void MoveTo(int index)
        {
            if (index >= _texts.Count)
            {
                IsFinished = true;
                Finished?.Invoke();
                return;
            }

            Index = index;
            _pause = _pauses[index];
            _typewriter.Begin(_texts[index]);
            Reached?.Invoke(index);
            if (!IsPausing) Started?.Invoke(index);
        }
    }
}
