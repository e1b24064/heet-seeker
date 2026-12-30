using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>家具を置く前の部屋。置いてよい範囲と、空けておく所を持つ。単位はm。</summary>
    public sealed class RoomSpace
    {
        private const float WallGap = 0.07f;
        private const float DoorClearWidth = 1.3f;
        private const float DoorClearDepth = 1.4f;
        private const float FireplaceClearWidth = 2.4f;
        private const float FireplaceClearDepth = 2.2f;
        private const float StartClearWidth = 1.5f;
        // 床に落ちている懐中電灯の先まで空けて、入った時に見えるようにする
        private const float StartClearDepth = 4.3f;
        private const float FrontDoorClearDepth = 1f;
        private const float SwitchClearWidth = 0.6f;
        private const float SwitchClearDepth = 0.7f;
        // ガレージは、除雪車とその周りを逃げ回る場所を空ける
        private const float GarageWallSide = 0.8f;
        private const float ShutterClearWidth = 3.5f;
        private const float ShutterClearDepth = 1.2f;

        // 割れた窓の前は、吹き込んだ雪が積もる
        private const float BrokenWindowDepth = 0.9f;
        private const float WindowDepth = 0.5f;

        private readonly List<Rect> _clearAreas = new List<Rect>();
        private readonly List<Rect> _windowAreas = new List<Rect>();
        private readonly List<Rect> _openDoors = new List<Rect>();
        private readonly List<Vector2> _entries = new List<Vector2>();

        public RoomKind Room { get; }

        /// <summary>壁の内側の範囲。</summary>
        public Rect Bounds { get; }

        /// <summary>何も置いてはいけない範囲。</summary>
        public IReadOnlyList<Rect> ClearAreas => _clearAreas;

        /// <summary>窓の前。低い物だけを置ける。</summary>
        public IReadOnlyList<Rect> WindowAreas => _windowAreas;

        /// <summary>この部屋の中へ開いた扉の板。開けたままでも、部屋の中を行き来できなければならない。</summary>
        public IReadOnlyList<Rect> OpenDoors => _openDoors;

        /// <summary>互いに歩いて行き来できなければならない場所。扉の内側、暖炉の前、始まりの場所。</summary>
        public IReadOnlyList<Vector2> Entries => _entries;

        /// <summary>暖炉を向く角度（度）。暖炉がなければnull。</summary>
        public float? FireplaceAngle { get; }

        public RoomSpace(FloorPlan floor, RoomKind room, IEnumerable<PlacedWindow> windows)
        {
            Room = room;
            RectInt cells = floor.Rooms[room];
            float cell = RoomCatalog.CellSize;
            Bounds = Rect.MinMaxRect(cells.xMin * cell + WallGap, cells.yMin * cell + WallGap,
                cells.xMax * cell - WallGap, cells.yMax * cell - WallGap);

            foreach (Doorway door in floor.Doors.Where(door => door.Touches(room))) KeepDoorClear(door);
            foreach (DoorSwing swing in floor.Swings.Where(swing => swing.Into == room))
            {
                _openDoors.Add(swing.OpenLeaf);
                _clearAreas.Add(swing.OpenLeaf);
                _clearAreas.Add(swing.Swept);
            }
            foreach (PlacedWindow window in windows.Where(window => window.Space == room))
            {
                if (window.IsBroken) _clearAreas.Add(InFrontOf(window.Center * cell, window.Inward, cell, BrokenWindowDepth));
                else _windowAreas.Add(InFrontOf(window.Center * cell, window.Inward, cell, WindowDepth));
            }

            if (RoomCatalog.HasFireplace(room))
            {
                OuterWall wall = OuterWall.Find(floor, room);
                KeepClear(wall.Center * cell, wall.Inward, FireplaceClearWidth, FireplaceClearDepth, FireplaceClearDepth / 2f);
                FireplaceAngle = wall.IsOnLeft ? 270f : 90f;
            }

            if (room == RoomKind.EntranceHall)
            {
                Vector2 frontDoor = EntranceLayout.FrontDoorPoint(floor);
                _clearAreas.Add(InFrontOf(frontDoor, Vector2.up, EntranceLayout.FrontDoorHalfWidth * 2f, FrontDoorClearDepth));
                KeepClear(frontDoor, Vector2.up, StartClearWidth, StartClearDepth, cell / 2f);
                _clearAreas.Add(InFrontOf(EntranceLayout.SwitchPoint(floor), Vector2.down, SwitchClearWidth, SwitchClearDepth));
            }

            if (room == RoomKind.Garage)
            {
                _clearAreas.Add(Rect.MinMaxRect(Bounds.xMin + GarageWallSide, Bounds.yMin + GarageWallSide,
                    Bounds.xMax - GarageWallSide, Bounds.yMax - GarageWallSide));

                OuterWall shutter = OuterWall.Find(floor, room);
                KeepClear(shutter.Center * cell, shutter.Inward, ShutterClearWidth, ShutterClearDepth, ShutterClearDepth / 2f);
            }
        }

        private void KeepDoorClear(Doorway door)
        {
            KeepClear(DoorSwing.CenterOf(door), DoorSwing.InwardOf(door, Room), DoorClearWidth, DoorClearDepth, DoorClearDepth / 2f);
        }

        /// <param name="wallPoint">壁の上の、真ん中の場所</param>
        /// <param name="inward">部屋の内側の向き</param>
        /// <param name="entryDepth">行き来を確かめる場所の、壁からの距離</param>
        private void KeepClear(Vector2 wallPoint, Vector2 inward, float width, float depth, float entryDepth)
        {
            _clearAreas.Add(InFrontOf(wallPoint, inward, width, depth));
            _entries.Add(wallPoint + inward * entryDepth);
        }

        // 壁から部屋の内側へ、奥行きの分だけ伸びる範囲
        private static Rect InFrontOf(Vector2 wallPoint, Vector2 inward, float width, float depth)
        {
            Vector2 center = wallPoint + inward * (depth / 2f);
            Vector2 size = Mathf.Abs(inward.x) > 0.5f ? new Vector2(depth, width) : new Vector2(width, depth);
            return new Rect(center.x - size.x / 2f, center.y - size.y / 2f, size.x, size.y);
        }
    }
}
