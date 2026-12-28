using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Items;
using HeatSeeker.Notes;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>決まった部屋の中で、家具の上などの空いている所を選んで、アイテムとメモを置く。</summary>
    internal sealed class ItemPlacer
    {
        private readonly MansionParts _parts;
        private readonly Random _random;
        private readonly HashSet<ItemSpot> _used = new HashSet<ItemSpot>();

        public ItemPlacer(MansionParts parts, int seed)
        {
            _parts = parts;
            _random = new Random(seed);
        }

        /// <summary>1つの階に置く。違う階の部屋に置く物は無視する。</summary>
        public void Place(IEnumerable<PlannedItem> items, IEnumerable<PlannedNote> notes, ILookup<RoomKind, ItemSpot> spots)
        {
            // 脱出に要る物から先に、場所を取る
            foreach (PlannedItem item in items.Where(item => spots.Contains(item.Room)))
                Put(_parts.Items.First(data => data.Kind == item.Kind).Placed, spots[item.Room]);

            foreach (PlannedNote note in notes.Where(note => spots.Contains(note.Room)))
            {
                WorldNote placed = Put(_parts.Note, spots[note.Room]);
                if (placed != null) placed.SetUp(note.Number);
            }
        }

        /// <returns>置いた物。空いている所がなければnull</returns>
        private T Put<T>(T prefab, IEnumerable<ItemSpot> spots) where T : Component
        {
            List<ItemSpot> free = spots.Where(spot => !_used.Contains(spot)).ToList();
            if (free.Count == 0)
            {
                Debug.LogError($"{prefab.name}を置く場所がない");
                return null;
            }

            ItemSpot chosen = free[_random.Next(free.Count)];
            _used.Add(chosen);
            T placed = Object.Instantiate(prefab, chosen.transform);
            placed.transform.localPosition = Vector3.zero;
            placed.transform.localRotation = Quaternion.Euler(0f, _random.Next(360), 0f);
            return placed;
        }
    }
}
