using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 導入の雪道の、1区切りぶんの形。左が谷、右が岩の斜面。原点は区切りの手前の端で、道の真ん中。
    /// 何枚か並べてくり返すので、最後の区切りの端は、最初の区切りの端とぴったりつながる。
    /// </summary>
    internal sealed class RoadsideModel
    {
        public const float Length = 24f;
        public const int Count = 4;

        private const float Step = 2f;
        private const float Loop = Length * Count;
        private const float HalfRoad = 3.5f;
        private const float RailX = -3.9f;

        // 道の右端から、斜面を上がっていく横の位置と高さ。左は谷へ下りる
        private static readonly Vector2[] Slope =
        {
            new Vector2(3.5f, 0f), new Vector2(4.4f, 0.75f), new Vector2(5.6f, 1.5f), new Vector2(7.2f, 3.3f),
            new Vector2(9.2f, 5.2f), new Vector2(12f, 7.4f), new Vector2(16f, 9.4f), new Vector2(23f, 11f),
        };
        private static readonly Vector2[] Valley =
        {
            new Vector2(-3.5f, 0f), new Vector2(-4.7f, 0.12f), new Vector2(-6f, -1.4f), new Vector2(-8.5f, -4.2f),
            new Vector2(-13f, -7f), new Vector2(-22f, -9.5f),
        };

        private readonly System.Random _random;
        private readonly float _start;

        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<Vector3> Normals { get; } = new List<Vector3>();
        public List<Vector2> Uvs { get; } = new List<Vector2>();
        public List<int> Triangles { get; } = new List<int>();

        private RoadsideModel(int index)
        {
            _random = new System.Random(700 + index);
            _start = index * Length;
        }

        /// <param name="index">何番目の区切りか</param>
        public static RoadsideModel Build(int index)
        {
            var model = new RoadsideModel(index);
            for (float z = 0f; z < Length - 0.01f; z += Step)
            {
                model.AddRoad(z);
                model.AddBank(Slope, z, isRock: true);
                model.AddBank(Valley, z, isRock: false);
            }
            model.AddRail();
            model.AddTrees();
            return model;
        }

        // 絵は、縦の8mでくり返す
        private void AddRoad(float z)
        {
            float bottom = z % 8f / 8f * 0.5f;
            Quad(new Vector3(-HalfRoad, 0f, z), new Vector3(HalfRoad, 0f, z), new Vector3(HalfRoad, 0f, z + Step), new Vector3(-HalfRoad, 0f, z + Step),
                new Vector2(0.001f, 0.5f + bottom), new Vector2(0.499f, 0.5f + bottom + 0.125f));
        }

        private void AddBank(Vector2[] shape, float z, bool isRock)
        {
            for (int i = 0; i + 1 < shape.Length; i++)
            {
                Vector3 a = OnBank(shape, i, z), b = OnBank(shape, i + 1, z), c = OnBank(shape, i + 1, z + Step), d = OnBank(shape, i, z + Step);
                // 斜面の中ほどに、雪の付かない岩が出ている
                bool isBare = isRock && i >= 2 && i <= 5 && _random.NextDouble() < 0.42;
                float left = isBare ? 0.752f : 0.502f;
                if (isRock) Quad(a, b, c, d, new Vector2(left, 0.752f), new Vector2(left + 0.246f, 0.998f));
                else Quad(b, a, d, c, new Vector2(left, 0.752f), new Vector2(left + 0.246f, 0.998f));
            }
        }

        private Vector3 OnBank(Vector2[] shape, int index, float z)
        {
            float round = (_start + z) % Loop / Loop * Mathf.PI * 2f;
            // 道に接する所は動かさない。離れるほど、でこぼこにする
            float rough = Mathf.Min(index, 4) * 0.22f;
            float wave = Mathf.Sin(round * 7f + index * 2.1f) * 0.6f + Mathf.Sin(round * 19f + index * 4.7f) * 0.55f + Mathf.Sin(round * 31f + index * 1.3f) * 0.35f;
            return new Vector3(shape[index].x + wave * rough * 0.7f, shape[index].y + wave * rough, z);
        }

        private void AddRail()
        {
            for (float z = 0f; z < Length - 0.01f; z += 4f)
            {
                Quad(new Vector3(RailX, 0.5f, z + 4f), new Vector3(RailX, 0.5f, z), new Vector3(RailX, 0.86f, z), new Vector3(RailX, 0.86f, z + 4f),
                    new Vector2(0.502f, 0.627f), new Vector2(0.748f, 0.748f));
                // 上に積もった雪
                Quad(new Vector3(RailX - 0.14f, 0.87f, z), new Vector3(RailX + 0.04f, 0.87f, z), new Vector3(RailX + 0.04f, 0.87f, z + 4f), new Vector3(RailX - 0.14f, 0.87f, z + 4f),
                    new Vector2(0.52f, 0.76f), new Vector2(0.56f, 0.98f));

                float post = z + 2f;
                var min = new Vector2(0.752f, 0.627f);
                var max = new Vector2(0.811f, 0.748f);
                Quad(new Vector3(RailX - 0.18f, -0.3f, post), new Vector3(RailX + 0.06f, -0.3f, post), new Vector3(RailX + 0.06f, 1.08f, post), new Vector3(RailX - 0.18f, 1.08f, post), min, max);
                Quad(new Vector3(RailX + 0.06f, -0.3f, post), new Vector3(RailX + 0.06f, -0.3f, post + 0.2f), new Vector3(RailX + 0.06f, 1.08f, post + 0.2f), new Vector3(RailX + 0.06f, 1.08f, post), min, new Vector2(0.77f, 0.748f));
            }
        }

        // 木は、いつも手前を向いた板
        private void AddTrees()
        {
            for (int i = 0; i < 9; i++)
            {
                bool isRight = i < 5;
                Vector2[] shape = isRight ? Slope : Valley;
                int index = isRight ? 2 + _random.Next(5) : 2 + _random.Next(3);
                float z = Mathf.Lerp(0.5f, Length - 0.5f, (float)_random.NextDouble());
                Vector3 foot = OnBank(shape, index, z) - Vector3.up * 0.4f;
                float height = Mathf.Lerp(isRight ? 4.5f : 7f, isRight ? 8.5f : 13f, (float)_random.NextDouble());
                float half = height * 0.25f;
                float left = _random.Next(4) * 0.25f;
                Quad(foot + new Vector3(-half, 0f, 0f), foot + new Vector3(half, 0f, 0f), foot + new Vector3(half, height, 0f), foot + new Vector3(-half, height, 0f),
                    new Vector2(left + 0.002f, 0.002f), new Vector2(left + 0.248f, 0.498f));
            }
        }

        // 4つの角は、表から見て左下、右下、右上、左上の順
        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uvMin, Vector2 uvMax)
        {
            int first = Vertices.Count;
            Vertices.AddRange(new[] { a, b, c, d });
            Uvs.AddRange(new[] { uvMin, new Vector2(uvMax.x, uvMin.y), uvMax, new Vector2(uvMin.x, uvMax.y) });
            Vector3 normal = Vector3.Cross(d - a, b - a).normalized;
            for (int i = 0; i < 4; i++) Normals.Add(normal);
            Triangles.AddRange(new[] { first, first + 3, first + 2, first, first + 2, first + 1 });
        }
    }
}
