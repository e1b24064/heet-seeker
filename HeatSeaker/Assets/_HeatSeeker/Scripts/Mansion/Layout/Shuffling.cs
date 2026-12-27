using System.Collections.Generic;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    internal static class Shuffling
    {
        public static void Shuffle<T>(this Random random, IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                T moved = items[i];
                items[i] = items[other];
                items[other] = moved;
            }
        }

        public static T Pick<T>(this Random random, IReadOnlyList<T> items) => items[random.Next(items.Count)];
    }
}
