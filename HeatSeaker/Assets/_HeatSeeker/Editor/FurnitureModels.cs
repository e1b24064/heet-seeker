using HeatSeeker.Mansion;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 箱で作った仮の家具。前（青い矢印）が部屋の内側を向き、原点は床の真ん中。
    /// 仕上げの時は、大きさと当たり判定を変えずに、プレハブの中の見た目だけを差し替える。
    /// </summary>
    internal static class FurnitureModels
    {
        private static Material Wood => DoorMenu.LoadOrCreate("M_TempFurnitureWood", new Color(0.19f, 0.11f, 0.07f));
        private static Material DarkWood => DoorMenu.LoadOrCreate("M_TempFurniture", new Color(0.10f, 0.06f, 0.04f));
        private static Material Cloth => DoorMenu.LoadOrCreate("M_TempCloth", new Color(0.32f, 0.08f, 0.07f));
        private static Material Linen => DoorMenu.LoadOrCreate("M_TempLinen", new Color(0.5f, 0.48f, 0.45f));
        private static Material Porcelain => DoorMenu.LoadOrCreate("M_TempPorcelain", new Color(0.6f, 0.6f, 0.58f));
        private static Material Fur => DoorMenu.LoadOrCreate("M_TempFur", new Color(0.17f, 0.11f, 0.07f));
        private static Material Metal => DoorMenu.LoadOrCreate("M_TempBlade", new Color(0.4f, 0.4f, 0.38f));
        private static Material Brass => DoorMenu.LoadOrCreate("M_TempKnob", new Color(0.55f, 0.42f, 0.2f));
        private static Material Glass => DoorMenu.LoadOrCreate("M_TempGlass", new Color(0.12f, 0.16f, 0.18f));

        public static GameObject Build(FurnitureKind kind)
        {
            var root = new GameObject(kind.ToString());
            Vector2 size = FurnitureCatalog.SizeOf(kind);
            Build(kind, root.transform, size.x, size.y);
            return root;
        }

        /// <param name="w">幅（m）</param>
        /// <param name="d">奥行き（m）</param>
        private static void Build(FurnitureKind kind, Transform root, float w, float d)
        {
            switch (kind)
            {
                // 暗いと人影に見える
                case FurnitureKind.CoatStand:
                    Solid(root, 1.8f, 0.3f, 0.3f);
                    Box(root, DarkWood, 0f, 0.03f, 0f, w, 0.06f, d);
                    Box(root, DarkWood, 0f, 0.9f, 0f, 0.05f, 1.75f, 0.05f);
                    Box(root, DarkWood, 0f, 1.05f, 0f, 0.44f, 0.95f, 0.24f);
                    Box(root, DarkWood, 0f, 1.7f, 0f, 0.36f, 0.03f, 0.3f);
                    Box(root, DarkWood, 0f, 1.78f, 0f, 0.22f, 0.14f, 0.22f);
                    break;
                case FurnitureKind.ConsoleTable:
                    Table(root, Wood, w, d, 0.8f);
                    Spot(root, -0.3f, 0.8f, 0f);
                    Spot(root, 0.3f, 0.8f, 0f);
                    break;
                case FurnitureKind.GrandfatherClock:
                    Solid(root, 2.1f, w, d);
                    Box(root, DarkWood, 0f, 0.2f, 0f, w, 0.4f, d);
                    Box(root, DarkWood, 0f, 1f, -0.02f, w * 0.75f, 1.3f, d * 0.8f);
                    Box(root, DarkWood, 0f, 1.85f, 0f, w, 0.5f, d);
                    Box(root, Porcelain, 0f, 1.85f, d / 2f, 0.32f, 0.32f, 0.02f);
                    Box(root, Brass, 0f, 0.9f, d * 0.4f, 0.12f, 0.12f, 0.03f);
                    break;
                case FurnitureKind.DiningTable:
                    DiningTable(root, w, d);
                    break;
                case FurnitureKind.Sideboard:
                    Chest(root, Wood, w, d, 1f, 3);
                    Spot(root, -0.45f, 1f, 0f);
                    Spot(root, 0.45f, 1f, 0f);
                    break;
                case FurnitureKind.Cabinet:
                    Chest(root, Wood, w, d, 2f, 2);
                    Box(root, Glass, 0f, 1.4f, d / 2f + 0.012f, w * 0.8f, 0.85f, 0.01f);
                    break;
                case FurnitureKind.Counter:
                    Chest(root, Linen, w, d, 0.95f, 4);
                    Box(root, Metal, 0.5f, 0.955f, 0f, 0.55f, 0.02f, 0.42f);
                    Spot(root, -0.7f, 0.95f, 0f);
                    Spot(root, -0.1f, 0.95f, 0f);
                    break;
                case FurnitureKind.KitchenIsland:
                    Chest(root, Wood, w, d, 1.05f, 3);
                    Spot(root, -0.4f, 1.05f, 0f);
                    Spot(root, 0.4f, 1.05f, 0f);
                    break;
                case FurnitureKind.Refrigerator:
                    Chest(root, Porcelain, w, d, 1.8f, 1);
                    Box(root, Metal, -w * 0.4f, 1.1f, d / 2f + 0.03f, 0.03f, 0.4f, 0.04f);
                    break;
                case FurnitureKind.Sofa:
                    Seat(root, w, d, 1.05f);
                    Spot(root, 0.4f, 0.45f, 0.1f);
                    break;
                case FurnitureKind.Armchair:
                    Seat(root, w, d, 1.1f);
                    break;
                case FurnitureKind.Piano:
                    Solid(root, 1.25f, w, d);
                    Box(root, DarkWood, 0f, 0.625f, -d * 0.2f, w, 1.25f, d * 0.6f);
                    Box(root, DarkWood, 0f, 0.68f, d * 0.2f, w, 0.12f, d * 0.55f);
                    Box(root, Porcelain, 0f, 0.745f, d * 0.3f, w * 0.9f, 0.015f, 0.15f);
                    Box(root, DarkWood, -w * 0.46f, 0.32f, d * 0.4f, 0.08f, 0.64f, 0.08f);
                    Box(root, DarkWood, w * 0.46f, 0.32f, d * 0.4f, 0.08f, 0.64f, 0.08f);
                    Spot(root, 0f, 1.25f, -d * 0.2f);
                    break;
                case FurnitureKind.Shelf:
                    Rack(root, Metal, null, w, d, 1.9f, 4);
                    Spot(root, -0.3f, 1.29f, 0.05f);
                    Spot(root, 0.3f, 0.66f, 0.05f);
                    break;
                case FurnitureKind.Crate:
                    Solid(root, 1.1f, w, d);
                    Box(root, Wood, 0f, 0.3f, 0f, w, 0.6f, d);
                    Box(root, Wood, 0.05f, 0.85f, 0f, w * 0.75f, 0.5f, d * 0.8f);
                    Spot(root, 0f, 1.1f, 0f);
                    break;
                case FurnitureKind.Bookshelf:
                    Rack(root, DarkWood, Cloth, w, d, 2.2f, 5);
                    break;
                case FurnitureKind.Desk:
                    Solid(root, 0.78f, w, d);
                    Box(root, DarkWood, 0f, 0.75f, 0f, w, 0.06f, d);
                    Box(root, DarkWood, -w * 0.36f, 0.36f, 0f, w * 0.26f, 0.72f, d * 0.9f);
                    Box(root, DarkWood, w * 0.36f, 0.36f, 0f, w * 0.26f, 0.72f, d * 0.9f);
                    Box(root, DarkWood, 0f, 0.42f, d * 0.42f, w * 0.5f, 0.6f, 0.03f);
                    Spot(root, -0.4f, 0.78f, 0f);
                    Spot(root, 0.4f, 0.78f, 0f);
                    break;
                case FurnitureKind.StuffedBear:
                    StuffedBear(root, w, d);
                    break;
                case FurnitureKind.GlassCase:
                    Solid(root, 1.15f, w, d);
                    Box(root, Wood, 0f, 0.4f, 0f, w, 0.8f, d);
                    Box(root, Glass, 0f, 0.96f, 0f, w * 0.94f, 0.32f, d * 0.92f);
                    Box(root, Wood, 0f, 1.135f, 0f, w, 0.03f, d);
                    Spot(root, 0f, 1.15f, 0f);
                    break;
                case FurnitureKind.DoubleBed:
                case FurnitureKind.SingleBed:
                    Bed(root, w, d);
                    break;
                case FurnitureKind.Wardrobe:
                    Chest(root, DarkWood, w, d, 2.1f, 2);
                    break;
                case FurnitureKind.Dresser:
                    Chest(root, Wood, w, d, 0.85f, 2);
                    Box(root, Glass, 0f, 1.25f, -d * 0.45f, w * 0.7f, 0.75f, 0.03f);
                    Spot(root, 0.3f, 0.85f, 0f);
                    break;
                case FurnitureKind.Bathtub:
                    Solid(root, 0.6f, w, d);
                    Box(root, Porcelain, 0f, 0.1f, 0f, w, 0.2f, d);
                    Box(root, Porcelain, 0f, 0.35f, -d * 0.46f, w, 0.5f, 0.06f);
                    Box(root, Porcelain, 0f, 0.35f, d * 0.46f, w, 0.5f, 0.06f);
                    Box(root, Porcelain, -w * 0.48f, 0.35f, 0f, 0.06f, 0.5f, d);
                    Box(root, Porcelain, w * 0.48f, 0.35f, 0f, 0.06f, 0.5f, d);
                    Box(root, Brass, w * 0.48f, 0.7f, 0f, 0.05f, 0.2f, 0.05f);
                    break;
                case FurnitureKind.Washstand:
                    Chest(root, Porcelain, w, d, 0.85f, 2);
                    Box(root, Glass, 0f, 1.5f, -d * 0.48f, w * 0.75f, 0.8f, 0.02f);
                    Spot(root, 0.28f, 0.85f, 0f);
                    break;
                case FurnitureKind.Workbench:
                    Table(root, Wood, w, d, 0.9f);
                    Box(root, Metal, -w * 0.38f, 0.98f, d * 0.2f, 0.16f, 0.16f, 0.2f);
                    Spot(root, 0f, 0.9f, 0f);
                    Spot(root, 0.55f, 0.9f, 0f);
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(kind), kind, "形を決めていない家具");
            }
        }

        private static void Table(Transform root, Material material, float w, float d, float h)
        {
            Solid(root, h, w, d);
            Box(root, material, 0f, h - 0.03f, 0f, w, 0.06f, d);
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                    Box(root, material, x * (w / 2f - 0.05f), h / 2f - 0.03f, z * (d / 2f - 0.05f), 0.07f, h - 0.06f, 0.07f);
        }

        private static void DiningTable(Transform root, float w, float d)
        {
            const float Height = 0.76f;
            const int ChairsPerSide = 4;
            float tableDepth = d - 0.8f;

            // 椅子の背は低いので、机だけを塞ぐ。椅子の間には入れない
            Solid(root, Height, w, d);
            Box(root, DarkWood, 0f, Height - 0.03f, 0f, w, 0.06f, tableDepth);
            Box(root, Cloth, 0f, Height + 0.005f, 0f, w * 0.96f, 0.01f, tableDepth * 0.35f);
            Box(root, DarkWood, -w * 0.36f, 0.35f, 0f, 0.12f, 0.7f, tableDepth * 0.7f);
            Box(root, DarkWood, w * 0.36f, 0.35f, 0f, 0.12f, 0.7f, tableDepth * 0.7f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < ChairsPerSide; i++)
                {
                    float x = (i - (ChairsPerSide - 1) / 2f) * w / ChairsPerSide;
                    float z = side * (d / 2f - 0.22f);
                    Box(root, DarkWood, x, 0.45f, z, 0.44f, 0.05f, 0.42f);
                    Box(root, DarkWood, x, 0.75f, z + side * 0.2f, 0.44f, 0.6f, 0.04f);
                    Box(root, DarkWood, x - 0.19f, 0.22f, z, 0.04f, 0.44f, 0.38f);
                    Box(root, DarkWood, x + 0.19f, 0.22f, z, 0.04f, 0.44f, 0.38f);
                }
            }
            Spot(root, -1.2f, Height + 0.01f, 0f);
            Spot(root, 0f, Height + 0.01f, 0f);
            Spot(root, 1.2f, Height + 0.01f, 0f);
        }

        // 扉か引き出しの付いた箱
        private static void Chest(Transform root, Material material, float w, float d, float h, int doors)
        {
            Solid(root, h, w, d);
            Box(root, material, 0f, h / 2f, 0f, w, h, d);
            float doorWidth = w / doors;
            for (int i = 0; i < doors; i++)
            {
                float x = (i - (doors - 1) / 2f) * doorWidth;
                Box(root, material, x, h * 0.5f, d / 2f + 0.005f, doorWidth * 0.86f, h * 0.84f, 0.02f);
                Box(root, Brass, x + doorWidth * 0.32f, h * 0.55f, d / 2f + 0.02f, 0.03f, 0.03f, 0.03f);
            }
        }

        // 背もたれの後ろにしゃがむと隠れられる
        private static void Seat(Transform root, float w, float d, float h)
        {
            Hit(root, 0f, 0.225f, 0f, w, 0.45f, d);
            Hit(root, 0f, h / 2f, -d / 2f + 0.12f, w, h, 0.24f);
            Box(root, Cloth, 0f, 0.27f, 0.05f, w * 0.98f, 0.36f, d * 0.88f);
            Box(root, Cloth, 0f, h / 2f, -d / 2f + 0.12f, w, h, 0.24f);
            Box(root, Cloth, -w / 2f + 0.1f, 0.33f, 0f, 0.2f, 0.66f, d);
            Box(root, Cloth, w / 2f - 0.1f, 0.33f, 0f, 0.2f, 0.66f, d);
        }

        private static void Rack(Transform root, Material frame, Material books, float w, float d, float h, int shelves)
        {
            if (books != null) Solid(root, h, w, d);
            else HitOpenShelves(root, w, d, h, shelves);
            Box(root, frame, -w / 2f + 0.02f, h / 2f, 0f, 0.04f, h, d);
            Box(root, frame, w / 2f - 0.02f, h / 2f, 0f, 0.04f, h, d);
            Box(root, frame, 0f, h / 2f, -d / 2f + 0.01f, w, h, 0.02f);
            for (int i = 0; i < shelves; i++)
            {
                float y = h * i / (shelves - 1);
                Box(root, frame, 0f, Mathf.Clamp(y, 0.02f, h - 0.02f), 0f, w, 0.04f, d);
                if (books == null || i == shelves - 1) continue;
                // 段ごとに本の量を変えて、読まれていた様子を出す
                float filled = w * (0.9f - 0.13f * (i * 3 % 4));
                Box(root, books, (filled - w) / 2f + 0.05f, y + 0.18f, -0.03f, filled - 0.06f, 0.3f, d * 0.6f);
            }
        }

        // 棚の間に置いた物を、手前から拾えるようにする
        private static void HitOpenShelves(Transform root, float w, float d, float h, int shelves)
        {
            Hit(root, 0f, h / 2f, -d / 2f + 0.02f, w, h, 0.04f);
            for (int i = 0; i < shelves; i++) Hit(root, 0f, Mathf.Clamp(h * i / (shelves - 1), 0.02f, h - 0.02f), 0f, w, 0.04f, d);
        }

        private static void Bed(Transform root, float w, float d)
        {
            Hit(root, 0f, 0.3f, 0f, w, 0.6f, d);
            Hit(root, 0f, 0.6f, -d / 2f + 0.05f, w, 1.2f, 0.1f);
            Box(root, DarkWood, 0f, 0.18f, 0f, w, 0.3f, d);
            Box(root, DarkWood, 0f, 0.6f, -d / 2f + 0.05f, w, 1.2f, 0.1f);
            Box(root, Linen, 0f, 0.44f, 0.04f, w * 0.96f, 0.24f, d * 0.93f);
            Box(root, Cloth, 0f, 0.55f, d * 0.17f, w, 0.08f, d * 0.64f);
            Box(root, Linen, 0f, 0.61f, -d * 0.36f, w * 0.7f, 0.12f, 0.4f);
            Spot(root, 0f, 0.6f, d * 0.2f);
        }

        // 立ち上がった熊。暗いとGuestと見間違える高さにする
        private static void StuffedBear(Transform root, float w, float d)
        {
            Solid(root, 2f, w * 0.8f, d * 0.8f);
            Box(root, DarkWood, 0f, 0.06f, 0f, w, 0.12f, d);
            for (int side = -1; side <= 1; side += 2)
            {
                Box(root, Fur, side * 0.17f, 0.42f, 0f, 0.24f, 0.6f, 0.28f);
                Box(root, Fur, side * 0.34f, 1.3f, 0.14f, 0.16f, 0.2f, 0.5f);
                Box(root, Fur, side * 0.14f, 2f, 0f, 0.1f, 0.1f, 0.06f);
            }
            Box(root, Fur, 0f, 1.12f, 0f, 0.6f, 0.86f, 0.42f);
            Box(root, Fur, 0f, 1.78f, 0.03f, 0.34f, 0.36f, 0.34f);
            Box(root, Fur, 0f, 1.71f, 0.25f, 0.17f, 0.15f, 0.18f);
        }

        // 家具の全体を塞ぐ当たり判定
        private static void Solid(Transform root, float h, float w, float d) => Hit(root, 0f, h / 2f, 0f, w, h, d);

        private static void Hit(Transform root, float x, float y, float z, float w, float h, float d)
        {
            var hit = root.gameObject.AddComponent<BoxCollider>();
            hit.center = new Vector3(x, y, z);
            hit.size = new Vector3(w, h, d);
        }

        // 見た目だけの箱。中心の場所と大きさ
        private static void Box(Transform root, Material material, float x, float y, float z, float w, float h, float d) =>
            DoorMenu.Decorate(root, "Part", material, new Vector3(x, y, z), new Vector3(w, h, d));

        private static void Spot(Transform root, float x, float y, float z)
        {
            Transform spot = new GameObject("ItemSpot").transform;
            spot.SetParent(root, false);
            spot.localPosition = new Vector3(x, y, z);
            spot.gameObject.AddComponent<ItemSpot>();
        }
    }
}
