using System.Collections.Generic;
using HeatSeeker.Intro;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 館の前の雪の地面、車の通り道、まわりの林。原点は玄関の真ん中の地面で、zが正面。
    /// </summary>
    internal sealed class ArrivalModel
    {
        /// <summary>車が来る道と、去る道。止まる所で、助手席が館の方を向く。</summary>
        public static readonly Vector3[] Approach =
        {
            new Vector3(-34f, 0f, 78f), new Vector3(-31f, 0f, 44f), new Vector3(-17f, 0f, 20f), new Vector3(0f, 0f, 20f),
        };
        public static readonly Vector3[] Departure =
        {
            new Vector3(0f, 0f, 20f), new Vector3(15f, 0f, 20f), new Vector3(29f, 0f, 40f), new Vector3(34f, 0f, 80f),
        };

        private const float Cell = 3f;
        private const int PathSteps = 26;

        private readonly List<Vector3> _road = new List<Vector3>();
        private readonly System.Random _random = new System.Random(1931);
        private bool _hasGarage;

        public ExteriorMesh Ground { get; } = new ExteriorMesh();
        public ExteriorMesh Tracks { get; } = new ExteriorMesh();
        public ExteriorMesh Trees { get; } = new ExteriorMesh();

        /// <param name="driveway">ガレージから出ていく道。エンディングの時だけ渡す。その通り道を平らにして、ガレージの床の下は低くする</param>
        public static ArrivalModel Build(IEnumerable<Vector3> driveway = null)
        {
            var model = new ArrivalModel();
            if (driveway != null)
            {
                model._road.AddRange(driveway);
                model._hasGarage = true;
            }
            model.AddTracks(Approach);
            model.AddTracks(Departure);
            model.AddGround();
            model.AddTrees();
            return model;
        }

        private void AddTracks(Vector3[] path)
        {
            const float Half = 1.75f;
            const float Lift = 0.03f;
            float length = 0f;
            for (int i = 0; i < PathSteps; i++)
            {
                Vector3 near = CurvePath.PointAt(path, i / (float)PathSteps);
                Vector3 far = CurvePath.PointAt(path, (i + 1) / (float)PathSteps);
                Vector3 nearSide = Side(CurvePath.DirectionAt(path, i / (float)PathSteps)) * Half;
                Vector3 farSide = Side(CurvePath.DirectionAt(path, (i + 1) / (float)PathSteps)) * Half;
                Vector3 up = Vector3.up * Lift;
                _road.Add(near);
                _road.Add(far);
                // 道の絵の、わだちのある真ん中だけを使う。縦は8mでくり返すので、はみ出さないように畳む
                float step = (far - near).magnitude / 8f * 0.5f;
                float start = length % 0.4f;
                length += step;
                Tracks.Quad(ExteriorSurface.Snow, near - nearSide + up, near + nearSide + up, far + farSide + up, far - farSide + up,
                    new Vector2(0.125f, 0.5f + start), new Vector2(0.36f, 0.5f + Mathf.Min(start + step, 0.5f)));
            }
        }

        // 進む向きの右
        private static Vector3 Side(Vector3 direction) => new Vector3(direction.z, 0f, -direction.x).normalized;

        private void AddGround()
        {
            for (float x = -72f; x < 72f; x += Cell)
            {
                for (float z = -33f; z < 90f; z += Cell)
                {
                    Vector3 a = OnGround(x, z), b = OnGround(x + Cell, z), c = OnGround(x + Cell, z + Cell), d = OnGround(x, z + Cell);
                    Ground.Quad(ExteriorSurface.Snow, a, b, c, d, new Vector2(x, z) / 3f, new Vector2(x + Cell, z + Cell) / 3f);
                }
            }
        }

        private Vector3 OnGround(float x, float z) => new Vector3(x, HeightAt(x, z), z);

        // 道と館の前は平らで、離れるほど盛り上がる
        private float HeightAt(float x, float z)
        {
            Vector3 garage = EndingShots.Garage;
            // 床と同じ高さだと、ちらつく
            if (_hasGarage && Mathf.Abs(x - garage.x) < 3.6f && z < garage.z - 0.4f && z > 0f) return -0.3f;

            float away = DistanceToOpen(x, z);
            float bumps = Mathf.PerlinNoise(x * 0.13f + 50f, z * 0.13f + 50f) * 1.6f + Mathf.PerlinNoise(x * 0.37f + 90f, z * 0.37f + 90f) * 0.6f - 0.6f;
            return Mathf.SmoothStep(0f, 1f, (away - 3f) / 14f) * 3.2f + bumps * Mathf.Clamp((away - 2f) / 6f, 0f, 1f);
        }

        // 車の道、玄関の前、館の建物の、どれかからの近さ
        private float DistanceToOpen(float x, float z)
        {
            float nearest = Mathf.Min(DistanceToBox(x, z, -11f, 11f, 2f, 22f), DistanceToBox(x, z, -29f, 28f, -21f, 6f));
            foreach (Vector3 point in _road)
                nearest = Mathf.Min(nearest, new Vector3(point.x - x, 0f, point.z - z).magnitude);
            return nearest;
        }

        private static float DistanceToBox(float x, float z, float left, float right, float back, float front)
        {
            float overX = Mathf.Max(left - x, x - right, 0f);
            float overZ = Mathf.Max(back - z, z - front, 0f);
            return new Vector3(overX, 0f, overZ).magnitude;
        }

        // 2枚の板を十字に組んで、どこから見ても木に見えるようにする
        private void AddTrees()
        {
            for (int i = 0; i < 900 && Trees.Vertices.Count < 230 * 16; i++)
            {
                float x = Next(-68f, 68f);
                float z = Next(-30f, 86f);
                if (DistanceToOpen(x, z) < Next(6f, 13f) || IsBeforeCamera(x, z)) continue;

                Vector3 foot = OnGround(x, z) - Vector3.up * 0.4f;
                float height = Next(6f, 13f);
                float left = _random.Next(4) * 0.25f;
                float turn = Next(0f, Mathf.PI);
                AddBoard(foot, height, turn, left);
                AddBoard(foot, height, turn + Mathf.PI / 2f, left);
            }
        }

        private void AddBoard(Vector3 foot, float height, float turn, float left)
        {
            Vector3 side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * (height * 0.25f);
            Vector3 up = Vector3.up * height;
            var min = new Vector2(left + 0.002f, 0.002f);
            var max = new Vector2(left + 0.248f, 0.498f);
            Trees.Quad(ExteriorSurface.Snow, foot - side, foot + side, foot + side + up, foot - side + up, min, max);
            Trees.Quad(ExteriorSurface.Snow, foot + side, foot - side, foot - side + up, foot + side + up, min, max);
        }

        // 上から見下ろすカメラの前は、空けておく
        private static bool IsBeforeCamera(float x, float z) => z > 22f && z < 50f && Mathf.Abs(x - 8f) < 13f;

        private float Next(float min, float max) => Mathf.Lerp(min, max, (float)_random.NextDouble());
    }
}
