using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 館の横に付いたガレージの外側。中は、ゲーム中のガレージと同じ内装を置く。原点は入口の真ん中の地面で、前（青い矢印）が外。
    /// 奥の壁が、館の正面の壁にぴったり付く。
    /// </summary>
    internal sealed class EndingGarageModel
    {
        /// <summary>入口から、館の壁までの長さ。</summary>
        public const float Depth = 10.2f;
        public const float DoorHalf = 1.5f;
        public const float DoorHeight = 2.5f;
        /// <summary>内装の原点になる、シャッターの付いた壁の中心の、入口からの距離。</summary>
        public const float RoomZ = -0.25f;

        private const float Outer = 4f;
        private const float WallTop = 3.3f;
        private const float Thickness = 0.3f;
        private const float Rise = 2.1f;

        private readonly ExteriorMesh _mesh = new ExteriorMesh();

        public static ExteriorMesh Build()
        {
            var model = new EndingGarageModel();
            model.AddOutside();
            model.AddDoorway();
            model.AddRoof();
            model.AddSnow();
            return model._mesh;
        }

        private void AddOutside()
        {
            WallFace front = Face(Outer, 0f, -Outer, 0f);
            Panel(front, ExteriorSurface.Stone, 0f, Outer - DoorHalf, 0f, WallTop);
            Panel(front, ExteriorSurface.Stone, Outer + DoorHalf, Outer * 2f, 0f, WallTop);
            Panel(front, ExteriorSurface.Stone, Outer - DoorHalf, Outer + DoorHalf, DoorHeight, WallTop);
            // 入口の太い枠
            front.Slab(ExteriorSurface.Timber, Outer - DoorHalf - 0.3f, Outer - DoorHalf, 0f, DoorHeight + 0.35f, 0.14f);
            front.Slab(ExteriorSurface.Timber, Outer + DoorHalf, Outer + DoorHalf + 0.3f, 0f, DoorHeight + 0.35f, 0.14f);
            front.Slab(ExteriorSurface.Timber, Outer - DoorHalf, Outer + DoorHalf, DoorHeight, DoorHeight + 0.35f, 0.14f);
            Face(-Outer, 0f, -Outer, -Depth).Fill(ExteriorSurface.Stone, 0f, WallTop);
            Face(Outer, -Depth, Outer, 0f).Fill(ExteriorSurface.Stone, 0f, WallTop);
            _mesh.Triangle(ExteriorSurface.Plaster, front.Point(0f, WallTop), front.Point(front.Width, WallTop), front.Point(Outer, WallTop + Rise), 4f, 1f);
            front.Slab(ExteriorSurface.Timber, 0f, front.Width, WallTop - 0.12f, WallTop + 0.12f, 0.12f);
            front.Slab(ExteriorSurface.Timber, Outer - 0.12f, Outer + 0.12f, WallTop + 0.12f, WallTop + Rise - 0.2f, 0.08f);
        }

        // 入口の、壁の厚みの所
        private void AddDoorway()
        {
            const float Near = -Thickness;
            Face(-DoorHalf, Near, -DoorHalf, 0f).Fill(ExteriorSurface.Stone, 0f, DoorHeight);
            Face(DoorHalf, 0f, DoorHalf, Near).Fill(ExteriorSurface.Stone, 0f, DoorHeight);
            _mesh.Quad(ExteriorSurface.Stone, P(-DoorHalf, DoorHeight, Near), P(DoorHalf, DoorHeight, Near), P(DoorHalf, DoorHeight, 0f), P(-DoorHalf, DoorHeight, 0f));
            _mesh.Quad(ExteriorSurface.Stone, P(-DoorHalf, 0f, Near), P(DoorHalf, 0f, Near), P(DoorHalf, 0f, 0f), P(-DoorHalf, 0f, 0f));
        }

        private void AddRoof()
        {
            const float Edge = 0.45f;
            float eave = WallTop - Edge * Rise / Outer;
            _mesh.RoofSlope(P(Outer + Edge, eave, -Depth), P(Outer + Edge, eave, Edge), P(0f, WallTop + Rise, Edge), P(0f, WallTop + Rise, -Depth));
            _mesh.RoofSlope(P(-Outer - Edge, eave, Edge), P(-Outer - Edge, eave, -Depth), P(0f, WallTop + Rise, -Depth), P(0f, WallTop + Rise, Edge));
        }

        // 入口の両脇と、横の壁に吹き寄せられた雪
        private void AddSnow()
        {
            foreach (int side in new[] { -1, 1 })
            {
                float near = side * (DoorHalf + 0.35f), far = side * (Outer + 1.8f);
                Vector3 wallNear = P(near, 0.1f, 0.14f), wallFar = P(side * Outer, 1.15f, 0.1f), footNear = P(near, 0f, 0.9f), footFar = P(side * Outer, 0f, 2.6f);
                Vector3 back = P(side * Outer, 1.35f, -Depth), away = P(far, -0.05f, -Depth), corner = P(far, -0.05f, 0.6f);
                if (side < 0) Slope(footFar, footNear, wallNear, wallFar);
                else Slope(footNear, footFar, wallFar, wallNear);
                if (side < 0) Slope(away, corner, wallFar, back);
                else Slope(corner, away, back, wallFar);
                if (side < 0) _mesh.Triangle(ExteriorSurface.Snow, corner, footFar, wallFar, 1f, 1f);
                else _mesh.Triangle(ExteriorSurface.Snow, footFar, corner, wallFar, 1f, 1f);
            }
        }

        private void Slope(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => _mesh.Quad(ExteriorSurface.Snow, b, a, d, c);

        private void Panel(WallFace face, ExteriorSurface surface, float from, float to, float bottom, float top) =>
            _mesh.Quad(surface, face.Point(from, bottom), face.Point(to, bottom), face.Point(to, top), face.Point(from, top),
                new Vector2(from, bottom) / 2f, new Vector2(to, top) / 2f);

        private WallFace Face(float leftX, float leftZ, float rightX, float rightZ) =>
            new WallFace(_mesh, new Vector2(leftX, leftZ), new Vector2(rightX, rightZ));

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);
    }
}
