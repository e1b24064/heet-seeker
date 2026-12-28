namespace HeatSeeker.Conversations
{
    /// <summary>
    /// 文字が出ている間の音を、いつ鳴らすかの計算。空白と記号では鳴らさず、数文字に1回だけ鳴らす。
    /// </summary>
    public sealed class LetterBeat
    {
        // 1文字ずつ鳴らすと、音がつながって、うるさく聞こえる
        private const int LettersPerBeat = 2;

        private string _text = "";
        private int _count;
        private int _letters;

        public void Begin(string text)
        {
            _text = text;
            _count = 0;
            _letters = 0;
        }

        /// <param name="count">今見えている文字の数</param>
        /// <returns>ここで音を鳴らすか。一度にたくさん進んでも、1回だけ</returns>
        public bool MoveTo(int count)
        {
            bool isBeat = false;
            for (; _count < count && _count < _text.Length; _count++)
            {
                if (!char.IsLetterOrDigit(_text[_count])) continue;
                if (_letters % LettersPerBeat == 0) isBeat = true;
                _letters++;
            }
            return isBeat;
        }
    }
}
