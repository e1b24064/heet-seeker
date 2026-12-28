using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// エンディングで破られるシャッター。飛び散る破片と、破れた後の形。破る前は、ゲーム中と同じ物を使う。
    /// 原点は入口の真ん中の地面で、+zが外。
    /// </summary>
    internal static class EndingShutterModel
    {
        private const int Rows = 9;
        private const float Row = EndingGarageModel.DoorHeight / Rows;
        private const float Half = EndingGarageModel.DoorHalf;
        private const float Z = -0.3f;

        /// <summary>破れた後に、入口に残った物。上の2段は外へ押し曲げられ、両脇はぎざぎざにちぎれている。</summary>
        public static AtlasMesh BuildTorn()
        {
            const int Steps = 6;
            var mesh = new AtlasMesh();
            for (int row = Rows - 2; row < Rows; row++)
            {
                float bulge = row == Rows - 1 ? 0.18f : 0.55f;
                for (int i = 0; i < Steps; i++)
                {
                    float from = i / (float)Steps, to = (i + 1) / (float)Steps;
                    mesh.Sheet(Bent(from, row, bulge), Bent(to, row, bulge), Bent(to, row + 1, bulge * 0.5f), Bent(from, row + 1, bulge * 0.5f), SnowcatModel.Shutter);
                }
            }
            for (int row = 0; row < Rows - 2; row++)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    float length = 0.14f + 0.13f * ((row * 5 + side + 7) % 4);
                    float push = 0.1f + 0.09f * ((row * 3 + side + 4) % 4);
                    Vector3 low = P(side * Half, row * Row, Z), high = P(side * Half, (row + 1) * Row - 0.02f, Z);
                    Vector3 tip = P(side * (Half - length), row * Row + 0.05f, Z + push), tipHigh = P(side * (Half - length * 0.55f), (row + 1) * Row - 0.05f, Z + push * 0.8f);
                    mesh.Sheet(low, tip, tipHigh, high, SnowcatModel.Shutter);
                }
            }
            return mesh;
        }

        private static Vector3 Bent(float ratio, float row, float bulge)
        {
            float arch = Mathf.Sin(ratio * Mathf.PI);
            return P(-Half + ratio * Half * 2f, row * Row + arch * bulge * 0.2f, Z + arch * bulge);
        }

        /// <summary>飛び散る破片。原点は真ん中で、少しずつ曲がり方が違う。</summary>
        /// <param name="kind">0から数えた種類</param>
        public static AtlasMesh BuildPiece(int kind)
        {
            float half = 0.32f + 0.1f * (kind % 3);
            float fold = 0.1f + 0.07f * (kind % 4);
            const float High = Row / 2f - 0.01f;
            var mesh = new AtlasMesh();
            Vector3 lowLeft = P(-half, -High, -fold), highLeft = P(-half * 0.9f, High * 0.8f, -fold);
            Vector3 low = P(half * 0.1f, -High, fold * 0.4f), high = P(half * 0.05f, High, fold * 0.5f);
            Vector3 lowRight = P(half, -High * 0.3f, -fold * 0.8f), highRight = P(half * 0.8f, High * 1.3f, -fold * 0.5f);
            mesh.Sheet(lowLeft, low, high, highLeft, SnowcatModel.Shutter);
            mesh.Sheet(low, lowRight, highRight, high, SnowcatModel.Shutter);
            return mesh;
        }

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);
    }
}
