using System.Collections.Generic;
using System.Linq;

namespace HeatSeeker.Notes
{
    /// <summary>
    /// 1つのテキストファイルに書いた全部のメモを、1枚ずつに分ける。言語ごとに1ファイル用意する。
    /// 「# 」で始まる行が題名、そのすぐ下の「@ 」で始まる行が日付、残りが本文。
    /// </summary>
    public static class NoteBook
    {
        private const string TitleMark = "# ";
        private const string DateMark = "@ ";

        /// <returns>書いてある順のメモ</returns>
        public static IReadOnlyList<Note> Parse(string text)
        {
            var notes = new List<Note>();
            var lines = new List<string>();
            foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
            {
                if (line.StartsWith(TitleMark)) AddNote(notes, lines);
                // 初めの題名より前は、ファイルの説明として読み飛ばす
                if (lines.Count > 0 || line.StartsWith(TitleMark)) lines.Add(line);
            }
            AddNote(notes, lines);
            return notes;
        }

        private static void AddNote(List<Note> notes, List<string> lines)
        {
            if (lines.Count == 0) return;

            bool hasDate = lines.Count > 1 && lines[1].StartsWith(DateMark);
            notes.Add(new Note(
                lines[0].Substring(TitleMark.Length).Trim(),
                hasDate ? lines[1].Substring(DateMark.Length).Trim() : string.Empty,
                string.Join("\n", lines.Skip(hasDate ? 2 : 1)).Trim()));
            lines.Clear();
        }
    }
}
