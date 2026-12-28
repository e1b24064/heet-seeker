using System.Collections.Generic;
using HeatSeeker.Intro;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 除雪車が駆け降りる山道。左右に曲がりながら谷へ下り、まわりは林。原点は道の始まりで、zが進む向き。
    /// </summary>
    internal sealed class EndingRoadModel
    {
        private const float Cell = 3f;
        private const float HalfRoad = 3.4f;
        private const int Steps = 22;

        // 2つの曲線を、向きをそろえてつなぐ
        private static readonly Vector3[][] Curves =
        {
            new[] { new Vector3(0f, 0f, -16f), new Vector3(0f, -1.4f, 6f), new Vector3(-7f, -3.4f, 24f), new Vector3(4f, -5.6f, 42f) },
            new[] { new Vector3(4f, -5.6f, 42f), new Vector3(15f, -7.8f, 60f), new Vector3(44f, -10f, 62f), new Vector3(50f, -14f, 92f) },
        };

        private readonly List<Vector3> _road = new List<Vector3>();
        private readonly List<Vector3> _sides = new List<Vector3>();
        private readonly System.Random _random = new System.Random(77);

        public ExteriorMesh Ground { get; } = new ExteriorMesh();
        public ExteriorMesh Road { get; } = new ExteriorMesh();
        public ExteriorMesh Trees { get; } = new ExteriorMesh();

        public static EndingRoadModel Build()
        {
            var model = new EndingRoadModel();
            model.AddRoad();
            model.AddGround();
            model.AddTrees();
            return model;
        }

        /// <summary>道の上の場所。</summary>
        /// <param name="ratio">0で始まり、2で終わり</param>
        public static Vector3 PointAt(float ratio) => CurvePath.PointAt(Curves[ratio < 1f ? 0 : 1], ratio < 1f ? ratio : ratio - 1f);

        private static Vector3 DirectionAt(float ratio) => CurvePath.DirectionAt(Curves[ratio < 1f ? 0 : 1], ratio < 1f ? ratio : ratio - 1f);

        private void AddRoad()
        {
            float length = 0f;
            for (int i = 0; i < Steps * 2; i++)
            {
                float from = i / (float)Steps, to = Mathf.Min((i + 1) / (float)Steps, 1.999f);
                Vector3 near = PointAt(from), far = PointAt(to);
                Vector3 nearSide = Side(DirectionAt(from)), farSide = Side(DirectionAt(to));
                _road.Add(near);
                _sides.Add(nearSide);
                Vector3 up = Vector3.up * 0.04f;
                // 道の絵は、縦の8mでくり返す。はみ出さないように畳む
                float step = (far - near).magnitude / 8f * 0.5f;
                float start = length % 0.25f;
                length += step;
                Road.Quad(ExteriorSurface.Snow, near - nearSide * HalfRoad + up, near + nearSide * HalfRoad + up, far + farSide * HalfRoad + up, far - farSide * HalfRoad + up,
                    new Vector2(0.001f, 0.5f + start), new Vector2(0.499f, 0.5f + Mathf.Min(start + step, 0.5f)));
            }
        }

        private static Vector3 Side(Vector3 direction) => new Vector3(direction.z, 0f, -direction.x).normalized;

        private void AddGround()
        {
            for (float x = -48f; x < 96f; x += Cell)
            {
                for (float z = -96f; z < 120f; z += Cell)
                {
                    Vector3 a = OnGround(x, z), b = OnGround(x + Cell, z), c = OnGround(x + Cell, z + Cell), d = OnGround(x, z + Cell);
                    Ground.Quad(ExteriorSurface.Snow, a, b, c, d, new Vector2(x, z) / 3f, new Vector2(x + Cell, z + Cell) / 3f);
                }
            }
        }

        private Vector3 OnGround(float x, float z) => new Vector3(x, HeightAt(x, z), z);

        // 左は山の斜面で高くなり、右は谷へ落ちてから、向こうの山でまた高くなる
        private float HeightAt(float x, float z)
        {
            int nearest = NearestTo(x, z);
            Vector3 point = _road[nearest];
            var away = new Vector3(x - point.x, 0f, z - point.z);
            bool isRight = Vector3.Dot(away, _sides[nearest]) > 0f;
            float distance = Mathf.Max(0f, away.magnitude - HalfRoad - 1f);
            float bumps = (Mathf.PerlinNoise(x * 0.11f + 40f, z * 0.11f + 40f) - 0.4f) * 3.2f * Mathf.Clamp(distance / 9f, 0f, 1f);
            float shape = isRight
                ? Mathf.SmoothStep(0f, 1f, distance / 2.5f) * 0.5f - Mathf.SmoothStep(0f, 1f, (distance - 3f) / 18f) * 7f + Mathf.SmoothStep(0f, 1f, (distance - 20f) / 34f) * 20f
                : Mathf.SmoothStep(0f, 1f, distance / 30f) * 16f + Mathf.Clamp(distance / 5f, 0f, 1f) * 1.4f;
            return point.y + shape + bumps - 0.05f;
        }

        private int NearestTo(float x, float z)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < _road.Count; i++)
            {
                float distance = new Vector3(_road[i].x - x, 0f, _road[i].z - z).magnitude;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = i;
            }
            return best;
        }

        // 2枚の板を十字に組んで、どこから見ても木に見えるようにする
        private void AddTrees()
        {
            for (int i = 0; i < 2400 && Trees.Vertices.Count < 380 * 16; i++)
            {
                float x = Next(-44f, 92f), z = Next(-92f, 116f);
                Vector3 road = _road[NearestTo(x, z)];
                if (new Vector3(road.x - x, 0f, road.z - z).magnitude < HalfRoad + Next(2.2f, 8f)) continue;

                Vector3 foot = OnGround(x, z) - Vector3.up * 0.4f;
                float height = Next(5.5f, 12f);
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

        private float Next(float min, float max) => Mathf.Lerp(min, max, (float)_random.NextDouble());
    }
}
