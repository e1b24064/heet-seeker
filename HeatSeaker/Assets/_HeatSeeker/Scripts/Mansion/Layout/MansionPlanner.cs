using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 毎回変わる間取りを計算する。同じシード値なら、いつも同じ間取りになる。
    /// うまく収まらなければ最初からやり直すので、部屋が足りない館はできない。
    /// </summary>
    public static class MansionPlanner
    {
        private const int MaxAttempts = 100000;
        // 1階が良くても2階が収まらないことがある。1階を捨てる前に、2階だけ何度か並べ直す
        private const int UpperAttempts = 200;

        public static MansionPlan Create(int seed)
        {
            var random = new Random(seed);
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                if (!TryCreateGround(random, out CorridorShape corridor, out FloorPlan ground)) continue;
                if (!TryCreateUpper(random, corridor, ground, out FloorPlan upper)) continue;

                return new MansionPlan(seed, ground, upper);
            }
            throw new InvalidOperationException($"間取りを作れませんでした（シード値 {seed}）");
        }

        private static bool TryCreateGround(Random random, out CorridorShape corridor, out FloorPlan floor)
        {
            floor = null;
            return new RoomPlacer(random).TryPlaceGround(out corridor, out Dictionary<RoomKind, RectInt> rooms)
                && TryAddDoors(random, corridor, rooms, true, out floor);
        }

        private static bool TryCreateUpper(Random random, CorridorShape corridor, FloorPlan ground, out FloorPlan floor)
        {
            floor = null;
            for (int attempt = 0; attempt < UpperAttempts; attempt++)
            {
                if (new RoomPlacer(random).TryPlaceUpper(corridor, ground.Rooms, out Dictionary<RoomKind, RectInt> rooms)
                    && TryAddDoors(random, corridor, rooms, false, out floor)) return true;
            }
            return false;
        }

        private static bool TryAddDoors(Random random, CorridorShape corridor, Dictionary<RoomKind, RectInt> rooms,
            bool isGround, out FloorPlan floor)
        {
            bool isPlaced = new DoorPlacer(random, rooms, corridor.Cells, isGround).TryPlace(out List<Doorway> doors);
            floor = isPlaced ? new FloorPlan(rooms, corridor.Cells, doors) : null;
            return isPlaced;
        }
    }
}
