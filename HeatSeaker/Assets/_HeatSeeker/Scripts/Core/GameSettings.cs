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
        private const string LanguageKey = "settings.language";

        private static float? _volume;
        private static float? _sensitivity;
        private static float? _brightness;
        private static GameLanguage? _language;

        /// <summary>音量、マウスの速さ、明るさのどれかが変わった時に呼ばれる。</summary>
        public static event Action Changed;

        /// <summary>言語が変わった時に呼ばれる。</summary>
        public static event Action LanguageChanged;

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

        /// <summary>画面の文章の言語。選ぶまでは、パソコンの言語に合わせる。</summary>
        public static GameLanguage Language
        {
            get
            {
                if (_language == null) _language = (GameLanguage)PlayerPrefs.GetInt(LanguageKey, (int)SystemDefault);
                return _language.Value;
            }
            set
            {
                if (Language == value) return;

                _language = value;
                PlayerPrefs.SetInt(LanguageKey, (int)value);
                LanguageChanged?.Invoke();
            }
        }

        private static GameLanguage SystemDefault =>
            Application.systemLanguage == SystemLanguage.Japanese ? GameLanguage.Japanese : GameLanguage.English;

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
