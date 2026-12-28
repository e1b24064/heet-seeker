using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 雪に埋もれた、赤い屋根の大きな洋館。導入で外から見るだけなので、中は空。
    /// 原点は玄関の真ん中の地面で、前（青い矢印）が正面。左右は、正面から見た向きと逆になる（+xが、見た目の左）。
    /// 1階は石、2階は木の骨組みと漆喰。正面の長さは約54m。
    /// </summary>
    internal sealed class MansionExteriorModel
    {
        private const float BaseHeight = 0.9f;
        private const float StoreyHeight = 3.7f;
        private const float SecondFloor = BaseHeight + StoreyHeight;
        private const float WallTop = SecondFloor + StoreyHeight;
        private const float WindowWidth = 1.25f;
        private const float WindowHeight = 2.05f;
        private const float WindowSpacing = 2.7f;
        private const float Overhang = 0.7f;
        private const int TowerSides = 8;

        private readonly ExteriorMesh _mesh = new ExteriorMesh();
        // つららの長さと間隔。作り直しても同じ形になるように、種を決めておく
        private readonly System.Random _random = new System.Random(1990);

        public static ExteriorMesh Build()
        {
            var model = new MansionExteriorModel();
            model.AddMainHouse();
            model.AddCenter();
            model.AddWing();
            model.AddTower();
            model.AddPorch();
            model.AddChimneys();
            model.AddDrifts();
            return model._mesh;
        }

        // 横に長い本館。棟は左右に通る
        private void AddMainHouse()
        {
            const float Half = 24f;
            const float Back = -14f;
            const float Rise = 9.6f;
            // 正面は、翼棟、真ん中、塔に隠れない所だけを作る
            Storeys(Face(17f, 0f, 6f, 0f), 0f);
            Storeys(Face(-6f, 0f, -19.2f, 0f), 0f);
            Storeys(Face(-Half, 0f, -Half, Back), 0f);
            Storeys(Face(-Half, Back, Half, Back), 0f);
            Storeys(Face(Half, Back, Half, 0f), 0f);

            float ridge = Back / 2f;
            float eave = WallTop - Overhang * Rise / -ridge;
            _mesh.RoofSlope(At(Half, eave, Overhang), At(-Half, eave, Overhang), At(-Half, WallTop + Rise, ridge), At(Half, WallTop + Rise, ridge));
            _mesh.RoofSlope(At(-Half, eave, Back - Overhang), At(Half, eave, Back - Overhang), At(Half, WallTop + Rise, ridge), At(-Half, WallTop + Rise, ridge));
            Gable(Face(Half, Back, Half, 0f), WallTop, Rise);
            Gable(Face(-Half, 0f, -Half, Back), WallTop, Rise);
            Icicles(Face(16.4f, Overhang, 7.2f, Overhang), eave - 0.28f);
            Icicles(Face(-7.2f, Overhang, -18f, Overhang), eave - 0.28f);

            foreach (float x in new[] { 13.7f, 9.5f, -9.5f, -13.7f }) Dormer(x, Rise / -ridge);
        }

        // 玄関のある真ん中。正面に大きな破風を見せる
        private void AddCenter()
        {
            const float Half = 6f;
            const float Front = 3f;
            const float Rise = 11.5f;
            const float Top = WallTop + 1.1f;
            WallFace front = Face(Half, Front, -Half, Front);
            front.Fill(ExteriorSurface.Stone, 0f, SecondFloor);
            front.Fill(ExteriorSurface.Plaster, SecondFloor, Top);
            Frame(front, SecondFloor, Top);
            // 玄関のひさしの上に、3枚続きの大きな窓を置く
            foreach (float at in new[] { 2.1f, 4.75f, 6f, 7.25f, 9.9f }) front.Window(at, SecondFloor + 0.95f, WindowWidth * 0.94f, WindowHeight + 0.4f);
            foreach (float at in new[] { 1.45f, 10.55f }) front.Window(at, BaseHeight + 0.85f, WindowWidth, WindowHeight);
            Storeys(Face(-Half, Front, -Half, 0f), 1.1f);
            Storeys(Face(Half, 0f, Half, Front), 1.1f);

            LongRoof(-Half, Half, -13f, Front, Top, Rise);
            Gable(front, Top, Rise);
            front.Window(6f, Top + 2f, 1.5f, 2.6f);
            front.Slab(ExteriorSurface.Timber, 0f, front.Width, Top - 0.15f, Top + 0.15f, 0.14f);
            front.Brace(1.4f, Top + 0.2f, 4.2f, Top + 4.6f);
            front.Brace(10.6f, Top + 0.2f, 7.8f, Top + 4.6f);

            const float Door = 1.3f;
            const float DoorTop = BaseHeight + 3f;
            _mesh.Quad(ExteriorSurface.Door, front.Point(6f - Door, BaseHeight, 0.07f), front.Point(6f + Door, BaseHeight, 0.07f),
                front.Point(6f + Door, DoorTop, 0.07f), front.Point(6f - Door, DoorTop, 0.07f), Vector2.zero, Vector2.one);
            front.Slab(ExteriorSurface.Timber, 6f - Door - 0.25f, 6f - Door, BaseHeight, DoorTop + 0.25f, 0.18f);
            front.Slab(ExteriorSurface.Timber, 6f + Door, 6f + Door + 0.25f, BaseHeight, DoorTop + 0.25f, 0.18f);
            front.Slab(ExteriorSurface.Timber, 6f - Door, 6f + Door, DoorTop, DoorTop + 0.25f, 0.18f);
        }

        // 見た目の左で、前へ張り出す棟
        private void AddWing()
        {
            const float Near = 17f;
            const float Far = 27f;
            const float Front = 4.5f;
            const float Back = -20f;
            const float Rise = 10f;
            WallFace front = Face(Far, Front, Near, Front);
            Storeys(front, 0f);
            Storeys(Face(Near, Front, Near, 0f), 0f);
            Storeys(Face(Near, -14f, Near, Back), 0f);
            Storeys(Face(Far, Back, Far, Front), 0f);
            Storeys(Face(Near, Back, Far, Back), 0f);
            LongRoof(Near, Far, Back, Front, WallTop, Rise);
            Gable(front, WallTop, Rise);
            Gable(Face(Near, Back, Far, Back), WallTop, Rise);
            front.Slab(ExteriorSurface.Timber, 0f, front.Width, WallTop - 0.15f, WallTop + 0.15f, 0.12f);
            front.Window(3.9f, WallTop + 1.1f, 1.1f, 1.8f);
            front.Window(6.1f, WallTop + 1.1f, 1.1f, 1.8f);
        }

        // 見た目の右の角に立つ、八角の塔
        private void AddTower()
        {
            const float Radius = 4.6f;
            const float Top = WallTop + 3.6f;
            const float Rise = 14f;
            var center = new Vector2(-23.5f, 0.8f);
            Vector3 tip = At(center.x, Top + Rise, center.y);

            for (int side = 0; side < TowerSides; side++)
            {
                Vector2 left = TowerCorner(center, side, Radius);
                Vector2 right = TowerCorner(center, side - 1, Radius);
                var face = new WallFace(_mesh, left, right);
                float middle = face.Width / 2f;
                face.Fill(ExteriorSurface.Stone, 0f, SecondFloor);
                face.Fill(ExteriorSurface.Plaster, SecondFloor, Top);
                foreach (float beam in new[] { SecondFloor, WallTop, Top - 0.15f })
                    face.Slab(ExteriorSurface.Timber, 0f, face.Width, beam - 0.15f, beam + 0.15f, 0.12f);
                face.Slab(ExteriorSurface.Timber, 0f, 0.16f, SecondFloor, Top, 0.09f);
                face.Slab(ExteriorSurface.Timber, face.Width - 0.16f, face.Width, SecondFloor, Top, 0.09f);
                foreach (float floor in new[] { BaseHeight, SecondFloor, WallTop }) face.Window(middle, floor + 0.8f, WindowWidth, WindowHeight);

                Vector2 outerLeft = TowerCorner(center, side, Radius + 0.9f);
                Vector2 outerRight = TowerCorner(center, side - 1, Radius + 0.9f);
                float eave = Top - 0.6f;
                Vector3 a = At(outerLeft.x, eave, outerLeft.y);
                Vector3 b = At(outerRight.x, eave, outerRight.y);
                _mesh.Triangle(ExteriorSurface.Roof, a, b, tip, 1f, 1f);
                // 軒の裏
                _mesh.Quad(ExteriorSurface.Timber, face.Point(0f, eave), face.Point(face.Width, eave), b, a);
                _mesh.Quad(ExteriorSurface.Timber, At(outerRight.x, eave, outerRight.y), At(outerLeft.x, eave, outerLeft.y), face.Point(0f, eave), face.Point(face.Width, eave));
                Icicles(new WallFace(_mesh, outerLeft, outerRight), eave);
            }
            _mesh.Box(ExteriorSurface.Timber, tip + new Vector3(-0.07f, -0.4f, -0.07f), tip + new Vector3(0.07f, 1.5f, 0.07f));
        }

        private static Vector2 TowerCorner(Vector2 center, int side, float radius)
        {
            // 正面に、角ではなく面を向ける
            float angle = (side + 0.5f) * Mathf.PI * 2f / TowerSides;
            return center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }

        // 玄関の前の、柱のあるひさし。上はベランダになっている
        private void AddPorch()
        {
            const float Half = 4f;
            const float Wall = 3f;
            const float Front = 6.6f;
            const float Under = BaseHeight + 3.45f;
            const float Top = Under + 0.4f;
            _mesh.Box(ExteriorSurface.Stone, At(-Half, 0f, Wall), At(Half, BaseHeight, Front));
            const int Steps = 5;
            for (int i = 1; i < Steps; i++)
            {
                float height = BaseHeight * (Steps - i) / Steps;
                float depth = Front + i * 0.36f;
                _mesh.Box(ExteriorSurface.Stone, At(-2.2f, 0f, depth - 0.36f), At(2.2f, height, depth));
                // 踏まれていない段に、雪が残っている
                _mesh.Box(ExteriorSurface.Snow, At(-2.2f, height, depth - 0.36f), At(2.2f, height + 0.05f, depth - 0.03f));
            }
            foreach (float side in new[] { -1f, 1f })
            {
                _mesh.Box(ExteriorSurface.Stone, At(side * 2.55f - 0.35f, 0f, Front), At(side * 2.55f + 0.35f, BaseHeight + 0.35f, Front + 1.7f));
                _mesh.Box(ExteriorSurface.Snow, At(side * 2.55f - 0.32f, BaseHeight + 0.35f, Front + 0.05f), At(side * 2.55f + 0.32f, BaseHeight + 0.5f, Front + 1.66f));
                foreach (float x in new[] { 2.55f, 3.65f })
                {
                    _mesh.Box(ExteriorSurface.Stone, At(side * x - 0.28f, BaseHeight, Front - 0.65f), At(side * x + 0.28f, BaseHeight + 0.8f, Front - 0.09f));
                    _mesh.Box(ExteriorSurface.Timber, At(side * x - 0.17f, BaseHeight + 0.8f, Front - 0.54f), At(side * x + 0.17f, Under, Front - 0.2f));
                }
            }
            _mesh.Box(ExteriorSurface.Timber, At(-Half - 0.2f, Under, Wall), At(Half + 0.2f, Top, Front + 0.2f), hasBottom: true);
            _mesh.Box(ExteriorSurface.Snow, At(-Half - 0.12f, Top, Wall), At(Half + 0.12f, Top + 0.22f, Front + 0.14f));
            Icicles(Face(Half + 0.2f, Front + 0.2f, -Half - 0.2f, Front + 0.2f), Under);

            const float RailX = Half - 0.06f;
            const float RailZ = Front - 0.06f;
            Rail(At(-RailX, Top, RailZ), At(RailX, Top, RailZ));
            Rail(At(RailX, Top, Wall), At(RailX, Top, RailZ));
            Rail(At(-RailX, Top, Wall), At(-RailX, Top, RailZ));
        }

        // ベランダの手すり
        private void Rail(Vector3 from, Vector3 to)
        {
            Vector3 thick = new Vector3(0.06f, 0f, 0.06f);
            _mesh.Box(ExteriorSurface.Timber, from - thick + Vector3.up * 0.95f, to + thick + Vector3.up * 1.07f, hasBottom: true);
            _mesh.Box(ExteriorSurface.Snow, from - thick + Vector3.up * 1.07f, to + thick + Vector3.up * 1.15f);
            Vector3 half = thick * 0.75f;
            int count = Mathf.RoundToInt((to - from).magnitude / 0.4f);
            for (int i = 0; i <= count; i++)
            {
                Vector3 foot = from + (to - from) * (i / (float)count);
                _mesh.Box(ExteriorSurface.Timber, foot - half, foot + half + Vector3.up * 0.95f);
            }
        }

        private void AddChimneys()
        {
            // 場所（x、z）と、てっぺんの高さ
            foreach (Vector3 chimney in new[] { new Vector3(11.6f, 20.4f, -6.2f), new Vector3(-11.6f, 20.4f, -6.2f), new Vector3(3.6f, 21.8f, -7f), new Vector3(25f, 18.4f, -7f), new Vector3(-17f, 20.4f, -9f) })
            {
                _mesh.Box(ExteriorSurface.Stone, ChimneyCorner(chimney, -1f, WallTop, 0f), ChimneyCorner(chimney, 1f, chimney.y, 0f));
                _mesh.Box(ExteriorSurface.Stone, ChimneyCorner(chimney, -1f, chimney.y - 0.55f, 0.14f), ChimneyCorner(chimney, 1f, chimney.y - 0.2f, 0.14f), hasBottom: true);
                _mesh.Box(ExteriorSurface.Snow, ChimneyCorner(chimney, -1f, chimney.y, 0.05f), ChimneyCorner(chimney, 1f, chimney.y + 0.28f, 0.05f), hasBottom: true);
            }
        }

        /// <param name="sign">-1が小さい方の角、1が大きい方の角</param>
        private static Vector3 ChimneyCorner(Vector3 chimney, float sign, float height, float grow) =>
            At(chimney.x + sign * (0.85f + grow), height, chimney.z + sign * (0.6f + grow));

        // 風で壁に吹き寄せられた雪。地面となじませる
        private void AddDrifts()
        {
            Drift(Face(17f, 0f, 6f, 0f), 1.5f, 2.6f);
            Drift(Face(-6f, 0f, -19f, 0f), 1.3f, 2.4f);
            Drift(Face(27f, 4.5f, 17f, 4.5f), 1.4f, 2.8f);
            Drift(Face(17f, 4.5f, 17f, 0f), 1.5f, 2f);
            Drift(Face(6f, 3f, 4f, 3f), 1.2f, 2f);
            Drift(Face(-4f, 3f, -6f, 3f), 1.2f, 2f);
            Drift(Face(-19.2f, 5.1f, -27.8f, 5.1f), 1.1f, 2.6f);
            Drift(Face(27f, -20f, 27f, 4.5f), 1.7f, 3f);
        }

        private void Drift(WallFace face, float height, float reach)
        {
            int count = Mathf.Max(2, Mathf.RoundToInt(face.Width / 1.4f));
            // 端は低くして、中の空洞が見えないようにする
            float last = 0.04f;
            for (int i = 0; i < count; i++)
            {
                float from = face.Width * i / count;
                float to = face.Width * (i + 1) / count;
                float next = i == count - 1 ? 0.04f : height * NextRange(0.45f, 1.05f);
                _mesh.Quad(ExteriorSurface.Snow, face.Point(from, 0.35f * last, reach * 0.4f), face.Point(to, 0.35f * next, reach * 0.4f),
                    face.Point(to, next, 0f), face.Point(from, last, 0f));
                _mesh.Quad(ExteriorSurface.Snow, face.Point(from, -0.05f, reach), face.Point(to, -0.05f, reach),
                    face.Point(to, 0.35f * next, reach * 0.4f), face.Point(from, 0.35f * last, reach * 0.4f));
                last = next;
            }
        }

        // 1階は石、2階は木の骨組み。窓は等しい間隔で並べる
        /// <param name="extra">2階の壁を、軒まで余分に伸ばす高さ</param>
        private void Storeys(WallFace face, float extra)
        {
            face.Fill(ExteriorSurface.Stone, 0f, SecondFloor);
            face.Fill(ExteriorSurface.Plaster, SecondFloor, WallTop + extra);
            Frame(face, SecondFloor, WallTop + extra);

            int count = Mathf.FloorToInt(face.Width / WindowSpacing);
            float start = (face.Width - (count - 1) * WindowSpacing) / 2f;
            for (int i = 0; i < count; i++)
            {
                float center = start + i * WindowSpacing;
                face.Window(center, BaseHeight + 0.85f, WindowWidth, WindowHeight);
                face.Window(center, SecondFloor + 0.85f, WindowWidth, WindowHeight);
            }
        }

        // 木の骨組み。柱は、窓と窓の間に来る
        private static void Frame(WallFace face, float bottom, float top)
        {
            face.Slab(ExteriorSurface.Timber, 0f, face.Width, bottom - 0.2f, bottom + 0.16f, 0.16f);
            face.Slab(ExteriorSurface.Timber, 0f, face.Width, top - 0.3f, top, 0.1f);

            int count = Mathf.FloorToInt(face.Width / WindowSpacing);
            float start = (face.Width - count * WindowSpacing) / 2f;
            for (int i = 0; i <= count; i++)
            {
                float at = Mathf.Clamp(start + i * WindowSpacing, 0.12f, face.Width - 0.12f);
                face.Slab(ExteriorSurface.Timber, at - 0.12f, at + 0.12f, bottom + 0.16f, top - 0.3f, 0.08f);
            }
        }

        // 棟が前後に通る屋根
        private void LongRoof(float left, float right, float back, float front, float top, float rise)
        {
            float middle = (left + right) / 2f;
            float eave = top - Overhang * rise / (right - middle);
            float near = front + Overhang;
            float far = back - Overhang;
            _mesh.RoofSlope(At(right + Overhang, eave, far), At(right + Overhang, eave, near), At(middle, top + rise, near), At(middle, top + rise, far));
            _mesh.RoofSlope(At(left - Overhang, eave, near), At(left - Overhang, eave, far), At(middle, top + rise, far), At(middle, top + rise, near));
        }

        private void Gable(WallFace face, float bottom, float rise) =>
            _mesh.Triangle(ExteriorSurface.Plaster, face.Point(0f, bottom), face.Point(face.Width, bottom),
                face.Point(face.Width / 2f, bottom + rise), face.Width / 2f, rise / 2f);

        // 本館の屋根から突き出た小窓
        private void Dormer(float x, float slope)
        {
            const float Half = 1.15f;
            const float Front = -0.9f;
            const float Back = -5f;
            const float Rise = 1.9f;
            float bottom = WallTop - Front * slope - 0.2f;
            float top = bottom + 2.15f;
            WallFace front = Face(x + Half, Front, x - Half, Front);
            front.Fill(ExteriorSurface.Plaster, bottom, top);
            Face(x - Half, Front, x - Half, Back).Fill(ExteriorSurface.Plaster, bottom, top);
            Face(x + Half, Back, x + Half, Front).Fill(ExteriorSurface.Plaster, bottom, top);
            front.Slab(ExteriorSurface.Timber, 0f, 0.16f, bottom, top, 0.08f);
            front.Slab(ExteriorSurface.Timber, front.Width - 0.16f, front.Width, bottom, top, 0.08f);
            front.Window(Half, bottom + 0.4f, 1.15f, 1.55f);
            Gable(front, top, Rise);

            const float Edge = 0.3f;
            float eave = top - Edge * Rise / Half;
            _mesh.RoofSlope(At(x + Half + Edge, eave, Back), At(x + Half + Edge, eave, Front + Edge), At(x, top + Rise, Front + Edge), At(x, top + Rise, Back));
            _mesh.RoofSlope(At(x - Half - Edge, eave, Front + Edge), At(x - Half - Edge, eave, Back), At(x, top + Rise, Back), At(x, top + Rise, Front + Edge));
        }

        private void Icicles(WallFace edge, float height)
        {
            for (float at = NextRange(0.1f, 0.5f); at < edge.Width - 0.1f; at += NextRange(0.18f, 0.75f))
            {
                float length = Mathf.Lerp(0.15f, 0.85f, NextRange(0f, 1f) * NextRange(0f, 1f));
                float half = 0.025f + length * 0.04f;
                Vector3 tip = edge.Point(at, height - length, -half);
                Vector3 a = edge.Point(at - half, height + 0.02f, 0f), b = edge.Point(at + half, height + 0.02f, 0f), c = edge.Point(at, height + 0.02f, -half * 2f);
                // 頂点が下を向くので、左右を入れ替えて外へ向ける
                _mesh.Triangle(ExteriorSurface.Ice, b, a, tip, 0.2f, 0.5f);
                _mesh.Triangle(ExteriorSurface.Ice, a, c, tip, 0.2f, 0.5f);
                _mesh.Triangle(ExteriorSurface.Ice, c, b, tip, 0.2f, 0.5f);
            }
        }

        private float NextRange(float min, float max) => Mathf.Lerp(min, max, (float)_random.NextDouble());

        private WallFace Face(float leftX, float leftZ, float rightX, float rightZ) =>
            new WallFace(_mesh, new Vector2(leftX, leftZ), new Vector2(rightX, rightZ));

        private static Vector3 At(float x, float y, float z) => new Vector3(x, y, z);
    }
}
