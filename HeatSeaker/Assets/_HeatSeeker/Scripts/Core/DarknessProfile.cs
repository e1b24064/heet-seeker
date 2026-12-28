using UnityEngine;

namespace HeatSeeker.Core
{
    /// <summary>
    /// 火を消した時の暗さ。Play中に変えた値も、そのまま残る。
    /// </summary>
    [CreateAssetMenu(menuName = "HeatSeeker/Darkness Profile", fileName = "DarknessProfile")]
    public sealed class DarknessProfile : ScriptableObject
    {
        [SerializeField, Range(0f, 3f), Tooltip("全体の明るさ。まずこれだけを動かして探す")]
        private float _brightness = 1f;

        [Header("面の向きごとの色（向きで差を付けると、形が分かる）")]
        [SerializeField, Tooltip("上を向いた面。床や机の上")]
        private Color _up = new Color(0.20f, 0.24f, 0.34f);
        [SerializeField, Tooltip("横を向いた面。壁")]
        private Color _side = new Color(0.08f, 0.10f, 0.15f);
        [SerializeField, Tooltip("下を向いた面。天井")]
        private Color _down = new Color(0.02f, 0.025f, 0.04f);

        [Header("闇（m）")]
        [SerializeField, Min(0f), Tooltip("ここから先が、だんだん見えなくなる")]
        private float _fadeStart = 2f;
        [SerializeField, Min(0f), Tooltip("ここから先は何も見えない")]
        private float _fadeEnd = 9f;
        [SerializeField, Tooltip("見えなくなった先の色")]
        private Color _fadeColor = Color.black;

        /// <summary>今開いているシーンに、この暗さを反映する。</summary>
        public void Apply()
        {
            float brightness = _brightness * GameSettings.Brightness;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = _up * brightness;
            RenderSettings.ambientEquatorColor = _side * brightness;
            RenderSettings.ambientGroundColor = _down * brightness;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = _fadeColor;
            RenderSettings.fogStartDistance = _fadeStart;
            RenderSettings.fogEndDistance = Mathf.Max(_fadeEnd, _fadeStart + 0.01f);
        }
    }
}
