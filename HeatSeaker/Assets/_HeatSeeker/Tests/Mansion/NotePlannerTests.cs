using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>1,000通り置いて、メモの決まりが守られているか確かめる。</summary>
    public sealed class NotePlannerTests
    {
        private const int Count = 5;

        private static readonly int[] Unread = { 2, 3, 4, 5, 6, 7 };

        private List<PlannedItem>[] _items;
        private List<PlannedNote>[] _notes;

        [SetUp]
        public void SetUp()
        {
            _items = Enumerable.Range(0, 1000).Select(seed => ItemPlanner.Create(seed, RoomKind.SunRoom, 4, 1, 2, 2)).ToArray();
            _notes = _items.Select((items, seed) => NotePlanner.Create(seed, Unread, Count, items)).ToArray();
        }

        [Test]
        public void 読んでいない物を古い順に置く()
        {
            Assert.That(_notes.All(notes => notes.Select(note => note.Number).SequenceEqual(new[] { 2, 3, 4, 5, 6 })), Is.True);
        }

        [Test]
        public void 一枚目は始まりの部屋にあり残りは違う部屋にある()
        {
            Assert.That(_notes.All(notes => notes[0].Room == RoomKind.EntranceHall
                && notes.Select(note => note.Room).Distinct().Count() == Count), Is.True);
        }

        [Test]
        public void アイテムと合わせても部屋に置ききれる()
        {
            Assert.That(_notes.Zip(_items, (notes, items) => notes.All(note =>
                items.Count(item => item.Room == note.Room) < (note.Room == RoomKind.Bathroom ? 1 : 2))).All(fits => fits), Is.True);
        }

        [Test]
        public void 残りが少なければ残りだけを置く()
        {
            Assert.That(NotePlanner.Create(0, new[] { 7 }, Count, _items[0]).Count, Is.EqualTo(1));
            Assert.That(NotePlanner.Create(0, new int[0], Count, _items[0]).Count, Is.EqualTo(0));
        }
    }
}
