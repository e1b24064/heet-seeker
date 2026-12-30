namespace HeatSeeker.Conversations
{
    /// <summary>文章を1文字ずつ出す時の、今何文字目までかの計算。句読点の後は、少し待つ。</summary>
    public sealed class Typewriter
    {
        private const float SecondsPerLetter = 0.032f;
        // かなと漢字は、1文字に入る意味が多いので、ゆっくり出す
        private const float SecondsPerJapaneseLetter = 0.055f;
        private const char FirstJapaneseLetter = '\u3040';
        private const float SecondsAfterComma = 0.14f;
        private const float SecondsAfterStop = 0.3f;

        private string _text = "";
        private float _wait;

        /// <summary>見せてよい文字の数。</summary>
        public int Count { get; private set; }

        public bool IsComplete => Count >= _text.Length;

        public void Begin(string text)
        {
            _text = text;
            Count = 0;
            _wait = 0f;
        }

        public void Tick(float seconds)
        {
            _wait -= seconds;
            while (_wait <= 0f && !IsComplete)
            {
                _wait += SecondsAfter(_text[Count]);
                Count++;
            }
        }

        /// <summary>残りを全部出す。</summary>
        public void Complete() => Count = _text.Length;

        private static float SecondsAfter(char letter)
        {
            switch (letter)
            {
                case ',':
                case '、':
                case '…': return SecondsAfterComma;
                case '.':
                case '?':
                case '!':
                case '。':
                case '？':
                case '！': return SecondsAfterStop;
                default: return letter >= FirstJapaneseLetter ? SecondsPerJapaneseLetter : SecondsPerLetter;
            }
        }
    }
}
