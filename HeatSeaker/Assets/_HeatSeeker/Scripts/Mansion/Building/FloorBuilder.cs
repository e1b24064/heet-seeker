using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Escape;
using HeatSeeker.Temperature;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 1つの階の床、天井、壁、扉、暖炉、家具を並べる。
    /// 床、天井、壁の箱は、当たり判定と影だけに使い、見た目はInteriorModelの面が受け持つ。
    /// </summary>
    internal sealed class FloorBuilder
    {
        private const float Cell = RoomCatalog.CellSize;
        private const float WallThickness = 0.1f;
        private const float CeilingHeight = 3f;
        // 上の階の床と重ならないように、床と天井で厚みを分け合う
        private const float SlabThickness = 0.1f;
        // 壁の上端は、上の階の床の中に隠す。同じ高さにすると、扉の足元でちらつく
        private const float WallTop = RoomCatalog.FloorHeight - 0.01f;
        private const float WallBottom = -SlabThickness / 2f;
        // 角で交わる壁の中に、端を隠す
        private const float WallOverlap = WallThickness / 2f - 0.002f;
        private const float DoorWidth = DoorOpening.Width;
        // 外と同じ寒さ
        private const float GarageLossPerSecond = 0.8f;
        private const float SwitchHeight = 1.3f;

        private readonly Transform _parent;
        private readonly MansionParts _parts;
        private readonly FloorPlan _plan;
        private readonly bool _isGround;

        /// <param name="parent">この階の親。床の高さに置いておく</param>
        public FloorBuilder(Transform parent, MansionParts parts, FloorPlan plan, bool isGround)
        {
            _parent = parent;
            _parts = parts;
            _plan = plan;
            _isGround = isGround;
        }

        /// <returns>アイテムを置ける場所と、それがある部屋</returns>
        public ILookup<RoomKind, ItemSpot> PlaceFurniture(IEnumerable<PlacedFurniture> furniture)
        {
            var spots = new List<KeyValuePair<RoomKind, ItemSpot>>();
            foreach (PlacedFurniture piece in furniture)
            {
                Transform placed = Object.Instantiate(_parts.Furniture[(int)piece.Kind], _parent).transform;
                placed.localPosition = new Vector3(piece.Area.center.x, 0f, piece.Area.center.y);
                placed.localRotation = Quaternion.Euler(0f, piece.Angle, 0f);
                foreach (ItemSpot spot in placed.GetComponentsInChildren<ItemSpot>())
                    spots.Add(new KeyValuePair<RoomKind, ItemSpot>(piece.Room, spot));
            }
            return spots.ToLookup(spot => spot.Key, spot => spot.Value);
        }

        /// <summary>ヴォスの遺体を、床に倒しておく。</summary>
        public void PlaceBody(PlacedBody body)
        {
            // メニューで作り直すまでは、まだプレハブがない
            if (_parts.Voss == null) return;

            Transform placed = Object.Instantiate(_parts.Voss, _parent).transform;
            placed.localPosition = ToPoint(body.Area.center);
            placed.localRotation = Quaternion.Euler(0f, body.Angle, 0f);
        }

        public void Build()
        {
            foreach (KeyValuePair<RoomKind, RectInt> room in _plan.Rooms)
            {
                if (RoomCatalog.IsStairs(room.Key)) BuildStairwell(room.Value);
                else if (room.Key == RoomKind.Garage) BuildGarageRoom(room.Value);
                else BuildSlabs(room.Key.ToString(), room.Value, _parts.Floor);

                if (RoomCatalog.HasFireplace(room.Key)) PlaceFireplace(room.Key);
            }
            foreach (RectInt area in InteriorModel.FindStraightCorridors(_plan)) BuildSlabs("Corridor", area, _parts.Floor);
            foreach (WallRun wall in WallPlanner.FindWalls(_plan)) BuildWall(wall);
            foreach (Doorway door in _plan.Doors) BuildDoorway(door);
            foreach (DoorSwing swing in _plan.Swings) PlaceDoor(swing);
            BuildInterior();
        }

        private void BuildInterior()
        {
            foreach (KeyValuePair<InteriorSurface, SurfaceMesh> surface in InteriorModel.Build(_plan, _isGround).Surfaces)
                AddSurface(surface.Key.ToString(), surface.Value.Vertices, surface.Value.Uvs, surface.Value.Triangles, _parts.Interior[(int)surface.Key]);
        }

        // 影は、後ろの箱が落とす
        private void AddSurface(string name, List<Vector3> vertices, List<Vector2> uvs, List<int> triangles, Material material)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var placed = new GameObject(name);
            placed.transform.SetParent(_parent, false);
            placed.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = placed.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <returns>床と天井</returns>
        private GameObject[] BuildSlabs(string name, RectInt area, Material floor) => new[]
        {
            Slab($"{name}Floor", floor, area, -SlabThickness),
            Slab($"{name}Ceiling", _parts.Wall, area, CeilingHeight),
        };

        // 床と天井は、当たり判定だけを残す。見た目は、シャッターと一緒に置く内装が受け持つ
        private void BuildGarageRoom(RectInt area)
        {
            foreach (GameObject slab in BuildSlabs("Garage", area, _parts.Concrete)) slab.GetComponent<Renderer>().enabled = false;

            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            Vector2 outerInward = OuterWall.Find(_plan, RoomKind.Garage).Inward;
            foreach (Vector2 inward in new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down })
            {
                // シャッターのある壁は、内装と一緒に作ってある
                if (inward == outerInward) continue;

                int cells = inward.x == 0f ? area.width : area.height;
                Vector2 wall = area.center - new Vector2(inward.x * area.width, inward.y * area.height) / 2f;
                List<Rect> areas = WallPanels.FindAreas(cells, FindDoorCell(wall, inward, cells), new Vector2(DoorWidth, DoorOpening.DoorHeight), CeilingHeight);
                WallPanels.Add(vertices, uvs, triangles, areas, ToPoint(wall * Cell), ToPoint(inward), cells * Cell, CeilingHeight);
            }

            AddSurface("GarageWalls", vertices, uvs, triangles, _parts.GarageWall);
        }

        /// <param name="wall">壁の真ん中の場所。マスで数える</param>
        /// <returns>部屋の中から見て、左から何マス目に扉があるか。なければ-1</returns>
        private int FindDoorCell(Vector2 wall, Vector2 inward, int cells)
        {
            var right = new Vector2(-inward.y, inward.x);
            foreach (Doorway door in _plan.Doors)
            {
                if (!door.Touches(RoomKind.Garage)) continue;

                // 2マスの真ん中が、扉の場所になる
                Vector2 offset = new Vector2(door.Cell.x + door.BeyondCell.x + 1f, door.Cell.y + door.BeyondCell.y + 1f) / 2f - wall;
                if (Mathf.Abs(Vector2.Dot(offset, inward)) < 0.1f) return Mathf.FloorToInt(Vector2.Dot(offset, right) + cells / 2f);
            }
            return -1;
        }

        // 階段は1階から2階の天井まで吹き抜けにして、2階には上りきった所の床だけを作る
        private void BuildStairwell(RectInt area)
        {
            if (_isGround)
            {
                Slab("StairsFloor", _parts.Floor, area, -SlabThickness);
                StairsBuilder.Build(_parent, _parts.Wall, area);
                return;
            }
            Slab("StairsLanding", _parts.Floor, new RectInt(area.xMin, area.yMax - 1, area.width, 1), -SlabThickness);
            Slab("StairsCeiling", _parts.Wall, area, CeilingHeight);
        }

        private GameObject Slab(string name, Material material, RectInt area, float bottom) =>
            Boxes.CreateHidden(_parent, name, material,
                new Vector3(area.xMin * Cell, bottom, area.yMin * Cell),
                new Vector3(area.xMax * Cell, bottom + SlabThickness, area.yMax * Cell));

        private void BuildWall(WallRun wall) =>
            BuildWallPart("Wall", wall.First, -WallOverlap, wall.Length * Cell + WallOverlap, WallBottom, WallTop);

        private void BuildDoorway(Doorway door)
        {
            GridEdge edge = GridEdge.Between(door.Cell, door.BeyondCell);
            if (door.Kind != DoorKind.Boarded)
            {
                float side = (Cell - DoorWidth) / 2f;
                float height = DoorOpening.HeightOf(door.Kind);
                BuildWallPart("DoorSide", edge, -WallOverlap, side, WallBottom, WallTop);
                BuildWallPart("DoorSide", edge, Cell - side, Cell + WallOverlap, WallBottom, WallTop);
                BuildWallPart("DoorTop", edge, side, Cell - side, height, WallTop);
            }

            if (door.Kind != DoorKind.Boarded) return;

            Vector2Int toRoom = door.Cell - door.BeyondCell;
            Transform placed = Object.Instantiate(_parts.DoorOf(door.Kind), _parent).transform;
            placed.localPosition = ToPoint(edge, Cell / 2f, 0f, 0f);
            placed.localRotation = Quaternion.LookRotation(new Vector3(toRoom.x, 0f, toRoom.y));
        }

        // 扉は、左の端が蝶番になっている
        private void PlaceDoor(DoorSwing swing)
        {
            GameObject placed = Object.Instantiate(_parts.DoorOf(swing.Door.Kind), _parent);
            Vector3 forward = Vector3.Cross(ToPoint(swing.Along), Vector3.up);
            placed.transform.localPosition = ToPoint(swing.Center);
            placed.transform.localRotation = Quaternion.LookRotation(forward);

            bool opensForward = Vector3.Dot(ToPoint(swing.Inward), forward) > 0f;
            placed.GetComponent<Door>().SetOpenAngle(opensForward ? -swing.Angle : swing.Angle);
        }

        /// <param name="from">境目の端から測った、始まりの位置（m）</param>
        /// <param name="to">境目の端から測った、終わりの位置（m）</param>
        private void BuildWallPart(string name, GridEdge edge, float from, float to, float bottom, float top) =>
            Boxes.CreateHidden(_parent, name, _parts.Wall,
                ToPoint(edge, from, bottom, -WallThickness / 2f), ToPoint(edge, to, top, WallThickness / 2f));

        /// <param name="along">境目に沿った位置（m）</param>
        /// <param name="across">境目から離れる位置（m）</param>
        private static Vector3 ToPoint(GridEdge edge, float along, float height, float across)
        {
            float x = edge.Start.x * Cell;
            float z = edge.Start.y * Cell;
            return edge.IsAlongX ? new Vector3(x + along, height, z + across) : new Vector3(x + across, height, z + along);
        }

        // 間取りの上の場所を、床の上の場所に直す
        private static Vector3 ToPoint(Vector2 position) => new Vector3(position.x, 0f, position.y);

        private void PlaceFireplace(RoomKind room)
        {
            OuterWall wall = OuterWall.Find(_plan, room);
            Transform placed = Object.Instantiate(_parts.Fireplace, _parent).transform;
            placed.localPosition = ToPoint(wall.Center * Cell + wall.Inward * (WallThickness / 2f));
            placed.localRotation = Quaternion.LookRotation(ToPoint(wall.Inward));
        }

        /// <summary>ガレージに、除雪車と、壊れて吹雪が吹き込むシャッターを置く。部屋の中は外と同じ寒さになる。</summary>
        /// <returns>置いた除雪車</returns>
        public EscapeEnding BuildGarage()
        {
            RectInt area = _plan.Rooms[RoomKind.Garage];
            OuterWall wall = OuterWall.Find(_plan, RoomKind.Garage);
            Vector3 center = ToPoint(area.center * Cell);

            Transform shutter = Object.Instantiate(_parts.Shutter, _parent).transform;
            shutter.localPosition = ToPoint(wall.Center * Cell);
            shutter.localRotation = Quaternion.LookRotation(ToPoint(wall.Inward));

            // 前をシャッターへ向けて、そのまま外へ出られるようにする
            EscapeEnding snowcat = Object.Instantiate(_parts.Snowcat, _parent);
            snowcat.transform.localPosition = center;
            snowcat.transform.localRotation = Quaternion.LookRotation(ToPoint(wall.Inward) * -1f);

            Chill(area, ColdSource.Shutter, GarageLossPerSecond);
            return snowcat;
        }

        /// <summary>玄関ホールに、入ってきた扉と、割れた懐中電灯と、反応しない電気のスイッチを置く。</summary>
        public void PlaceEntrance()
        {
            Transform frontDoor = Object.Instantiate(_parts.FrontDoor, _parent).transform;
            frontDoor.localPosition = ToPoint(EntranceLayout.FrontDoorPoint(_plan)) + Vector3.forward * (WallThickness / 2f);

            Transform flashlight = Object.Instantiate(_parts.Flashlight, _parent).transform;
            flashlight.localPosition = ToPoint(EntranceLayout.FlashlightPoint(_plan));
            flashlight.localRotation = Quaternion.Euler(0f, 205f, 0f);

            Transform lightSwitch = Object.Instantiate(_parts.LightSwitch, _parent).transform;
            lightSwitch.localPosition = ToPoint(EntranceLayout.SwitchPoint(_plan))
                + new Vector3(0f, SwitchHeight, -WallThickness / 2f);
            lightSwitch.localRotation = Quaternion.LookRotation(Vector3.back);
        }

        /// <summary>窓を付け、割れた窓のある部屋と廊下を寒くする。</summary>
        /// <param name="roomLoss">寒い部屋で、1秒に減る体温（%）</param>
        /// <param name="corridorLoss">寒い廊下で、1秒に減る体温（%）</param>
        public void PlaceWindows(FloorWindows windows, float roomLoss, float corridorLoss)
        {
            foreach (PlacedWindow window in windows.Windows)
            {
                Transform placed = Object.Instantiate(_parts.WindowOf(window), _parent).transform;
                placed.localPosition = ToPoint(window.Center * Cell);
                placed.localRotation = Quaternion.LookRotation(ToPoint(window.Inward));
            }
            if (windows.ColdRoom != RoomKind.None) Chill(_plan.Rooms[windows.ColdRoom], ColdSource.Window, roomLoss);
            if (windows.ColdCorridor != null) Chill(windows.ColdCorridor.Value, ColdSource.Window, corridorLoss);
        }

        private void Chill(RectInt area, ColdSource source, float lossPerSecond)
        {
            var cold = new GameObject("ColdAir").AddComponent<ColdAir>();
            cold.transform.SetParent(_parent, false);
            cold.transform.localPosition = ToPoint(area.center * Cell) + Vector3.up * (CeilingHeight / 2f);
            cold.SetUp(source, new Vector3(area.width * Cell, CeilingHeight, area.height * Cell), lossPerSecond);
        }
    }
}
