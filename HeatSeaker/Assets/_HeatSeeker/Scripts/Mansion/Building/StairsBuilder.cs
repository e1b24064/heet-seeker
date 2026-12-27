using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 1階から2階へ、奥に向かって上る階段。両端の1マスは踊り場にする。
    /// 見た目は段だが、足元は坂にして、PlayerもGuestもなめらかに上れるようにする。
    /// </summary>
    internal static class StairsBuilder
    {
        private const float Cell = RoomCatalog.CellSize;
        private const int StepCount = 16;
        private const float SlopeThickness = 0.2f;

        public static void Build(Transform parent, Material material, RectInt area)
        {
            float left = area.xMin * Cell;
            float right = area.xMax * Cell;
            float front = (area.yMin + 1) * Cell;
            float back = (area.yMax - 1) * Cell;
            float stepDepth = (back - front) / StepCount;
            float stepHeight = RoomCatalog.FloorHeight / StepCount;

            for (int i = 0; i < StepCount; i++)
            {
                GameObject step = Boxes.Create(parent, "Step", material,
                    new Vector3(left, 0f, front + i * stepDepth),
                    new Vector3(right, (i + 1) * stepHeight, front + (i + 1) * stepDepth));
                // 一番上の段は2階の床の続きなので、当たり判定を残す
                if (i == StepCount - 1) break;
                // Destroyだとこのフレームの間は残り、歩ける範囲を作る時に段が混ざってしまう
                Object.DestroyImmediate(step.GetComponent<Collider>());
            }

            // 段の角は、段の奥行き1つ分だけ手前から始まる坂の上に並ぶ
            float center = (left + right) / 2f;
            BuildSlope(parent, new Vector3(center, 0f, front - stepDepth),
                new Vector3(center, RoomCatalog.FloorHeight, back - stepDepth), right - left);
        }

        // 段の角をなぞる坂。見えない
        private static void BuildSlope(Transform parent, Vector3 bottom, Vector3 top, float width)
        {
            Vector3 along = top - bottom;
            var slope = new GameObject("Slope").transform;
            slope.SetParent(parent, false);
            slope.localPosition = bottom;
            slope.localRotation = Quaternion.LookRotation(along);

            var hit = slope.gameObject.AddComponent<BoxCollider>();
            hit.size = new Vector3(width, SlopeThickness, along.magnitude);
            hit.center = new Vector3(0f, -SlopeThickness / 2f, along.magnitude / 2f);
        }
    }
}
