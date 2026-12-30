using System.Linq;
using UnityEngine.InputSystem;

namespace HeatSeeker.Core
{
    /// <summary>「どれかのキーを押す」の判定。</summary>
    public static class AnyPress
    {
        /// <summary>どれかのキーかマウスのボタンが、今押されたばかりか。</summary>
        public static bool WasPressedThisFrame => WasKeyPressed(Keyboard.current) || WasButtonPressed(Mouse.current);

        // anyKeyは、何かを押したままだと、別のキーを押しても反応しない。1つずつ見る
        private static bool WasKeyPressed(Keyboard keyboard) =>
            keyboard != null && keyboard.allKeys.Any(key => key != null && key.wasPressedThisFrame);

        private static bool WasButtonPressed(Mouse mouse) =>
            mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame);
    }
}
