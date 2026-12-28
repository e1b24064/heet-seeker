using System.Text;

namespace HeatSeeker.Ending
{
    /// <summary>クレジットの文章を、画面に出す形に直す。「# 」の行は題名、「## 」の行は見出しになる。</summary>
    public static class CreditText
    {
        private const string TitleStart = "<size=48>";
        private const string TitleEnd = "</size>";
        private const string HeadingStart = "<color=#7F93B0>";
        private const string HeadingEnd = "</color>";

        public static string Format(string source)
        {
            var result = new StringBuilder();
            foreach (string line in source.Replace("\r", "").TrimEnd('\n').Split('\n'))
            {
                if (result.Length > 0) result.Append('\n');
                if (line.StartsWith("## ")) result.Append(HeadingStart).Append(line.Substring(3)).Append(HeadingEnd);
                else if (line.StartsWith("# ")) result.Append(TitleStart).Append(line.Substring(2)).Append(TitleEnd);
                else result.Append(line);
            }
            return result.ToString();
        }
    }
}
