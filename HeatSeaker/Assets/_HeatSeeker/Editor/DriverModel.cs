using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 除雪車を運転するダニエル。ハンドルを握る両手と、外から影で見える体。絵は除雪車と同じ物を使う。
    /// </summary>
    internal static class DriverModel
    {
        private const int Sides = 8;
        // ハンドルの輪の、手を置く場所。横から上へ測った角度
        private const float GripAngle = 34f;
        private const float RimRadius = 0.17f;

        /// <summary>ハンドルを握る両手と袖。原点はハンドルの真ん中で、輪はxとyの向きに広がる。</summary>
        public static AtlasMesh BuildHands()
        {
            var mesh = new AtlasMesh();
            foreach (int side in new[] { -1, 1 })
            {
                float angle = GripAngle * Mathf.Deg2Rad;
                var outward = new Vector3(side * Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                Vector3 grip = outward * RimRadius;
                // 輪に沿って、上へ向かう向き
                var along = new Vector3(-side * Mathf.Sin(angle), Mathf.Cos(angle), 0f);
                Vector3 wrist = grip + P(side * 0.034f, -0.05f, -0.066f);
                Vector3 elbow = P(side * 0.31f, -0.3f, -0.36f);

                // 手の甲から、指が輪の向こう側へ回り込む
                mesh.Loft(new[]
                    {
                        wrist, grip + outward * 0.026f + P(0f, -0.018f, -0.036f), grip + outward * 0.032f + P(0f, 0f, -0.004f),
                        grip + outward * 0.022f + P(0f, 0f, 0.026f), grip - outward * 0.006f + P(0f, 0f, 0.036f), grip - outward * 0.026f + P(0f, 0f, 0.02f), grip - outward * 0.03f,
                    },
                    new[] { S(0.032f, 0.026f), S(0.045f, 0.028f), S(0.052f, 0.024f), S(0.052f, 0.02f), S(0.049f, 0.016f), S(0.044f, 0.014f), S(0.03f, 0.004f) },
                    outward, Sides, SnowcatModel.Glove);
                // 親指は、手前側で輪に添える
                mesh.Loft(new[]
                    {
                        grip + P(0f, -0.03f, -0.044f) - along * 0.02f, grip - outward * 0.004f + P(0f, 0f, -0.034f) + along * 0.012f,
                        grip - outward * 0.008f + P(0f, 0f, -0.028f) + along * 0.045f, grip - outward * 0.008f + P(0f, 0f, -0.024f) + along * 0.068f,
                    },
                    new[] { S(0.016f, 0.016f), S(0.019f, 0.017f), S(0.016f, 0.014f), S(0.004f, 0.004f) }, P(0f, 0f, 1f), 6, SnowcatModel.Glove);

                Vector3 arm = elbow - wrist;
                mesh.Loft(new[] { wrist - arm * 0.05f, wrist + arm * 0.02f, wrist + arm * 0.1f, wrist + arm * 0.14f },
                    new[] { S(0.036f, 0.03f), S(0.045f, 0.039f), S(0.05f, 0.044f), S(0.045f, 0.039f) }, P(0f, 1f, 0f), Sides, SnowcatModel.Glove);
                mesh.Loft(new[] { wrist + arm * 0.16f, wrist + arm * 0.12f, wrist + arm * 0.24f, wrist + arm * 0.36f, wrist + arm * 0.52f, wrist + arm * 0.68f, elbow, elbow + P(side * 0.02f, 0.03f, -0.14f) },
                    new[] { S(0.038f, 0.032f), S(0.054f, 0.048f), S(0.06f, 0.053f), S(0.056f, 0.05f), S(0.068f, 0.06f), S(0.062f, 0.056f), S(0.075f, 0.068f), S(0.08f, 0.072f) },
                    P(0f, 1f, 0f), Sides, SnowcatModel.Coat);
            }
            return mesh;
        }

        /// <summary>座った体と、帽子をかぶった頭。原点は除雪車と同じ。自分の目線の時は出さない。</summary>
        public static AtlasMesh BuildBody()
        {
            const float Seat = -0.6f;
            var mesh = new AtlasMesh();
            Vector3 front = P(0f, 0f, 1f);
            mesh.Loft(new[] { P(0f, 1.02f, Seat), P(0f, 1.1f, Seat), P(0f, 1.28f, Seat), P(0f, 1.42f, Seat + 0.02f), P(0f, 1.49f, Seat + 0.03f), P(0f, 1.54f, Seat + 0.04f) },
                new[] { S(0.01f, 0.01f), S(0.21f, 0.15f), S(0.22f, 0.15f), S(0.23f, 0.13f), S(0.15f, 0.1f), S(0.07f, 0.07f) }, front, Sides, SnowcatModel.Coat);
            mesh.Loft(new[] { P(0f, 1.5f, Seat + 0.05f), P(0f, 1.56f, Seat + 0.07f), P(0f, 1.64f, Seat + 0.07f), P(0f, 1.7f, Seat + 0.06f) },
                new[] { S(0.05f, 0.05f), S(0.075f, 0.085f), S(0.082f, 0.098f), S(0.08f, 0.095f) }, front, Sides, SnowcatModel.Glove);
            // 耳まで隠れる、毛糸の帽子
            mesh.Loft(new[] { P(0f, 1.645f, Seat + 0.055f), P(0f, 1.65f, Seat + 0.055f), P(0f, 1.7f, Seat + 0.055f), P(0f, 1.76f, Seat + 0.045f), P(0f, 1.785f, Seat + 0.04f) },
                new[] { S(0.08f, 0.09f), S(0.1f, 0.115f), S(0.1f, 0.113f), S(0.07f, 0.08f), S(0.01f, 0.01f) }, front, Sides, SnowcatModel.Rubber);
            foreach (int side in new[] { -1, 1 })
            {
                mesh.Loft(new[] { P(side * 0.16f, 1.46f, Seat + 0.02f), P(side * 0.25f, 1.38f, Seat + 0.03f), P(side * 0.31f, 1.2f, -0.44f), P(side * 0.31f, 1.15f, -0.38f) },
                    new[] { S(0.07f, 0.07f), S(0.08f, 0.08f), S(0.075f, 0.075f), S(0.06f, 0.06f) }, front, Sides, SnowcatModel.Coat);
            }
            return mesh;
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static Vector2 S(float side, float thick) => new Vector2(side, thick);
    }
}
