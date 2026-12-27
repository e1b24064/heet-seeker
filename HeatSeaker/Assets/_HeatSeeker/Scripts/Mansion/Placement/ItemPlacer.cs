using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Items;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>決まった部屋の中で、家具の上などの空いている所を選んでアイテムを置く。</summary>
    internal sealed class ItemPlacer
    {
        private readonly IReadOnlyList<ItemData> _data;
        private readonly Random _random;

        public ItemPlacer(IReadOnlyList<ItemData> data, int seed)
        {
            _data = data;
            _random = new Random(seed);
        }

        /// <summary>1つの階に置く。違う階の部屋に置く物は無視する。</summary>
        public void Place(IEnumerable<PlannedItem> items, ILookup<RoomKind, ItemSpot> spots)
        {
            foreach (IGrouping<RoomKind, PlannedItem> room in items.GroupBy(item => item.Room))
            {
                if (!spots.Contains(room.Key)) continue;

                List<ItemSpot> free = spots[room.Key].ToList();
                _random.Shuffle(free);
                foreach (PlannedItem item in room)
                {
                    if (free.Count == 0)
                    {
                        Debug.LogError($"{room.Key}に、{item.Kind}を置く場所がない");
                        break;
                    }
                    Put(item.Kind, free[0].transform);
                    free.RemoveAt(0);
                }
            }
        }

        private void Put(ItemKind kind, Transform spot)
        {
            WorldItem prefab = _data.First(data => data.Kind == kind).Placed;
            Transform placed = Object.Instantiate(prefab, spot).transform;
            placed.localPosition = Vector3.zero;
            placed.localRotation = Quaternion.Euler(0f, _random.Next(360), 0f);
        }
    }
}
