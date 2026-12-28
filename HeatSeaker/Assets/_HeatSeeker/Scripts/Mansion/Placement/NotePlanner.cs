using System.Collections.Generic;
using System.Linq;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// メモを置く部屋を決める。まだ読んでいない物を古い順に置くので、何度も遊ぶと物語が順番に進む。
    /// </summary>
    public static class NotePlanner
    {
        /// <param name="unread">まだ読んでいないメモの番号。古い順</param>
        /// <param name="count">今回置く枚数。残りがこれより少なければ、残りを全部置く</param>
        /// <param name="items">先に決めたアイテム。置く場所が足りなくならないよう、混んだ部屋を避ける</param>
        public static List<PlannedNote> Create(int seed, IEnumerable<int> unread, int count, IReadOnlyCollection<PlannedItem> items)
        {
            List<RoomKind> others = ItemPlanner.Rooms
                .Where(room => room != RoomKind.EntranceHall && ItemPlanner.HasSpace(room, items)).ToList();
            new Random(seed).Shuffle(others);

            // 1枚目は始まりの部屋に置いて、館にメモがあることに気づかせる
            IEnumerable<RoomKind> rooms = new[] { RoomKind.EntranceHall }.Concat(others);
            return unread.Take(count).Zip(rooms, (number, room) => new PlannedNote(number, room)).ToList();
        }
    }
}
