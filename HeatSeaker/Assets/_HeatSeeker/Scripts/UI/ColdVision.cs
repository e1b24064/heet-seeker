using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 冷えるほど、画面を青く、狭くし、端から霜で覆う。Main Cameraに付ける。
    /// 画質を落とすPSXの効果より上に置き、霜も一緒に粗く見せる。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class ColdVision : MonoBehaviour
    {
        private static readonly int FrostTexture = Shader.PropertyToID("_FrostTex");
        private static readonly int Tint = Shader.PropertyToID("_Tint");
        private static readonly int Narrowing = Shader.PropertyToID("_Narrowing");
        private static readonly int Frost = Shader.PropertyToID("_Frost");

        [SerializeField] private PlayerChill _chill;
        [SerializeField] private Shader _shader;
        [SerializeField] private Texture2D _frost;

        private Material _material;

        private void Awake()
        {
            _material = new Material(_shader);
            _material.SetTexture(FrostTexture, _frost);
        }

        private void OnDestroy() => Destroy(_material);

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            ColdSymptoms symptoms = _chill.Current;
            _material.SetFloat(Tint, symptoms.Tint);
            _material.SetFloat(Narrowing, symptoms.Narrowing);
            _material.SetFloat(Frost, symptoms.Frost);
            Graphics.Blit(source, destination, _material);
        }
    }
}
