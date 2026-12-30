using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace HeatSeeker.Mansion
{
    /// <summary>1つの部屋に家具を並べてみる。扉と暖炉を塞がず、部屋の中を行き来できる時だけ成功する。</summary>
    internal sealed class FurnitureArranger
    {
        /// <summary>中ほどに置いた物の周りに空ける幅（m）。挟んで逃げ回れる広さ。</summary>
        public const float IslandSpacing = 0.85f;

        private const int Attempts = 40;

        private readonly RoomSpace _space;
        private readonly Random _random;
        // 壁際の物も入ってはいけない、中ほどに置いた物の周り
        private readonly List<Rect> _aisles = new List<Rect>();

        public List<PlacedFurniture> Placed { get; } = new List<PlacedFurniture>();

        public FurnitureArranger(RoomSpace space, Random random)
        {
            _space = space;
            _random = random;
        }

        public bool TryArrange(IEnumerable<FurnitureKind> islands, IEnumerable<FurnitureKind> wallPieces) =>
            islands.All(TryPlaceIsland) && wallPieces.All(TryPlaceAtWall)
            && WalkCheck.AreConnected(_space.Bounds, Placed.Select(piece => piece.Area).Concat(_space.OpenDoors).ToList(), _space.Entries);

        private bool TryPlaceIsland(FurnitureKind kind)
        {
            for (int attempt = 0; attempt < Attempts; attempt++)
            {
                // ソファなどは暖炉を向く。背中が廊下側になり、しゃがむと隠れられる
                float angle = _space.FireplaceAngle ?? _random.Next(4) * 90f;
                Vector2 size = TurnedSize(kind, angle);
                Rect walkable = Inflate(_space.Bounds, -IslandSpacing);
                if (size.x > walkable.width || size.y > walkable.height) continue;

                var area = new Rect(Range(walkable.xMin, walkable.xMax - size.x), Range(walkable.yMin, walkable.yMax - size.y),
                    size.x, size.y);
                Rect aisle = Inflate(area, IslandSpacing);
                if (!IsFree(area) || Placed.Any(piece => piece.Area.Overlaps(aisle))) continue;

                _aisles.Add(aisle);
                Placed.Add(new PlacedFurniture(kind, _space.Room, area, angle));
                return true;
            }
            return false;
        }

        private bool TryPlaceAtWall(FurnitureKind kind)
        {
            Rect bounds = _space.Bounds;
            for (int attempt = 0; attempt < Attempts; attempt++)
            {
                // 0は手前、90は左、180は奥、270は右の壁につけ、部屋の内側を向く
                float angle = _random.Next(4) * 90f;
                Vector2 size = TurnedSize(kind, angle);
                if (size.x > bounds.width || size.y > bounds.height) continue;

                float x = angle == 90f ? bounds.xMin : angle == 270f ? bounds.xMax - size.x : Range(bounds.xMin, bounds.xMax - size.x);
                float y = angle == 0f ? bounds.yMin : angle == 180f ? bounds.yMax - size.y : Range(bounds.yMin, bounds.yMax - size.y);
                var area = new Rect(x, y, size.x, size.y);
                if (!IsFree(area) || _aisles.Any(area.Overlaps)) continue;
                if (!FurnitureCatalog.IsLow(kind) && _space.WindowAreas.Any(area.Overlaps)) continue;

                Placed.Add(new PlacedFurniture(kind, _space.Room, area, angle));
                return true;
            }
            return false;
        }

        private bool IsFree(Rect area) =>
            !_space.ClearAreas.Any(area.Overlaps) && !Placed.Any(piece => piece.Area.Overlaps(area));

        private float Range(float min, float max) => min + (float)_random.NextDouble() * (max - min);

        private static Vector2 TurnedSize(FurnitureKind kind, float angle)
        {
            Vector2 size = FurnitureCatalog.SizeOf(kind);
            return angle == 90f || angle == 270f ? new Vector2(size.y, size.x) : size;
        }

        private static Rect Inflate(Rect area, float amount) => Rect.MinMaxRect(
            area.xMin - amount, area.yMin - amount, area.xMax + amount, area.yMax + amount);
    }
}
