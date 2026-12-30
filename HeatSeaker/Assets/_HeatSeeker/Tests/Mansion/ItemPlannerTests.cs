using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Items;
using HeatSeeker.Mansion;
using NUnit.Framework;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>1,000通り置いて、必ず脱出できることを確かめる。</summary>
    public sealed class ItemPlannerTests
    {
        private const int FirewoodCount = 4;
        private const int CanCount = 1;
        private const int WarmerCount = 2;
        private const int BrandyCount = 2;

        private static readonly ItemKind[] Parts =
        {
            ItemKind.Battery, ItemKind.GlowPlug, ItemKind.Antifreeze, ItemKind.DriveBelt,
        };

        private List<PlannedItem>[] _plans;

        [SetUp]
        public void SetUp() => _plans = Enumerable.Range(0, 1000)
            .Select(seed => ItemPlanner.Create(seed, ColdRoomOf(seed), FirewoodCount, CanCount, WarmerCount, BrandyCount)).ToArray();

        private static RoomKind ColdRoomOf(int seed) => seed % 2 == 0 ? RoomKind.SunRoom : RoomKind.Library;

        [Test]
        public void 寒い部屋には部品が必ずある()
        {
            Assert.That(Enumerable.Range(0, _plans.Length).All(seed => _plans[seed]
                .Any(item => item.Room == ColdRoomOf(seed) && Parts.Contains(item.Kind))), Is.True);
        }

        // 鍵も部品もガレージの外にあれば、必ず脱出できる。ほかの部屋へ行けることは、間取りのテストで確かめている
        [Test]
        public void ガレージには何も置かれない()
        {
            Assert.That(_plans.All(items => items.All(item => item.Room != RoomKind.Garage)), Is.True);
        }

        [Test]
        public void 鍵と部品が1つずつある()
        {
            Assert.That(_plans.All(items => Parts.Concat(new[] { ItemKind.Key })
                .All(kind => items.Count(item => item.Kind == kind) == 1)), Is.True);
        }

        [Test]
        public void 鍵と部品は全部違う部屋にある()
        {
            Assert.That(_plans.All(items => items
                .Where(item => item.Kind == ItemKind.Key || Parts.Contains(item.Kind))
                .Select(item => item.Room).Distinct().Count() == Parts.Length + 1), Is.True);
        }

        [Test]
        public void 薪と缶とカイロとブランデーは決めた数だけある()
        {
            Assert.That(_plans.All(items => items.Count(item => item.Kind == ItemKind.Firewood) == FirewoodCount
                && items.Count(item => item.Kind == ItemKind.FrozenCan) == CanCount
                && items.Count(item => item.Kind == ItemKind.HandWarmer) == WarmerCount
                && items.Count(item => item.Kind == ItemKind.Brandy) == BrandyCount), Is.True);
        }

        [Test]
        public void カイロは違う部屋にあり_始まりの部屋にはない()
        {
            Assert.That(_plans.All(items =>
            {
                List<RoomKind> rooms = items.Where(item => item.Kind == ItemKind.HandWarmer).Select(item => item.Room).ToList();
                return rooms.Distinct().Count() == rooms.Count && !rooms.Contains(RoomKind.EntranceHall);
            }), Is.True);
        }

        [Test]
        public void 薪は暖炉のある部屋には置かれない()
        {
            Assert.That(_plans.All(items => items.All(item =>
                item.Kind != ItemKind.Firewood || !RoomCatalog.HasFireplace(item.Room))), Is.True);
        }

        [Test]
        public void 部屋にある家具で置ききれる()
        {
            Assert.That(_plans.All(items => items.GroupBy(item => item.Room)
                .All(room => room.Count() <= (room.Key == RoomKind.Bathroom ? 1 : 2))), Is.True);
        }
    }
}
