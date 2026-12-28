using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// タイトル画面の手前に立つ、葉の落ちた木。根元が原点。
    /// 風上になる-xの側と、枝の上に雪が付く。
    /// </summary>
    internal sealed class TitleTreeModel
    {
        private const float PatternHeight = 1.6f;

        private readonly AtlasMesh _mesh = new AtlasMesh();
        private readonly System.Random _random = new System.Random(1990);

        public static AtlasMesh Build()
        {
            var model = new TitleTreeModel();
            model.AddTrunk();
            return model._mesh;
        }

        private void AddTrunk()
        {
            Vector3[] trunk =
            {
                new Vector3(0f, -0.4f, 0f), new Vector3(0f, 0.15f, 0f), new Vector3(0.02f, 0.7f, 0f), new Vector3(0.06f, 1.9f, 0.02f),
                new Vector3(0.02f, 3.3f, 0.06f), new Vector3(0.1f, 4.8f, 0.1f), new Vector3(0.06f, 7f, 0.05f),
            };
            AddLimb(trunk, new[] { 0.44f, 0.34f, 0.25f, 0.21f, 0.19f, 0.16f, 0.1f }, 9, Vector3.right * -1f);
            // 雪の上に出た根
            foreach (float turn in new[] { 0.4f, 1.9f, 3.3f, 4.9f })
            {
                var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                AddLimb(new[] { Vector3.up * 0.42f + side * 0.16f, Vector3.up * 0.14f + side * 0.44f, Vector3.up * -0.12f + side * 0.8f }, new[] { 0.13f, 0.1f, 0.05f }, 5, Vector3.up);
            }

            AddBranch(new Vector3(0.05f, 2.15f, 0f), new Vector3(0.75f, 0.3f, 0.65f), 1.9f, 0.075f, 2);
            AddBranch(new Vector3(0.03f, 2.75f, 0.03f), new Vector3(-0.7f, 0.42f, -0.55f), 1.5f, 0.07f, 2);
            AddBranch(new Vector3(0.02f, 3.15f, 0.05f), new Vector3(0.5f, 0.55f, 0.7f), 1.9f, 0.075f, 2);
            AddBranch(new Vector3(0.05f, 3.6f, 0.05f), new Vector3(-0.6f, 0.35f, -0.75f), 2.1f, 0.07f, 2);
            AddBranch(new Vector3(0.08f, 4.4f, 0.08f), new Vector3(0.7f, 0.6f, 0.1f), 1.8f, 0.06f, 1);
        }

        /// <param name="splits">あと何回、枝分かれするか</param>
        private void AddBranch(Vector3 from, Vector3 direction, float length, float radius, int splits)
        {
            const int Joints = 5;
            var points = new Vector3[Joints];
            var radii = new float[Joints];
            Vector3 heading = direction.normalized;
            points[0] = from;
            radii[0] = radius;
            for (int i = 1; i < Joints; i++)
            {
                // 節ごとに、少しずつ折れ曲がる
                heading = (heading + new Vector3(Next(-0.28f, 0.28f), Next(-0.16f, 0.24f), Next(-0.28f, 0.28f))).normalized;
                points[i] = points[i - 1] + heading * (length / (Joints - 1));
                radii[i] = Mathf.Lerp(radius, radius * 0.25f, i / (Joints - 1f));
                if (splits == 0 || i == 1) continue;
                var aside = new Vector3(Next(-0.8f, 0.8f), Next(0f, 0.6f), Next(-0.8f, 0.8f));
                AddBranch(points[i], heading + aside, length * 0.5f, radii[i] * 0.7f, splits - 1);
            }
            AddLimb(points, radii, radius > 0.04f ? 5 : 3, Vector3.up);
        }

        // 絵の左の端から右の端までを、ぐるっと1周に貼る。絵の右の方が雪なので、それが雪の付く向きに来るようにする
        private void AddLimb(Vector3[] points, float[] radii, int sides, Vector3 snowy)
        {
            const float SnowCenter = 0.8f;
            Vector3 axis = (points[points.Length - 1] - points[0]).normalized;
            Vector3 toSnow = (snowy - axis * Vector3.Dot(snowy, axis)).normalized;
            Vector3 across = Vector3.Cross(axis, toSnow);
            float height = 0f;
            for (int ring = 0; ring + 1 < points.Length; ring++)
            {
                float next = height + (points[ring + 1] - points[ring]).magnitude / PatternHeight;
                for (int i = 0; i < sides; i++)
                {
                    Vector3 near = Around(toSnow, across, i, sides), far = Around(toSnow, across, i + 1, sides);
                    float left = SnowCenter + i / (float)sides, right = SnowCenter + (i + 1) / (float)sides;
                    int first = _mesh.Vertices.Count;
                    _mesh.Vertices.AddRange(new[]
                    {
                        points[ring] + near * radii[ring], points[ring] + far * radii[ring],
                        points[ring + 1] + far * radii[ring + 1], points[ring + 1] + near * radii[ring + 1],
                    });
                    _mesh.Uvs.AddRange(new[] { new Vector2(left, height), new Vector2(right, height), new Vector2(right, next), new Vector2(left, next) });
                    _mesh.Triangles.AddRange(new[] { first, first + 2, first + 1, first, first + 3, first + 2 });
                }
                height = next;
            }
        }

        private static Vector3 Around(Vector3 toSnow, Vector3 across, int index, int sides)
        {
            float angle = index * 2f * Mathf.PI / sides;
            return toSnow * Mathf.Cos(angle) + across * Mathf.Sin(angle);
        }

        private float Next(float min, float max) => Mathf.Lerp(min, max, (float)_random.NextDouble());
    }
}
