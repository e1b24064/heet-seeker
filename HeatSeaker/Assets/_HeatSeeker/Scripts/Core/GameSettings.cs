using System;
using UnityEngine;

namespace HeatSeeker.Core
{
    /// <summary>遊ぶ人が変えられる設定。変えるとすぐに保存し、次に起動した時も残る。</summary>
    public static class GameSettings
    {
        public const float MinSensitivity = 0.2f;
        public const float MaxSensitivity = 3f;
        // 明るくしすぎると、火を点けなくても遊べてしまう
        public const float MinBrightness = 0.3f;
        public const float MaxBrightness = 1.1f;
        // つまみの真ん中を、遊んでほしい暗さにする
        private const float DefaultBrightness = (MinBrightness + MaxBrightness) / 2f;

        private const string VolumeKey = "settings.volume";
        private const string SensitivityKey = "settings.sensitivity";
        private const string BrightnessKey = "settings.brightness";

        private static float? _volume;
        private static float? _sensitivity;
        private static float? _brightness;

        /// <summary>どれかが変わった時に呼ばれる。</summary>
        public static event Action Changed;

        /// <summary>全体の音量。0〜1。</summary>
        public static float Volume
        {
            get => Read(ref _volume, VolumeKey, 0f, 1f);
            set => Write(ref _volume, VolumeKey, value, 0f, 1f);
        }

        /// <summary>マウスの速さの倍率。</summary>
        public static float Sensitivity
        {
            get => Read(ref _sensitivity, SensitivityKey, MinSensitivity, MaxSensitivity);
            set => Write(ref _sensitivity, SensitivityKey, value, MinSensitivity, MaxSensitivity);
        }

        /// <summary>火を消した時の明るさの倍率。</summary>
        public static float Brightness
        {
            get => Read(ref _brightness, BrightnessKey, MinBrightness, MaxBrightness, DefaultBrightness);
            set => Write(ref _brightness, BrightnessKey, value, MinBrightness, MaxBrightness);
        }

        // 毎フレーム読まれるので、保存先から読むのは初めの1回だけにする
        private static float Read(ref float? cache, string key, float min, float max, float initial = 1f)
        {
            if (cache == null) cache = Mathf.Clamp(PlayerPrefs.GetFloat(key, initial), min, max);
            return cache.Value;
        }

        private static void Write(ref float? cache, string key, float value, float min, float max)
        {
            cache = Mathf.Clamp(value, min, max);
            PlayerPrefs.SetFloat(key, cache.Value);
            Changed?.Invoke();
        }
    }
}
