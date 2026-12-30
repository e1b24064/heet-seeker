using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Notes
{
    /// <summary>
    /// どのメモを読んだかと、一度でも脱出したか。その場で保存するので、死んでもゲームを閉じても残る。番号は0から数える。
    /// </summary>
    public static class NoteRecord
    {
        private const string KeyPrefix = "note.read.";
        private const string EscapedKey = "note.escaped";

        /// <summary>一度でも脱出したか。最後のメモは、脱出した後の館にだけ現れる。</summary>
        public static bool HasEscaped => PlayerPrefs.GetInt(EscapedKey, 0) == 1;

        public static bool IsRead(int number) => PlayerPrefs.GetInt(KeyPrefix + number, 0) == 1;

        /// <param name="count">メモの全部の枚数</param>
        /// <returns>これから館に置けるメモの番号。古い順</returns>
        public static List<int> FindUnread(int count) => FindUnread(count, IsRead, HasEscaped);

        /// <summary>まだ読んでいない物を選ぶ。最後の1枚は真相なので、一度脱出するまでは選ばない。</summary>
        public static List<int> FindUnread(int count, Func<int, bool> isRead, bool hasEscaped) =>
            Enumerable.Range(0, hasEscaped ? count : Mathf.Max(0, count - 1)).Where(number => !isRead(number)).ToList();

        public static void MarkRead(int number)
        {
            PlayerPrefs.SetInt(KeyPrefix + number, 1);
            PlayerPrefs.Save();
        }

        public static void MarkEscaped()
        {
            PlayerPrefs.SetInt(EscapedKey, 1);
            PlayerPrefs.Save();
        }

        /// <summary>全部、読んでいないことにする。脱出した記録も消す。</summary>
        public static void Clear(int count)
        {
            for (int number = 0; number < count; number++) PlayerPrefs.DeleteKey(KeyPrefix + number);
            PlayerPrefs.DeleteKey(EscapedKey);
            PlayerPrefs.Save();
        }
    }
}
