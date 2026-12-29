using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 1階から2階へ、奥に向かって上る階段の、当たり判定と影。見た目はStairsModelの面が受け持つ。
    /// 見た目は段だが、足元は坂にして、PlayerもGuestもなめらかに上れるようにする。
    /// </summary>
    internal static class StairsBuilder
    {
        private const float SlopeThickness = 0.2f;

        public static void Build(Transform parent, Material material, RectInt area)
        {
            StairsShape shape = StairsShape.Of(area);
            for (int i = 0; i < StairsShape.StepCount; i++)
            {
                float start = shape.Front + i * shape.StepDepth;
                GameObject step = Boxes.CreateHidden(parent, "Step", material,
                    new Vector3(shape.Left, 0f, start), new Vector3(shape.Right, (i + 1) * shape.StepHeight, start + shape.StepDepth));
                // 一番上の段は2階の床の続きなので、当たり判定を残す
                if (i == StairsShape.StepCount - 1) break;
                // Destroyだとこのフレームの間は残り、歩ける範囲を作る時に段が混ざってしまう
                Object.DestroyImmediate(step.GetComponent<Collider>());
            }

            // 段の角は、段の奥行き1つ分だけ手前から始まる坂の上に並ぶ
            float center = (shape.Left + shape.Right) / 2f;
            BuildSlope(parent, new Vector3(center, 0f, shape.Front - shape.StepDepth),
                new Vector3(center, RoomCatalog.FloorHeight, shape.Back - shape.StepDepth), shape.Right - shape.Left);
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
