using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Flow;
using HeatSeeker.Items;

namespace HeatSeeker.Records
{
    /// <summary>
    /// 館に入ってから、脱出するか死ぬまでの1回分の記録。数を数えて、読める文章に直す。
    /// どこに保存されるかは知らない。シーンがなくてもテストできる。
    /// </summary>
    public sealed class PlayRecord
    {
        private static readonly ItemKind[] Parts =
        {
            ItemKind.Battery, ItemKind.GlowPlug, ItemKind.Antifreeze, ItemKind.DriveBelt
        };

        // 除雪車の部品を、初めて拾った時刻（秒）
        private readonly Dictionary<ItemKind, float> _partTimes = new Dictionary<ItemKind, float>();
        private readonly Dictionary<ItemKind, int> _usedCounts = new Dictionary<ItemKind, int>();
        private int _caughtCount;
        private int _freedCount;

        /// <summary>拾った。</summary>
        /// <returns>記録の1行に書く文</returns>
        public string PickUp(ItemKind item, float seconds)
        {
            if (Parts.Contains(item) && !_partTimes.ContainsKey(item)) _partTimes[item] = seconds;
            return $"{RecordWords.Of(item)}を拾った";
        }

        /// <summary>使ってなくなった。</summary>
        public string Use(ItemKind item)
        {
            _usedCounts[item] = CountUsed(item) + 1;
            return Parts.Contains(item) ? $"{RecordWords.Of(item)}を除雪車に付けた" : $"{RecordWords.Of(item)}を使った";
        }

        /// <summary>Guestに捕まった。</summary>
        public string Catch()
        {
            _caughtCount++;
            return "Guestに捕まった";
        }

        /// <summary>Guestを振り払った。</summary>
        public string BreakFree()
        {
            _freedCount++;
            return "Guestを振り払った";
        }

        /// <summary>出来事の1行。いつ、どこで、体温がどれだけの時に、何があったか。</summary>
        public static string FormatLine(float seconds, string place, int percent, string happening) =>
            $"{ClearTime.Format(seconds)}　{place}　体温{percent}%　{happening}";

        /// <summary>終わった時のまとめ。</summary>
        /// <param name="seconds">かかった秒数</param>
        /// <param name="totalSeconds">死んでやり直した分も合わせた秒数</param>
        /// <param name="place">終わった場所</param>
        public IEnumerable<string> Summarize(PlayOutcome outcome, float seconds, float totalSeconds, string place)
        {
            yield return $"結果：{RecordWords.Of(outcome)}";
            yield return $"場所：{place}";
            yield return $"かかった時間：{ClearTime.Format(seconds)}（やり直した分も合わせて {ClearTime.Format(totalSeconds)}）";
            yield return $"使った数：薪 {CountUsed(ItemKind.Firewood)}、缶コーヒー {CountUsed(ItemKind.WarmCan)}、カイロ {CountUsed(ItemKind.HandWarmer)}、ブランデー {CountUsed(ItemKind.Brandy)}";
            yield return $"捕まった回数：{_caughtCount}（振り払ったのは {_freedCount}）";
            yield return $"拾った部品：{_partTimes.Count}/{Parts.Length}{ListPartTimes()}";
        }

        private int CountUsed(ItemKind item) => _usedCounts.TryGetValue(item, out int count) ? count : 0;

        private string ListPartTimes()
        {
            if (_partTimes.Count == 0) return "";

            IEnumerable<string> times = _partTimes.OrderBy(part => part.Value)
                .Select(part => $"{RecordWords.Of(part.Key)} {ClearTime.Format(part.Value)}");
            return $"（{string.Join("、", times)}）";
        }
    }
}
