using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>窓の外の景色に、館の形と、木の並びの種を伝える。館が消える時に、一緒に片付ける。</summary>
    public sealed class WindowScenery : MonoBehaviour
    {
        // 窓の外の、木の並びと山の向き
        private static readonly int Seed = Shader.PropertyToID("_ScenerySeed");
        private static readonly int Footprint = Shader.PropertyToID("_Footprint");
        private static readonly int FootprintArea = Shader.PropertyToID("_FootprintArea");
        // 大きすぎると、シェーダーの計算が粗くなる
        private const int SeedCount = 100;

        private Texture2D _map;

        public void Show(MansionPlan plan, WindowPlan windows)
        {
            var map = new FootprintMap(plan, windows);
            // 値をそのまま計算に使うので、色として扱わせず、ぼかさない
            _map = new Texture2D(map.Area.width, map.Area.height, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp,
            };
            _map.SetPixels32(map.Pixels);
            _map.Apply();

            Vector3 corner = transform.position + new Vector3(map.Area.xMin, 0f, map.Area.yMin) * RoomCatalog.CellSize;
            Shader.SetGlobalFloat(Seed, plan.Seed % SeedCount + 0.3f);
            Shader.SetGlobalTexture(Footprint, _map);
            Shader.SetGlobalVector(FootprintArea, new Vector4(corner.x, corner.z, map.Area.width, map.Area.height));
        }

        private void OnDestroy()
        {
            // 大きさが0なら、館はないものとして描く
            Shader.SetGlobalVector(FootprintArea, Vector4.zero);
            Destroy(_map);
        }
    }
}
