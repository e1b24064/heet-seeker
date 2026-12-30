using System.Collections.Generic;
using HeatSeeker.Items;
using HeatSeeker.Mansion;

namespace HeatSeeker.Records
{
    /// <summary>記録に書く言葉。作る人が読む物なので、画面の言語に関係なく日本語で書く。</summary>
    internal static class RecordWords
    {
        private static readonly Dictionary<ItemKind, string> Items = new Dictionary<ItemKind, string>
        {
            { ItemKind.Lighter, "ライター" },
            { ItemKind.Firewood, "薪" },
            { ItemKind.Key, "鍵" },
            { ItemKind.Battery, "バッテリー" },
            { ItemKind.FrozenCan, "凍った缶コーヒー" },
            { ItemKind.WarmCan, "温めた缶コーヒー" },
            { ItemKind.GlowPlug, "グロープラグ" },
            { ItemKind.Antifreeze, "不凍液" },
            { ItemKind.DriveBelt, "駆動ベルト" },
            { ItemKind.HandWarmer, "カイロ" },
            { ItemKind.Brandy, "ブランデー" },
        };

        private static readonly Dictionary<RoomKind, string> Rooms = new Dictionary<RoomKind, string>
        {
            { RoomKind.None, "場所が分からない" },
            { RoomKind.Corridor, "廊下" },
            { RoomKind.EntranceHall, "玄関ホール" },
            { RoomKind.DiningRoom, "食堂" },
            { RoomKind.Kitchen, "台所" },
            { RoomKind.DrawingRoom, "応接間" },
            { RoomKind.StorageRoom, "物置" },
            { RoomKind.Garage, "ガレージ" },
            { RoomKind.Study, "書斎" },
            { RoomKind.TrophyRoom, "剥製の部屋" },
            { RoomKind.MasterBedroom, "主寝室" },
            { RoomKind.Bathroom, "浴室" },
            { RoomKind.GuestRoom, "客室" },
            { RoomKind.SunRoom, "サンルーム" },
            { RoomKind.SmokingRoom, "喫煙室" },
            { RoomKind.Library, "図書室" },
            { RoomKind.DressingRoom, "衣装部屋" },
            { RoomKind.FrontStairs, "玄関側の階段" },
            { RoomKind.BackStairs, "奥の階段" },
        };

        private static readonly Dictionary<PlayOutcome, string> Outcomes = new Dictionary<PlayOutcome, string>
        {
            { PlayOutcome.Escaped, "脱出した" },
            { PlayOutcome.FrozeToDeath, "寒さで死んだ" },
            { PlayOutcome.Drained, "Guestに体温を吸い尽くされて死んだ" },
            { PlayOutcome.Quit, "途中でやめた" },
        };

        public static string Of(ItemKind item) => Find(Items, item);

        public static string Of(RoomKind room) => Find(Rooms, room);

        public static string Of(PlayOutcome outcome) => Find(Outcomes, outcome);

        // 種類を増やした時に言葉を足し忘れても、遊べなくならないようにする
        private static string Find<T>(Dictionary<T, string> words, T key) =>
            words.TryGetValue(key, out string word) ? word : key.ToString();
    }
}
