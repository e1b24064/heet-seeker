using System;
using System.Collections.Generic;

namespace HeatSeeker.Core
{
    /// <summary>
    /// 主人公の独り言を伝える窓口。言う側は画面を知らず、画面の側は誰が言わせたかを知らない。
    /// </summary>
    public static class Murmur
    {
        private static readonly HashSet<string> Known = new HashSet<string>();

        /// <summary>何かを言う時に、文章の名前（TextKeys）を伝える。</summary>
        public static event Action<string> Said;

        /// <summary>言う。前に言ったことでも、もう一度言う。</summary>
        public static void Say(string key)
        {
            Known.Add(key);
            Said?.Invoke(key);
        }

        /// <summary>初めての時だけ言う。死んでやり直しても、覚えている。</summary>
        public static void SayOnce(string key)
        {
            if (!Known.Contains(key)) Say(key);
        }

        /// <summary>言わずに、もう知っていることにする。</summary>
        public static void Learn(string key) => Known.Add(key);

        /// <summary>もう知っているか。</summary>
        public static bool Knows(string key) => Known.Contains(key);

        /// <summary>全部忘れる。別の人が遊んでもよいように、初めから遊ぶ時に呼ぶ。</summary>
        public static void Forget() => Known.Clear();
    }
}
