using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Notes
{
    /// <summary>どのメモを読んだか。拾った時に保存するので、死んでもゲームを閉じても残る。番号は0から数える。</summary>
    public static class NoteRecord
    {
        private const string KeyPrefix = "note.read.";

        public static bool IsRead(int number) => PlayerPrefs.GetInt(KeyPrefix + number, 0) == 1;

        /// <param name="count">メモの全部の枚数</param>
        /// <returns>まだ読んでいないメモの番号。古い順</returns>
        public static List<int> FindUnread(int count) =>
            Enumerable.Range(0, count).Where(number => !IsRead(number)).ToList();

        public static void MarkRead(int number)
        {
            PlayerPrefs.SetInt(KeyPrefix + number, 1);
            PlayerPrefs.Save();
        }

        /// <summary>全部、読んでいないことにする。</summary>
        public static void Clear(int count)
        {
            for (int number = 0; number < count; number++) PlayerPrefs.DeleteKey(KeyPrefix + number);
            PlayerPrefs.Save();
        }
    }
}
