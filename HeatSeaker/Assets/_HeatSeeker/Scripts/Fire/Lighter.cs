using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>
    /// ライター。点いているかどうかだけを受け持つ。
    /// 体温と怪物の知覚は、IsLitを読んで判断する。
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class Lighter : MonoBehaviour
    {
        private Light _light;

        /// <summary>火が点いているか。</summary>
        public bool IsLit { get; private set; }

        private void Awake()
        {
            _light = GetComponent<Light>();
            _light.enabled = false;
        }

        /// <summary>点いていれば消し、消えていれば点ける。</summary>
        public void Toggle() => SetLit(!IsLit);

        /// <summary>火を消す。ほかの物に持ち替えた時などに使う。</summary>
        public void Extinguish() => SetLit(false);

        private void SetLit(bool isLit)
        {
            if (IsLit == isLit) return;

            IsLit = isLit;
            _light.enabled = isLit;
            SoundPlayer.Play(isLit ? SoundNames.LighterOn : SoundNames.LighterOff);
        }

        // コンポーネントを付けた時に、火の明かりの初期値を入れる（エディタだけで呼ばれる）
        private void Reset()
        {
            var lighterLight = GetComponent<Light>();
            lighterLight.type = LightType.Point;
            lighterLight.color = new Color(1f, 0.62f, 0.3f);
            lighterLight.range = 6f;
            lighterLight.intensity = 2f;

            // 影がないと、光が壁を抜けて隣の部屋まで届いてしまう
            lighterLight.shadows = LightShadows.Hard;
            // 壁に寄った時も影が抜けないように、設定できる一番近い距離から影を作る
            lighterLight.shadowNearPlane = 0.1f;
            lighterLight.renderMode = LightRenderMode.ForcePixel;
        }
    }
}
