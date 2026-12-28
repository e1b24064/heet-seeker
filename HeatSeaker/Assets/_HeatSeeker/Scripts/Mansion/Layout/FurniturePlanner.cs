using System.Collections.Generic;
using System.Linq;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>家具の並びを決める。間取りと同じように、同じシード値ならいつも同じ並びになる。</summary>
    public static class FurniturePlanner
    {
        private const int Attempts = 30;

        public static List<PlacedFurniture> Create(FloorPlan floor, IReadOnlyCollection<PlacedWindow> windows, int seed)
        {
            var random = new Random(seed);
            var furniture = new List<PlacedFurniture>();
            foreach (RoomKind room in floor.Rooms.Keys.Where(room => !RoomCatalog.IsStairs(room)))
                furniture.AddRange(Furnish(new RoomSpace(floor, room, windows), random));
            return furniture;
        }

        // 収まらない時は、後ろの方の無くてもよい物から減らす
        private static List<PlacedFurniture> Furnish(RoomSpace space, Random random)
        {
            IReadOnlyList<FurnitureKind> islands = FurnitureCatalog.IslandsOf(space.Room);
            IReadOnlyList<FurnitureKind> wallPieces = FurnitureCatalog.WallPiecesOf(space.Room);

            for (int count = islands.Count + wallPieces.Count; count > 0; count--)
            {
                for (int attempt = 0; attempt < Attempts; attempt++)
                {
                    var arranger = new FurnitureArranger(space, random);
                    if (arranger.TryArrange(islands.Take(count), wallPieces.Take(count - islands.Count)))
                        return arranger.Placed;
                }
            }
            return new List<PlacedFurniture>();
        }
    }
}
