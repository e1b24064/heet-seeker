using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace HeatSeeker.Records
{
    /// <summary>
    /// 記録を、遊んだパソコンの中のテキストファイルに書く。どこにも送らない。
    /// 導入から始めるたびに新しいファイルになり、死んでやり直した分は同じファイルに続く。
    /// </summary>
    public static class RecordFile
    {
        /// <summary>記録を残すかの切り替え。</summary>
        public static readonly bool IsOn = true;

        private const string FolderName = "PlayLog";

        private static string _path;

        /// <summary>このファイルで、何回目の遊びか。</summary>
        public static int AttemptCount { get; private set; }

        /// <summary>このファイルの、終わった遊びの秒数の合計。</summary>
        public static float TotalSeconds { get; private set; }

        /// <summary>次の遊びから、新しいファイルに書く。別の人が続けて遊んでも、混ざらないようにする。</summary>
        public static void StartNew()
        {
            _path = null;
            AttemptCount = 0;
            TotalSeconds = 0f;
        }

        /// <summary>館に入った。</summary>
        /// <returns>何回目の遊びか</returns>
        public static int BeginAttempt() => ++AttemptCount;

        /// <summary>終わった遊びの秒数を足す。</summary>
        /// <returns>足した後の合計</returns>
        public static float AddTime(float seconds) => TotalSeconds += seconds;

        /// <summary>書き足す。途中で強制終了しても残るように、すぐにファイルへ書く。</summary>
        public static void Append(params string[] lines) => Append((IEnumerable<string>)lines);

        /// <summary>書き足す。</summary>
        public static void Append(IEnumerable<string> lines)
        {
            if (!IsOn) return;

            if (_path == null) _path = Create();
            if (_path.Length > 0) TryWrite(_path, string.Join(Environment.NewLine, lines) + Environment.NewLine);
        }

        // 渡した人が見つけやすいように、ゲームの隣に作る。書き込めない場所なら、Unityが用意する保存場所に作る
        private static string Create()
        {
            DateTime now = DateTime.Now;
            string title = $"HEAT SEEKER　遊んだ記録　{now:yyyy/MM/dd HH:mm}　版 {Application.version}{(Application.isEditor ? "　Unityの中" : "")}"
                + Environment.NewLine;
            // Unityの中では、リポジトリに入らないLogsに置く
            string besideGame = Path.Combine(Application.dataPath, "..", Application.isEditor ? "Logs" : "", FolderName);
            foreach (string folder in new[] { besideGame, Path.Combine(Application.persistentDataPath, FolderName) })
            {
                string path = Path.GetFullPath(Path.Combine(folder, $"PlayLog_{now:yyyyMMdd_HHmmss}.txt"));
                if (TryWrite(path, title)) return path;
            }
            Debug.LogWarning("遊んだ記録を書ける場所がない。記録せずに続ける");
            return "";
        }

        // 記録できなくても、ゲームは止めない
        private static bool TryWrite(string path, string text)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                // 古いメモ帳でも文字化けしないように、印（BOM）を付ける。付くのは、新しく作る時だけ
                File.AppendAllText(path, text, new UTF8Encoding(true));
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
