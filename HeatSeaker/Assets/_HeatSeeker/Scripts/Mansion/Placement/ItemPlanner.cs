using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Items;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// アイテムを置く部屋を決める。毎回変わるが、必ず脱出できるようにする。
    /// ガレージ以外の部屋は、鍵がなくても何も溶かさなくても行ける（MansionPlannerが守る）。
    /// </summary>
    public sealed class ItemPlanner
    {
        private const int MaxPerRoom = 2;

        private static readonly RoomKind[] GroundRooms =
        {
            RoomKind.EntranceHall, RoomKind.DiningRoom, RoomKind.Kitchen, RoomKind.DrawingRoom, RoomKind.StorageRoom,
        };
        private static readonly RoomKind[] UpperRooms =
        {
            RoomKind.Study, RoomKind.TrophyRoom, RoomKind.MasterBedroom, RoomKind.Bathroom, RoomKind.GuestRoom,
        };
        private static readonly RoomKind[] AllRooms = GroundRooms.Concat(UpperRooms).ToArray();

        private readonly Random _random;
        private readonly List<PlannedItem> _items = new List<PlannedItem>();

        /// <summary>物を置ける部屋の全部。</summary>
        internal static IReadOnlyList<RoomKind> Rooms => AllRooms;

        private ItemPlanner(int seed) => _random = new Random(seed);

        /// <param name="firewoodCount">薪の数</param>
        /// <param name="canCount">凍った缶コーヒーの数</param>
        public static List<PlannedItem> Create(int seed, int firewoodCount, int canCount)
        {
            var planner = new ItemPlanner(seed);
            planner.PlaceParts();
            // 部品と同じ部屋に置くと、探す部屋が1つ減ってしまう
            planner.Place(ItemKind.Key, 1, AllRooms.Where(room => CanHide(room) && planner.CountIn(room) == 0));
            // 暖炉のある部屋には置かず、持って運ばせる
            planner.Place(ItemKind.Firewood, firewoodCount,
                AllRooms.Where(room => !RoomCatalog.HasFireplace(room) && planner.HasSpace(room)));
            planner.Place(ItemKind.FrozenCan, canCount, AllRooms.Where(room => CanHide(room) && planner.HasSpace(room)));
            return planner._items;
        }

        // 1階と2階に2つずつ、全部違う部屋に置く。どちらの階も必ず調べることになる
        private void PlaceParts()
        {
            var parts = new[] { ItemKind.Battery, ItemKind.GlowPlug, ItemKind.Antifreeze, ItemKind.DriveBelt };
            _random.Shuffle(parts);

            List<RoomKind> ground = GroundRooms.Where(CanHide).ToList();
            List<RoomKind> upper = UpperRooms.Where(CanHide).ToList();
            _random.Shuffle(ground);
            _random.Shuffle(upper);
            IEnumerable<RoomKind> rooms = ground.Take(2).Concat(upper.Take(2));
            _items.AddRange(parts.Zip(rooms, (part, room) => new PlannedItem(part, room)));
        }

        // 同じ物は、1部屋に1つまで
        private void Place(ItemKind kind, int count, IEnumerable<RoomKind> candidates)
        {
            List<RoomKind> rooms = candidates.ToList();
            _random.Shuffle(rooms);
            _items.AddRange(rooms.Take(count).Select(room => new PlannedItem(kind, room)));
        }

        private int CountIn(RoomKind room) => CountIn(room, _items);

        private bool HasSpace(RoomKind room) => HasSpace(room, _items);

        /// <summary>その部屋に、もう1つ物を置けるか。</summary>
        internal static bool HasSpace(RoomKind room, IEnumerable<PlannedItem> items) =>
            CountIn(room, items) < (room == RoomKind.Bathroom ? 1 : MaxPerRoom);

        private static int CountIn(RoomKind room, IEnumerable<PlannedItem> items) => items.Count(item => item.Room == room);

        // 始まりの部屋に置くと、すぐ見つかってしまう
        private static bool CanHide(RoomKind room) => room != RoomKind.EntranceHall;
    }
}
