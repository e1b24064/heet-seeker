using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 手のひらを上に向けた右手の形。骨のまわりの肉の厚みを決めておき、その表面をなぞって、ひと続きの肌にする。
    /// 原点は手のひらの表面の真ん中。zが指先、yが手のひらの表の向き。単位はm。
    /// </summary>
    internal sealed class HandShape
    {
        /// <summary>指1本。付け根から指先へ、まっすぐ伸ばした時の骨。</summary>
        public sealed class Finger
        {
            public readonly string Name;
            public readonly Vector3 Knuckle;
            /// <summary>上へ反る角度と、外へ開く角度（度）</summary>
            public readonly float Lift, Spread;
            public readonly float[] Lengths;
            public readonly float Radius;
            public readonly float Bendiness;

            public Quaternion Turn => Quaternion.Euler(-Lift, Spread, 0f);

            public Finger(string name, Vector3 knuckle, float lift, float spread, float[] lengths, float radius, float bendiness)
            {
                Name = name;
                Knuckle = knuckle;
                Lift = lift;
                Spread = spread;
                Lengths = lengths;
                Radius = radius;
                Bendiness = bendiness;
            }
        }

        // 絵と合わせてある（Art/Hand/HandMap.png）
        public static readonly Finger[] Fingers =
        {
            new Finger("Index", new Vector3(0.031f, -0.0135f, 0.044f), 6f, 6f, new[] { 0.043f, 0.027f, 0.02f }, 0.0105f, 1f),
            new Finger("Middle", new Vector3(0.0105f, -0.0135f, 0.05f), 4f, 1f, new[] { 0.047f, 0.03f, 0.021f }, 0.0108f, 1.05f),
            new Finger("Ring", new Vector3(-0.0105f, -0.0135f, 0.047f), 6f, -4f, new[] { 0.043f, 0.028f, 0.02f }, 0.0103f, 1.1f),
            new Finger("Little", new Vector3(-0.0305f, -0.014f, 0.038f), 8f, -10f, new[] { 0.033f, 0.022f, 0.017f }, 0.0088f, 1.15f),
            new Finger("Thumb", new Vector3(0.034f, -0.013f, -0.012f), 16f, 48f, new[] { 0.038f, 0.03f, 0.024f }, 0.0125f, 0.5f),
        };

        // 絵が覆う範囲。xは左右、zは手首から指先
        public const float MapLeft = -0.1f, MapBottom = -0.09f, MapSize = 0.26f;

        private const float Step = 0.0042f;
        private static readonly Vector3 Low = new Vector3(-0.075f, -0.05f, -0.15f);
        private static readonly Vector3 High = new Vector3(0.115f, 0.045f, 0.17f);

        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<Vector2> Uvs { get; } = new List<Vector2>();
        public List<int> Triangles { get; } = new List<int>();
        public List<Vector3> Normals { get; } = new List<Vector3>();
        /// <summary>骨の重み。番号は、0が手のひら、続けて指ごとに3つずつ</summary>
        public List<BoneWeight> Weights { get; } = new List<BoneWeight>();

        public static HandShape Build()
        {
            var shape = new HandShape();
            shape.Trace();
            foreach (Vector3 point in shape.Vertices)
            {
                shape.Uvs.Add(new Vector2((point.x - MapLeft) / MapSize, (point.z - MapBottom) / MapSize));
                shape.Normals.Add(NormalAt(point));
                shape.Weights.Add(WeightAt(point));
            }
            return shape;
        }

        // ---- 肉の厚み。中が負、外が正になる、表面までの距離 ----

        private static float DistanceAt(Vector3 point)
        {
            float palm = float.PositiveInfinity;
            // 手首から、指の付け根へ伸びる骨
            foreach (Finger finger in Fingers)
            {
                if (finger.Name == "Thumb") continue;
                var wrist = new Vector3(finger.Knuckle.x * 0.52f, -0.019f, -0.064f);
                palm = Blend(palm, Capsule(point, wrist, finger.Knuckle + new Vector3(0f, -0.001f, 0.002f), 0.0135f, 0.0118f), 0.014f);
            }
            // 腕、親指の付け根のふくらみ、小指の側のふくらみ
            palm = Blend(palm, Capsule(Flatten(point, 0.72f), new Vector3(0f, -0.021f * 1.39f, -0.16f), new Vector3(0f, -0.02f * 1.39f, -0.066f), 0.031f, 0.026f), 0.016f);
            palm = Blend(palm, Capsule(point, new Vector3(0.012f, -0.014f, -0.052f), new Vector3(0.035f, -0.0125f, -0.008f), 0.0155f, 0.0145f), 0.01f);
            palm = Blend(palm, Capsule(point, new Vector3(-0.023f, -0.0135f, -0.045f), new Vector3(-0.03f, -0.0145f, 0.012f), 0.0135f, 0.0115f), 0.01f);
            // 指を曲げた時にふくらむ、付け根の肉
            palm = Blend(palm, Capsule(point, new Vector3(-0.029f, -0.0125f, 0.032f), new Vector3(0.03f, -0.0125f, 0.04f), 0.0095f, 0.0105f), 0.012f);

            float fingers = float.PositiveInfinity;
            foreach (Finger finger in Fingers) fingers = Mathf.Min(fingers, FingerAt(point, finger));
            return Blend(palm, fingers, 0.0075f);
        }

        private static float FingerAt(Vector3 point, Finger finger)
        {
            Vector3 start = finger.Knuckle, along = finger.Turn * Vector3.forward, pad = finger.Turn * Vector3.up;
            float distance = float.PositiveInfinity;
            for (int i = 0; i < finger.Lengths.Length; i++)
            {
                float from = finger.Radius * (1f - 0.09f * i), to = finger.Radius * (1f - 0.09f * (i + 1));
                bool isTip = i == finger.Lengths.Length - 1;
                Vector3 end = start + along * finger.Lengths[i];
                distance = Blend(distance, Capsule(point, start, end, from * 0.95f, to * (isTip ? 0.86f : 0.95f)), 0.003f);
                // 関節と関節の間の、腹のふくらみ
                Vector3 middle = Vector3.Lerp(start, end, isTip ? 0.62f : 0.5f) + pad * (from * 0.2f);
                distance = Blend(distance, Capsule(point, middle - along * (finger.Lengths[i] * 0.16f), middle + along * (finger.Lengths[i] * 0.16f), from * 0.86f, from * 0.82f), 0.004f);
                start = end;
            }
            return distance;
        }

        // 腕を、上下に平たくする
        private static Vector3 Flatten(Vector3 point, float height) => new Vector3(point.x, point.y / height, point.z);

        private static float Capsule(Vector3 point, Vector3 from, Vector3 to, float radiusFrom, float radiusTo)
        {
            Vector3 line = to - from;
            float t = Mathf.Clamp01(Vector3.Dot(point - from, line) / Vector3.Dot(line, line));
            return (point - from - line * t).magnitude - Mathf.Lerp(radiusFrom, radiusTo, t);
        }

        // 2つの形を、なめらかにつなぐ
        private static float Blend(float a, float b, float width)
        {
            if (float.IsInfinity(a)) return b;
            float t = Mathf.Clamp01(0.5f + 0.5f * (b - a) / width);
            return Mathf.Lerp(b, a, t) - width * t * (1f - t);
        }

        private static Vector3 NormalAt(Vector3 point)
        {
            const float Near = 0.0012f;
            return new Vector3(
                DistanceAt(point + Vector3.right * Near) - DistanceAt(point - Vector3.right * Near),
                DistanceAt(point + Vector3.up * Near) - DistanceAt(point - Vector3.up * Near),
                DistanceAt(point + Vector3.forward * Near) - DistanceAt(point - Vector3.forward * Near)).normalized;
        }

        // ---- 表面をなぞる。格子の1マスに1点を置き、表面をまたぐ辺ごとに四角を張る ----

        private void Trace()
        {
            Vector3 size = (High - Low) / Step;
            int nx = Mathf.CeilToInt(size.x) + 1, ny = Mathf.CeilToInt(size.y) + 1, nz = Mathf.CeilToInt(size.z) + 1;
            var distances = new float[nx, ny, nz];
            for (int x = 0; x < nx; x++)
                for (int y = 0; y < ny; y++)
                    for (int z = 0; z < nz; z++)
                        distances[x, y, z] = DistanceAt(PointAt(x, y, z));

            var indices = new int[nx, ny, nz];
            for (int x = 0; x + 1 < nx; x++)
                for (int y = 0; y + 1 < ny; y++)
                    for (int z = 0; z + 1 < nz; z++)
                        indices[x, y, z] = PlaceVertex(distances, x, y, z);

            for (int x = 1; x + 1 < nx; x++)
                for (int y = 1; y + 1 < ny; y++)
                    for (int z = 1; z + 1 < nz; z++)
                    {
                        bool isInside = distances[x, y, z] < 0f;
                        if (isInside != distances[x + 1, y, z] < 0f) Join(indices[x, y - 1, z - 1], indices[x, y, z - 1], indices[x, y, z], indices[x, y - 1, z], isInside);
                        if (isInside != distances[x, y + 1, z] < 0f) Join(indices[x - 1, y, z - 1], indices[x - 1, y, z], indices[x, y, z], indices[x, y, z - 1], isInside);
                        if (isInside != distances[x, y, z + 1] < 0f) Join(indices[x - 1, y - 1, z], indices[x, y - 1, z], indices[x, y, z], indices[x - 1, y, z], isInside);
                    }
        }

        private static Vector3 PointAt(int x, int y, int z) => Low + new Vector3(x, y, z) * Step;

        // 表面をまたぐ辺の、またぐ所の平均に置く
        private int PlaceVertex(float[,,] distances, int x, int y, int z)
        {
            Vector3 total = Vector3.zero;
            int count = 0;
            for (int corner = 0; corner < 8; corner++)
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    if ((corner >> axis & 1) == 1) continue;
                    int other = corner | 1 << axis;
                    int ax = x + (corner & 1), ay = y + (corner >> 1 & 1), az = z + (corner >> 2 & 1);
                    int bx = x + (other & 1), by = y + (other >> 1 & 1), bz = z + (other >> 2 & 1);
                    float a = distances[ax, ay, az], b = distances[bx, by, bz];
                    if (a < 0f == b < 0f) continue;
                    total += Vector3.Lerp(PointAt(ax, ay, az), PointAt(bx, by, bz), a / (a - b));
                    count++;
                }
            }
            if (count == 0) return -1;
            Vertices.Add(total / count);
            return Vertices.Count - 1;
        }

        private void Join(int a, int b, int c, int d, bool isInside)
        {
            if (isInside) Triangles.AddRange(new[] { a, b, c, a, c, d });
            else Triangles.AddRange(new[] { a, c, b, a, d, c });
        }

        // ---- 骨の重み ----

        private static BoneWeight WeightAt(Vector3 point)
        {
            int nearest = 0;
            float best = float.PositiveInfinity;
            for (int i = 0; i < Fingers.Length; i++)
            {
                float distance = FingerAt(point, Fingers[i]);
                if (distance >= best) continue;
                best = distance;
                nearest = i;
            }

            Finger finger = Fingers[nearest];
            float along = Vector3.Dot(point - finger.Knuckle, finger.Turn * Vector3.forward);
            // 1つ目の関節より手前は、手のひらと一緒に動く。付け根の骨は曲がらないので、番号だけ分けておく
            if (along <= 0f) return new BoneWeight { boneIndex0 = 0, weight0 = 1f };

            int first = 1 + nearest * 3;
            float joint = 0f;
            for (int i = 1; i < finger.Lengths.Length; i++)
            {
                joint += finger.Lengths[i - 1];
                float t = Mathf.SmoothStep(0f, 1f, (along - joint) / finger.Radius * 0.6f + 0.5f);
                if (t >= 1f) continue;
                return new BoneWeight { boneIndex0 = first + i - 1, weight0 = 1f - t, boneIndex1 = first + i, weight1 = t };
            }
            return new BoneWeight { boneIndex0 = first + finger.Lengths.Length - 1, weight0 = 1f };
        }
    }
}
