using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 1つの階の、目に見える壁、床、天井、絨毯、扉の枠、梁の形。当たり判定と影は、別に置く箱が受け持つ。
    /// 壁は部屋の内側ごとに面を作るので、1枚の壁の表と裏に、別の壁紙を貼れる。ガレージだけは、専用の内装がある。
    /// </summary>
    public sealed class InteriorModel
    {
        private const float Cell = RoomCatalog.CellSize;
        private const float WallFaceDepth = 0.05f;
        private const float CeilingHeight = 3f;
        // 絵の大きさ（m）
        private const float PictureWidth = 2f;
        // 頂点を荒い目に合わせる見た目なので、面の継ぎ目に隙間が見えることがある。すぐ裏にも同じ絵を置いて隠す
        private const float Behind = 0.03f;
        private const float Under = 0.06f;
        // 壁の上下の端は、床と天井の裏に隠す
        private const float Tuck = 0.04f;
        private const float CasingWidth = 0.1f;
        private const float CasingDepth = 0.02f;
        private const float BeamWidth = 0.16f;
        private const float BeamDrop = 0.13f;
        private const int BeamSpacing = 2;
        // 廊下の両脇に、木の床を残す
        private const float CarpetWidth = 0.9f;
        private const float CarpetSide = (Cell - CarpetWidth) / 2f;

        // 絨毯の絵の、まっすぐな所、角（左と下が開く）、端（下が開く）
        private static readonly Rect StraightCarpet = new Rect(0f, 0.5f, 0.5f, 0.5f);
        private static readonly Rect CornerCarpet = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
        private static readonly Rect EndCarpet = new Rect(0f, 0f, 0.5f, 0.5f);

        private readonly FloorPlan _plan;
        private readonly bool _isGround;
        private readonly CarpetLayout _carpet;
        private readonly Dictionary<InteriorSurface, SurfaceMesh> _surfaces = new Dictionary<InteriorSurface, SurfaceMesh>();

        /// <summary>素材ごとの形。</summary>
        public IReadOnlyDictionary<InteriorSurface, SurfaceMesh> Surfaces => _surfaces;

        private InteriorModel(FloorPlan plan, bool isGround)
        {
            _plan = plan;
            _isGround = isGround;
            _carpet = new CarpetLayout(plan);
        }

        public static InteriorModel Build(FloorPlan plan, bool isGround)
        {
            var model = new InteriorModel(plan, isGround);
            foreach (WallFace face in WallFace.Find(plan).Where(face => face.Space != RoomKind.Garage)) model.AddWall(face);
            foreach (Doorway door in plan.Doors.Where(door => door.Kind != DoorKind.Boarded)) model.AddCasing(door);
            foreach (KeyValuePair<RoomKind, RectInt> room in plan.Rooms.Where(room => room.Key != RoomKind.Garage)) model.AddRoom(room.Key, room.Value);
            foreach (Vector2Int cell in plan.Corridor) model.AddCeiling(new RectInt(cell.x, cell.y, 1, 1));
            foreach (RectInt area in FindStraightCorridors(plan)) model.AddBeams(area);
            foreach (Vector2Int cell in model._carpet.Cells) model.AddCarpet(cell);
            return model;
        }

        /// <summary>廊下を、同じ列に並ぶマスごとの長方形に分ける。</summary>
        internal static IEnumerable<RectInt> FindStraightCorridors(FloorPlan plan) =>
            from cell in plan.Corridor
            group cell.y by cell.x into column
            select new RectInt(column.Key, column.Min(), 1, column.Max() - column.Min() + 1);

        private SurfaceMesh On(InteriorSurface surface)
        {
            if (!_surfaces.TryGetValue(surface, out SurfaceMesh mesh)) _surfaces[surface] = mesh = new SurfaceMesh();
            return mesh;
        }

        // ---- 壁 ----

        private void AddWall(in WallFace face)
        {
            Vector3 toward = Flat(face.Toward), right = Flat(face.Right);
            Vector3 middle = CenterOf(face.Cell) + toward * (Cell / 2f - WallFaceDepth);
            // 1階の階段は、2階まで吹き抜けになっている
            float height = _isGround && RoomCatalog.IsStairs(face.Space) ? RoomCatalog.FloorHeight : CeilingHeight;
            float left = -Cell / 2f - Overhang(face.ContinuesLeft, face.IsLeftOuterCorner);
            float end = Cell / 2f + Overhang(face.ContinuesRight, face.IsRightOuterCorner);
            SurfaceMesh mesh = On(InteriorStyle.WallOf(face.Space));

            if (face.Opening == null)
            {
                AddWallPart(mesh, middle, right, Rect.MinMaxRect(left, 0f, end, height), height);
                return;
            }

            const float Half = DoorOpening.Width / 2f;
            float top = DoorOpening.HeightOf(face.Opening.Value);
            foreach (Vector3 depth in new[] { Vector3.zero, toward * Behind })
            {
                AddWallPart(mesh, middle + depth, right, Rect.MinMaxRect(left, 0f, -Half, top), height);
                AddWallPart(mesh, middle + depth, right, Rect.MinMaxRect(left, top, -Half, height), height);
                AddWallPart(mesh, middle + depth, right, Rect.MinMaxRect(-Half, top, Half, height), height);
                AddWallPart(mesh, middle + depth, right, Rect.MinMaxRect(Half, top, end, height), height);
                AddWallPart(mesh, middle + depth, right, Rect.MinMaxRect(Half, 0f, end, top), height);
            }
        }

        // 張り出した角は、壁の厚みの分まで伸ばす。くぼんだ角は、交わる壁の中に隠れるまで伸ばす
        private static float Overhang(bool continues, bool isOuterCorner) =>
            continues ? 0f : isOuterCorner ? WallFaceDepth : WallFaceDepth - 0.001f;

        /// <param name="area">壁に向かって、マスの真ん中の床から測った範囲（m）</param>
        private static void AddWallPart(SurfaceMesh mesh, Vector3 middle, Vector3 right, Rect area, float height)
        {
            // 絵は隣の面とつながるように、館の中での場所から決める
            float along = Vector3.Dot(middle, right);
            // 吹き抜けの壁は、2階の壁の下の端にちょうどつながる所で止める。重ねると、ちらつく
            float topEnd = height > CeilingHeight ? height - Tuck : height + Tuck;
            float bottom = area.yMin <= 0f ? -Tuck : area.yMin, top = area.yMax >= height ? topEnd : area.yMax;
            mesh.Add(middle + right * area.xMin + Vector3.up * bottom, right * area.width, Vector3.up * (top - bottom),
                Rect.MinMaxRect((along + area.xMin) / PictureWidth, Mathf.Max(area.yMin / height, 0.003f),
                    (along + area.xMax) / PictureWidth, Mathf.Min(area.yMax / height, 0.997f)));
        }

        // ---- 扉の枠 ----

        private void AddCasing(in Doorway door)
        {
            var inward = new Vector3(door.Cell.x - door.BeyondCell.x, 0f, door.Cell.y - door.BeyondCell.y);
            Vector3 middle = (CenterOf(door.Cell) + CenterOf(door.BeyondCell)) / 2f;
            float height = DoorOpening.HeightOf(door.Kind);
            const float Half = DoorOpening.Width / 2f;
            const float Front = WallFaceDepth + CasingDepth;
            SurfaceMesh mesh = On(InteriorSurface.Trim);

            foreach (Vector3 forward in new[] { inward, -inward })
            {
                // forwardの側に立って、扉を見た時の右
                var right = new Vector3(-forward.z, 0f, forward.x);
                Vector3 face = middle + forward * Front;
                AddUpright(mesh, face - right * (Half + CasingWidth), right * CasingWidth, height + CasingWidth);
                AddUpright(mesh, face + right * Half, right * CasingWidth, height + CasingWidth);
                mesh.Add(face - right * Half + Vector3.up * height, right * DoorOpening.Width, Vector3.up * CasingWidth, Along(DoorOpening.Width, CasingWidth));
                // 壁から出ている分の、横の面
                AddUpright(mesh, face - right * (Half + CasingWidth) - forward * CasingDepth, forward * CasingDepth, height + CasingWidth);
                AddUpright(mesh, face + right * (Half + CasingWidth), -forward * CasingDepth, height + CasingWidth);
                // 穴の内側の、横の面。左右は、反対の側から見た時に作る
                AddUpright(mesh, face + right * Half - forward * (Front * 2f), forward * (Front * 2f), height);
            }
            Vector3 across = new Vector3(-inward.z, 0f, inward.x) * DoorOpening.Width;
            mesh.Add(middle - across / 2f - inward * Front + Vector3.up * height, across, inward * (Front * 2f), Along(DoorOpening.Width, Front * 2f));
        }

        // 縦に長い板。木目が縦に通るように、絵を寝かせて貼る
        private static void AddUpright(SurfaceMesh mesh, Vector3 corner, Vector3 right, float height)
        {
            int first = mesh.Vertices.Count;
            mesh.Add(corner, right, Vector3.up * height, new Rect(0f, 0f, 1f, 1f));
            float length = height / PictureWidth, width = Mathf.Max(right.magnitude * 4f, 0.1f);
            mesh.Uvs[first] = new Vector2(0f, 0f);
            mesh.Uvs[first + 1] = new Vector2(0f, width);
            mesh.Uvs[first + 2] = new Vector2(length, width);
            mesh.Uvs[first + 3] = new Vector2(length, 0f);
        }

        private static Rect Along(float length, float width) => new Rect(0f, 0f, length / PictureWidth, width * 4f);

        // ---- 床と天井 ----

        private void AddRoom(RoomKind room, RectInt area)
        {
            bool isStairs = RoomCatalog.IsStairs(room);
            // 2階の階段には、上りきった所にだけ床がある
            RectInt floor = isStairs && !_isGround ? new RectInt(area.xMin, area.yMax - 1, area.width, 1) : area;
            InteriorSurface surface = InteriorStyle.FloorOf(room);
            if (room == RoomKind.EntranceHall)
            {
                // 絨毯を敷く列は、床と一緒に作る
                int column = _plan.StartCell.x;
                AddFloor(surface, new RectInt(floor.xMin, floor.yMin, column - floor.xMin, floor.height));
                AddFloor(surface, new RectInt(column + 1, floor.yMin, floor.xMax - column - 1, floor.height));
            }
            else AddFloor(surface, floor);

            if (isStairs && _isGround)
            {
                StairsModel.Add(On, area);
                return;
            }
            AddCeiling(area);
            if (!isStairs) AddBeams(area);
        }

        private void AddFloor(InteriorSurface surface, RectInt area)
        {
            if (area.width <= 0) return;

            Vector3 corner = CornerOf(area);
            AddFlat(On(surface), corner, area.width * Cell, area.height * Cell);
            AddFlat(On(surface), corner + Vector3.down * Under, area.width * Cell, area.height * Cell);
        }

        // 絵は、館の中での場所から決める
        private static void AddFlat(SurfaceMesh mesh, Vector3 corner, float width, float length) =>
            mesh.Add(corner, Vector3.right * width, Vector3.forward * length,
                new Rect(corner.x / PictureWidth, corner.z / PictureWidth, width / PictureWidth, length / PictureWidth));

        private void AddCeiling(RectInt area)
        {
            float width = area.width * Cell, length = area.height * Cell;
            foreach (float height in new[] { CeilingHeight, CeilingHeight + Under })
            {
                Vector3 corner = CornerOf(area) + new Vector3(width, height, 0f);
                On(InteriorSurface.Ceiling).Add(corner, Vector3.left * width, Vector3.forward * length,
                    new Rect(-corner.x / PictureWidth, corner.z / PictureWidth, width / PictureWidth, length / PictureWidth));
            }
        }

        // 梁は短い方の向きに渡す
        private void AddBeams(RectInt area)
        {
            bool isAlongX = area.width <= area.height;
            int count = isAlongX ? area.height : area.width;
            Vector3 along = isAlongX ? Vector3.right * (area.width * Cell) : Vector3.forward * (area.height * Cell);
            Vector3 step = isAlongX ? Vector3.forward : Vector3.right;
            for (int i = 1; i < count; i += BeamSpacing) AddBeam(CornerOf(area) + step * (i * Cell), along, step);
        }

        private void AddBeam(Vector3 start, Vector3 along, Vector3 across)
        {
            SurfaceMesh mesh = On(InteriorSurface.Trim);
            Vector3 bottom = start + Vector3.up * (CeilingHeight - BeamDrop);
            Rect side = Along(along.magnitude, BeamDrop);
            foreach (Vector3 facing in new[] { across, -across })
            {
                // facingの側から見た時の右
                var right = new Vector3(-facing.z, 0f, facing.x);
                Vector3 reach = right * along.magnitude;
                bool isFromStart = Vector3.Dot(right, along) > 0f;
                mesh.Add(bottom + facing * (BeamWidth / 2f) + (isFromStart ? Vector3.zero : along), reach, Vector3.up * (BeamDrop + Tuck), side);
            }
            // 下から見上げる面。右と上が決まれば、見る向きも決まる
            bool isFlipped = Vector3.Cross(along, across).y > 0f;
            Vector3 corner = bottom - across * (BeamWidth / 2f) + (isFlipped ? Vector3.zero : along);
            mesh.Add(corner, isFlipped ? along : -along, across * BeamWidth, Along(along.magnitude, BeamWidth));
        }

        // ---- 絨毯 ----

        // 床と重ねると、ちらつく。1マスを3×3に分けて、床と絨毯のどちらかを1枚ずつ置く
        private void AddCarpet(Vector2Int cell)
        {
            List<Vector2Int> ways = _carpet.DirectionsFrom(cell);
            AddFlat(On(InteriorSurface.WoodFloor), CornerOf(new RectInt(cell.x, cell.y, 1, 1)) + Vector3.down * Under, Cell, Cell);
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    var side = new Vector2Int(x, y);
                    if (x == 0 && y == 0) AddCarpetCenter(cell, ways);
                    else if (ways.Contains(side)) AddCarpetArm(cell, side);
                    else AddBareFloor(cell, side);
                }
            }
        }

        private void AddBareFloor(Vector2Int cell, Vector2Int side)
        {
            var size = new Vector2(side.x == 0 ? CarpetWidth : CarpetSide, side.y == 0 ? CarpetWidth : CarpetSide);
            const float Offset = (Cell - CarpetSide) / 2f;
            Vector3 center = CenterOf(cell) + Flat(side) * Offset;
            AddFlat(On(InteriorSurface.WoodFloor), center - new Vector3(size.x, 0f, size.y) / 2f, size.x, size.y);
        }

        private void AddCarpetArm(Vector2Int cell, Vector2Int way)
        {
            Vector3 up = Flat(way), right = RightOf(up);
            Rect picture = StraightCarpet;
            picture.height *= CarpetSide / CarpetWidth;
            On(InteriorSurface.Carpet).Add(CenterOf(cell) + up * (CarpetWidth / 2f) - right * (CarpetWidth / 2f), right * CarpetWidth, up * CarpetSide, picture);
        }

        private void AddCarpetCenter(Vector2Int cell, List<Vector2Int> ways)
        {
            Rect picture;
            Vector3 up;
            if (ways.Count == 1)
            {
                picture = EndCarpet;
                up = -Flat(ways[0]);
            }
            else if (ways[0] + ways[1] == Vector2Int.zero)
            {
                picture = StraightCarpet;
                up = Flat(ways[0]);
            }
            else
            {
                picture = CornerCarpet;
                // 絵の下と左が、2つの続く向きに来るように回す
                up = -Flat(ways[0]);
                if (-RightOf(up) != Flat(ways[1])) up = -Flat(ways[1]);
            }
            Vector3 right = RightOf(up);
            On(InteriorSurface.Carpet).Add(CenterOf(cell) - (right + up) * (CarpetWidth / 2f), right * CarpetWidth, up * CarpetWidth, picture);
        }

        // ---- 場所 ----

        // 上から見た時の右
        private static Vector3 RightOf(Vector3 up) => new Vector3(up.z, 0f, -up.x);

        private static Vector3 Flat(Vector2Int direction) => new Vector3(direction.x, 0f, direction.y);

        private static Vector3 CenterOf(Vector2Int cell) => new Vector3((cell.x + 0.5f) * Cell, 0f, (cell.y + 0.5f) * Cell);

        private static Vector3 CornerOf(RectInt area) => new Vector3(area.xMin * Cell, 0f, area.yMin * Cell);
    }
}
