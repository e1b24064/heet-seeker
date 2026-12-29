using System;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>1階から2階へ上る階段の、目に見える形。真ん中に絨毯を敷き、両側の壁に手すりを付ける。</summary>
    internal sealed class StairsModel
    {
        private const float Cell = RoomCatalog.CellSize;
        private const float WallDepth = 0.05f;
        // 踏み板は、下の段より少し前へ出る
        private const float Nosing = 0.03f;
        private const float BoardThickness = 0.045f;
        private const float CarpetWidth = 0.9f;
        private const float PictureWidth = 2f;
        // 絨毯の絵の、まっすぐな所。長さ0.9mで1枚
        private static readonly Rect Carpet = new Rect(0f, 0.5f, 0.5f, 0.5f);

        private readonly SurfaceMesh _wood;
        private readonly SurfaceMesh _trim;
        private readonly SurfaceMesh _carpet;
        private readonly float _left, _right, _front, _depth, _height;

        private StairsModel(Func<InteriorSurface, SurfaceMesh> on, RectInt area)
        {
            _wood = on(InteriorSurface.WoodFloor);
            _trim = on(InteriorSurface.Trim);
            _carpet = on(InteriorSurface.Carpet);
            StairsShape shape = StairsShape.Of(area);
            _left = shape.Left + WallDepth;
            _right = shape.Right - WallDepth;
            _front = shape.Front;
            _depth = shape.StepDepth;
            _height = shape.StepHeight;
        }

        /// <param name="on">素材を渡すと、その面をためる所を返す</param>
        public static void Add(Func<InteriorSurface, SurfaceMesh> on, RectInt area)
        {
            var model = new StairsModel(on, area);
            for (int i = 0; i < StairsShape.StepCount; i++) model.AddStep(i);
            model.AddSkirts();
            model.AddRails();
        }

        private void AddStep(int index)
        {
            float bottom = index * _height, top = bottom + _height, face = _front + index * _depth, edge = face - Nosing;
            float middle = (_left + _right) / 2f, carpetLeft = middle - CarpetWidth / 2f, carpetRight = middle + CarpetWidth / 2f;
            float back = face + _depth;
            foreach (Vector2 side in new[] { new Vector2(_left, carpetLeft), new Vector2(carpetRight, _right) })
            {
                AddRiser(_trim, side.x, side.y, bottom, top - BoardThickness, face, index);
                AddRiser(_trim, side.x, side.y, top - BoardThickness, top, edge, index);
                AddTread(_wood, side.x, side.y, top, edge, back);
            }
            AddUnderside(edge, face, top - BoardThickness);

            // 絨毯は、段の角に沿って折れる。絵の柄は2段で1回りする
            float start = Carpet.yMin + (index % 2) * 0.2f, rise = _height / CarpetWidth * Carpet.height, run = (back - edge) / CarpetWidth * Carpet.height;
            AddCarpet(new Vector3(carpetLeft, bottom, face), Vector3.up * (_height - BoardThickness), start, rise);
            AddCarpet(new Vector3(carpetLeft, top - BoardThickness, edge), Vector3.up * BoardThickness, start + rise * 0.8f, rise * 0.2f);
            AddCarpet(new Vector3(carpetLeft, top, edge), Vector3.forward * (back - edge), start + 0.12f, run);
        }

        private void AddCarpet(Vector3 corner, Vector3 up, float from, float length) =>
            _carpet.Add(corner, Vector3.right * CarpetWidth, up, new Rect(Carpet.x, from, Carpet.width, length));

        private static void AddRiser(SurfaceMesh mesh, float left, float right, float bottom, float top, float z, int index) =>
            mesh.Add(new Vector3(left, bottom, z), Vector3.right * (right - left), Vector3.up * (top - bottom),
                new Rect(left / PictureWidth + index * 0.37f, index * 0.31f, (right - left) / PictureWidth, (top - bottom) * 2f));

        private static void AddTread(SurfaceMesh mesh, float left, float right, float height, float edge, float back) =>
            mesh.Add(new Vector3(left, height, edge), Vector3.right * (right - left), Vector3.forward * (back - edge),
                new Rect(left / PictureWidth, edge / PictureWidth, (right - left) / PictureWidth, (back - edge) / PictureWidth));

        // 踏み板の、前へ出た所の裏
        private void AddUnderside(float edge, float face, float height) =>
            _trim.Add(new Vector3(_left, height, face), Vector3.right * (_right - _left), Vector3.back * (face - edge), new Rect(0f, 0f, (_right - _left) / PictureWidth, 0.1f));

        // ---- 壁に沿った板と、手すり。どちらも、段の角をつないだ線に平行に上る ----

        private Vector3 Slope => new Vector3(0f, _height, _depth) * StairsShape.StepCount;

        private void AddSkirts()
        {
            const float Thickness = 0.025f, Above = 0.2f, Below = 0.3f;
            foreach (int side in new[] { 1, -1 })
            {
                Vector3 start = new Vector3(side > 0 ? _right : _left, 0f, _front - _depth);
                AddRail(start, side, Thickness, -Below, Above);
            }
        }

        private void AddRails()
        {
            const float Out = 0.07f, Size = 0.055f, Height = 0.92f;
            foreach (int side in new[] { 1, -1 })
            {
                Vector3 start = new Vector3((side > 0 ? _right : _left) - side * Out, Height, _front - _depth);
                AddRail(start, side, Size, -Size / 2f, Size / 2f);
                // 壁とつなぐ金具
                for (int i = 0; i <= 4; i++)
                {
                    Vector3 place = start + Slope * (0.06f + i * 0.22f) + Vector3.down * (Size / 2f);
                    AddRail(new Vector3(side > 0 ? _right : _left, place.y, place.z), side, Out + Size / 2f, -0.04f, 0f, new Vector3(0f, 0f, 0.035f));
                }
            }
        }

        private void AddRail(Vector3 start, int side, float thickness, float bottom, float top) => AddRail(start, side, thickness, bottom, top, Slope);

        /// <param name="start">壁の側の、線の始まり</param>
        /// <param name="side">右の壁なら1、左の壁なら-1。厚みは、部屋の内側へ付く</param>
        private void AddRail(Vector3 start, int side, float thickness, float bottom, float top, Vector3 along)
        {
            float length = along.magnitude;
            Vector3 low = start + Vector3.up * bottom, high = Vector3.up * (top - bottom), inward = Vector3.left * (side * thickness);
            var face = new Rect(0f, 0f, length / PictureWidth, Mathf.Max((top - bottom) * 2f, 0.1f));
            var narrow = new Rect(0f, 0.3f, length / PictureWidth, 0.12f);
            foreach (Vector3 depth in new[] { inward, Vector3.zero })
            {
                // 内側の面は内側から、壁の側の面は壁から見る
                bool isForward = depth == Vector3.zero ? side < 0 : side > 0;
                Vector3 corner = low + depth;
                _trim.Add(isForward ? corner + along : corner, isForward ? -along : along, high, face);
            }
            Vector3 left = side > 0 ? inward : Vector3.zero, across = Vector3.right * thickness;
            // 上の面、下の面、手前の端、奥の端
            AddAlong(low + high + left, along, across, narrow, isUp: true);
            AddAlong(low + left, along, across, narrow, isUp: false);
            _trim.Add(low + left, across, high, new Rect(0f, 0f, 0.05f, 0.2f));
            _trim.Add(low + left + along + across, -across, high, new Rect(0f, 0f, 0.05f, 0.2f));
        }

        private void AddAlong(Vector3 corner, Vector3 along, Vector3 across, Rect picture, bool isUp)
        {
            // 木目が長い方へ通るように、長い辺を絵の横に合わせる
            if (isUp) _trim.Add(corner + along, -along, across, picture);
            else _trim.Add(corner, along, across, picture);
        }
    }
}
