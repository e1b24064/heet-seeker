using System.Collections.Generic;
using HeatSeeker.Core;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>館の窓。風の音が、どの窓からどれくらい聞こえるかを答える。見た目はシェーダーが描く。</summary>
    public sealed class MansionWindow : MonoBehaviour
    {
        private static readonly List<MansionWindow> Active = new List<MansionWindow>();

        [SerializeField, Tooltip("割れて、吹雪が吹き込んでいるか")] private bool _isBroken;
        [SerializeField, Min(0f), Tooltip("ここまで近づくと、風が一番大きく聞こえる（m）")] private float _near = 1f;
        [SerializeField, Min(0.1f), Tooltip("ここより遠いと、風が聞こえない（m）")] private float _far = 4f;

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        /// <summary>その場所で聞こえる、窓の風の大きさ。0〜1。一番近い窓で決まる。</summary>
        /// <param name="feet">聞く人の足元</param>
        /// <param name="isBroken">割れた窓か、割れていない窓か</param>
        public static float LoudnessAt(Vector3 feet, bool isBroken)
        {
            float loudness = 0f;
            foreach (MansionWindow window in Active)
            {
                if (window._isBroken != isBroken) continue;
                float distance = FloorDistance.Between(window.transform.position, feet);
                loudness = Mathf.Max(loudness, Mathf.InverseLerp(window._far, window._near, distance));
            }
            return loudness;
        }
    }
}
