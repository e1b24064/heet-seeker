#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.Core
{
    /// <summary>
    /// 開発用の文字（Guestとの距離、シード値、キーの一覧など）を、出すか隠すか。F7で切り替える。
    /// どのシーンでも自分で現れ、選んだ方を次の再生でも覚えている。完成版のビルドには入らない。
    /// </summary>
    public sealed class DebugOverlay : MonoBehaviour
    {
        private const string SettingKey = "debug.overlay";

        private static bool _isVisible;

        /// <summary>開発用の文字を出すか。</summary>
        public static bool IsVisible
        {
            get => _isVisible;
            set
            {
                _isVisible = value;
                PlayerPrefs.SetInt(SettingKey, value ? 1 : 0);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Appear()
        {
            _isVisible = PlayerPrefs.GetInt(SettingKey, 0) == 1;
            DontDestroyOnLoad(new GameObject("DebugOverlay").AddComponent<DebugOverlay>().gameObject);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f7Key.wasPressedThisFrame) IsVisible = !IsVisible;
        }
    }
}
#endif
