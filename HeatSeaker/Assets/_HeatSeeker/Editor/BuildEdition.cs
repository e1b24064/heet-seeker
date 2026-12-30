using System.Linq;

namespace HeatSeeker.Editor
{
    /// <summary>出来上がりの段階。</summary>
    internal enum BuildStage
    {
        Alpha,
        Beta,
        Release,
    }

    /// <summary>ビルドの版。段階と番号から、フォルダや記録に使う名前を決める。</summary>
    internal readonly struct BuildEdition
    {
        /// <summary>選ぶ時に見せる名前。BuildStageの番号順に並べる。</summary>
        public static readonly string[] StageNames = { "α版", "β版", "完成版" };

        private readonly BuildStage _stage;
        private readonly string _number;

        /// <param name="number">「1.0」のような、数字と点だけの番号</param>
        public BuildEdition(BuildStage stage, string number)
        {
            _stage = stage;
            _number = number;
        }

        /// <summary>ゲームの中に残る版。例：0.2-beta</summary>
        public string Version => _stage == BuildStage.Release ? _number : $"{_number}-{_stage.ToString().ToLowerInvariant()}";

        /// <summary>フォルダとzipの名前。公開する場所の決まりに合わせて、半角の英数字と記号だけにする。</summary>
        public string FolderName => $"HEAT_SEEKER_{Version}";

        public string DisplayName => $"{StageNames[(int)_stage]} {_number}";

        /// <summary>番号として使えるか。</summary>
        public static bool IsValidNumber(string number) =>
            !string.IsNullOrEmpty(number) && number.Split('.').All(part => part.Length > 0 && part.Length <= 4 && part.All(IsDigit))
            && number.Split('.').Length <= 4;

        private static bool IsDigit(char letter) => letter >= '0' && letter <= '9';
    }
}
