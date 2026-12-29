using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 家具のプレハブの中身。前（青い矢印）が部屋の内側を向き、原点は床の真ん中。
    /// 当たり判定とアイテムの置き場所をここで決め、見た目はStorageLooks、ComfortLooks、CuriosityLooksが作る。
    /// </summary>
    internal static class FurnitureModels
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Furniture/";
        private const string ModelName = "Model";

        private const int ShelfCount = 4;
        private const int BookshelfCount = 5;
        private const float ShelfHeight = 1.9f;
        private const float BookshelfHeight = 2.2f;
        private const float SofaHeight = 1.05f;
        private const float ArmchairHeight = 1.1f;

        public static GameObject Build(FurnitureKind kind)
        {
            var root = new GameObject(kind.ToString());
            Vector2 size = FurnitureCatalog.SizeOf(kind);
            AddHits(kind, root.transform, size.x, size.y);
            Dress(root, kind);
            return root;
        }

        /// <summary>見た目だけを付け替える。当たり判定とアイテムの置き場所には触らないので、何度やり直してもよい。</summary>
        public static void Dress(GameObject root, FurnitureKind kind)
        {
            List<Transform> old = root.transform.Cast<Transform>().Where(child => child.GetComponent<ItemSpot>() == null).ToList();
            foreach (Transform part in old) Object.DestroyImmediate(part.gameObject);

            Mesh mesh = SnowcatMenu.SaveMeshAt($"{Folder}{kind}.asset", BuildLook(kind));
            SnowcatMenu.AddPart(root.transform, ModelName, mesh, LoadMaterial());
        }

        internal static Material LoadMaterial() => PictureMaterial.Load(Folder + "M_Furniture.mat", Folder + "Furniture.png", hasMipmaps: false);

        internal static AtlasMesh BuildLook(FurnitureKind kind)
        {
            var mesh = new FurnitureMesh();
            Vector2 size = FurnitureCatalog.SizeOf(kind);
            float w = size.x, d = size.y;
            switch (kind)
            {
                case FurnitureKind.CoatStand: CuriosityLooks.CoatStand(mesh); break;
                case FurnitureKind.ConsoleTable: StorageLooks.ConsoleTable(mesh, w, d); break;
                case FurnitureKind.GrandfatherClock: CuriosityLooks.GrandfatherClock(mesh, w, d); break;
                case FurnitureKind.DiningTable: ComfortLooks.DiningTable(mesh, w, d); break;
                case FurnitureKind.Sideboard: StorageLooks.Sideboard(mesh, w, d); break;
                case FurnitureKind.Cabinet: StorageLooks.Cabinet(mesh, w, d); break;
                case FurnitureKind.Counter: StorageLooks.Counter(mesh, w, d); break;
                case FurnitureKind.KitchenIsland: StorageLooks.KitchenIsland(mesh, w, d); break;
                case FurnitureKind.Refrigerator: ComfortLooks.Refrigerator(mesh, w, d); break;
                case FurnitureKind.Sofa: ComfortLooks.Sofa(mesh, w, d, SofaHeight); break;
                case FurnitureKind.Armchair: ComfortLooks.Armchair(mesh, w, d, ArmchairHeight); break;
                case FurnitureKind.Piano: CuriosityLooks.Piano(mesh, w, d); break;
                case FurnitureKind.Shelf: StorageLooks.Shelf(mesh, w, d, ShelfHeight, ShelfCount); break;
                case FurnitureKind.Crate: StorageLooks.Crates(mesh, w, d); break;
                case FurnitureKind.Bookshelf: StorageLooks.Bookshelf(mesh, w, d, BookshelfHeight, BookshelfCount); break;
                case FurnitureKind.Desk: StorageLooks.Desk(mesh, w, d); break;
                case FurnitureKind.StuffedBear: CuriosityLooks.StuffedBear(mesh, w, d); break;
                case FurnitureKind.GlassCase: CuriosityLooks.GlassCase(mesh, w, d); break;
                case FurnitureKind.DoubleBed:
                case FurnitureKind.SingleBed: ComfortLooks.Bed(mesh, w, d); break;
                case FurnitureKind.Wardrobe: StorageLooks.Wardrobe(mesh, w, d); break;
                case FurnitureKind.Dresser: StorageLooks.Dresser(mesh, w, d); break;
                case FurnitureKind.Bathtub: ComfortLooks.Bathtub(mesh, w, d); break;
                case FurnitureKind.Washstand: ComfortLooks.Washstand(mesh, w, d); break;
                case FurnitureKind.Workbench: StorageLooks.Workbench(mesh, w, d); break;
                default: throw new System.ArgumentOutOfRangeException(nameof(kind), kind, "見た目を決めていない家具");
            }
            return mesh.Mesh;
        }

        /// <param name="w">幅（m）</param>
        /// <param name="d">奥行き（m）</param>
        private static void AddHits(FurnitureKind kind, Transform root, float w, float d)
        {
            switch (kind)
            {
                case FurnitureKind.CoatStand:
                    Solid(root, 1.8f, 0.3f, 0.3f);
                    break;
                case FurnitureKind.ConsoleTable:
                    Solid(root, 0.8f, w, d);
                    Spot(root, -0.3f, 0.8f, 0f);
                    Spot(root, 0.3f, 0.8f, 0f);
                    break;
                case FurnitureKind.GrandfatherClock:
                    Solid(root, 2.1f, w, d);
                    break;
                case FurnitureKind.DiningTable:
                    // 椅子の背は低いので、机だけを塞ぐ。椅子の間には入れない
                    Solid(root, 0.76f, w, d);
                    foreach (float x in new[] { -1.2f, 0f, 1.2f }) Spot(root, x, 0.77f, 0f);
                    break;
                case FurnitureKind.Sideboard:
                    Solid(root, 1f, w, d);
                    Spot(root, -0.45f, 1f, 0f);
                    Spot(root, 0.45f, 1f, 0f);
                    break;
                case FurnitureKind.Cabinet:
                    Solid(root, 2f, w, d);
                    break;
                case FurnitureKind.Counter:
                    Solid(root, 0.95f, w, d);
                    Spot(root, -0.7f, 0.95f, 0f);
                    Spot(root, -0.1f, 0.95f, 0f);
                    break;
                case FurnitureKind.KitchenIsland:
                    Solid(root, 1.05f, w, d);
                    Spot(root, -0.4f, 1.05f, 0f);
                    Spot(root, 0.4f, 1.05f, 0f);
                    break;
                case FurnitureKind.Refrigerator:
                    Solid(root, 1.8f, w, d);
                    break;
                case FurnitureKind.Sofa:
                    Seat(root, w, d, SofaHeight);
                    Spot(root, 0.4f, 0.45f, 0.1f);
                    break;
                case FurnitureKind.Armchair:
                    Seat(root, w, d, ArmchairHeight);
                    break;
                case FurnitureKind.Piano:
                    Solid(root, 1.25f, w, d);
                    Spot(root, 0f, 1.25f, -d * 0.2f);
                    break;
                case FurnitureKind.Shelf:
                    OpenShelves(root, w, d);
                    Spot(root, -0.3f, 1.29f, 0.05f);
                    Spot(root, 0.3f, 0.66f, 0.05f);
                    break;
                case FurnitureKind.Crate:
                    Solid(root, 1.1f, w, d);
                    Spot(root, 0f, 1.1f, 0f);
                    break;
                case FurnitureKind.Bookshelf:
                    Solid(root, BookshelfHeight, w, d);
                    break;
                case FurnitureKind.Desk:
                    Solid(root, 0.78f, w, d);
                    Spot(root, -0.4f, 0.78f, 0f);
                    Spot(root, 0.4f, 0.78f, 0f);
                    break;
                case FurnitureKind.StuffedBear:
                    Solid(root, 2f, w * 0.8f, d * 0.8f);
                    break;
                case FurnitureKind.GlassCase:
                    Solid(root, 1.15f, w, d);
                    Spot(root, 0f, 1.15f, 0f);
                    break;
                case FurnitureKind.DoubleBed:
                case FurnitureKind.SingleBed:
                    Hit(root, 0f, 0.3f, 0f, w, 0.6f, d);
                    Hit(root, 0f, 0.6f, -d / 2f + 0.05f, w, 1.2f, 0.1f);
                    Spot(root, 0f, 0.6f, d * 0.2f);
                    break;
                case FurnitureKind.Wardrobe:
                    Solid(root, 2.1f, w, d);
                    break;
                case FurnitureKind.Dresser:
                    Solid(root, 0.85f, w, d);
                    Spot(root, 0.3f, 0.85f, 0f);
                    break;
                case FurnitureKind.Bathtub:
                    Solid(root, 0.6f, w, d);
                    break;
                case FurnitureKind.Washstand:
                    Solid(root, 0.85f, w, d);
                    Spot(root, 0.28f, 0.85f, 0f);
                    break;
                case FurnitureKind.Workbench:
                    Solid(root, 0.9f, w, d);
                    Spot(root, 0f, 0.9f, 0f);
                    Spot(root, 0.55f, 0.9f, 0f);
                    break;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(kind), kind, "形を決めていない家具");
            }
        }

        // 背もたれの後ろにしゃがむと隠れられる
        private static void Seat(Transform root, float w, float d, float h)
        {
            Hit(root, 0f, 0.225f, 0f, w, 0.45f, d);
            Hit(root, 0f, h / 2f, -d / 2f + 0.12f, w, h, 0.24f);
        }

        // 棚の間に置いた物を、手前から拾えるようにする
        private static void OpenShelves(Transform root, float w, float d)
        {
            Hit(root, 0f, ShelfHeight / 2f, -d / 2f + 0.02f, w, ShelfHeight, 0.04f);
            for (int i = 0; i < ShelfCount; i++)
                Hit(root, 0f, Mathf.Clamp(ShelfHeight * i / (ShelfCount - 1), 0.02f, ShelfHeight - 0.02f), 0f, w, 0.04f, d);
        }

        // 家具の全体を塞ぐ当たり判定
        private static void Solid(Transform root, float h, float w, float d) => Hit(root, 0f, h / 2f, 0f, w, h, d);

        private static void Hit(Transform root, float x, float y, float z, float w, float h, float d)
        {
            var hit = root.gameObject.AddComponent<BoxCollider>();
            hit.center = new Vector3(x, y, z);
            hit.size = new Vector3(w, h, d);
        }

        private static void Spot(Transform root, float x, float y, float z)
        {
            Transform spot = new GameObject("ItemSpot").transform;
            spot.SetParent(root, false);
            spot.localPosition = new Vector3(x, y, z);
            spot.gameObject.AddComponent<ItemSpot>();
        }
    }
}
