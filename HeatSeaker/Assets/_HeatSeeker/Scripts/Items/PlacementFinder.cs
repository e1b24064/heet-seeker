using UnityEngine;

namespace HeatSeeker.Items
{
    /// <summary>見ている方向から、物を置ける平らな場所を探す。</summary>
    public static class PlacementFinder
    {
        // これより傾いた面には置かない（約45度）
        private const float MinUp = 0.7f;
        // 壁に向かって置いた時に、壁からあける距離（m）
        private const float WallGap = 0.2f;
        private const float DropDistance = 4f;

        /// <param name="reach">手が届く距離（m）</param>
        /// <param name="point">置ける場所。見つからなければ使わない</param>
        public static bool TryFind(Vector3 eyes, Vector3 forward, float reach, out Vector3 point)
        {
            float distance = reach;
            if (Cast(eyes, forward, reach, out RaycastHit hit))
            {
                point = hit.point;
                if (hit.normal.y >= MinUp) return true;
                distance = Mathf.Max(hit.distance - WallGap, 0f);
            }

            // 壁や空中を見ている時は、その真下に置く
            bool hasFloor = Cast(eyes + forward * distance, Vector3.down, DropDistance, out hit);
            point = hit.point;
            return hasFloor && hit.normal.y >= MinUp;
        }

        private static bool Cast(Vector3 origin, Vector3 direction, float distance, out RaycastHit hit) =>
            Physics.Raycast(origin, direction, out hit, distance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
    }
}
