using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.Player
{
    /// <summary>
    /// プレイヤーの入力を読む。キーの割り当てを知っているのはInput Actionsだけで、
    /// 他のクラスは「移動」「走る」といった意味だけを受け取る。
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string MapName = "Gameplay";

        [SerializeField, Tooltip("HeatSeekerControls を入れる")]
        private InputActionAsset _controls;

        private InputActionMap _map;
        private InputAction _move;
        private InputAction _look;
        private InputAction _run;

        /// <summary>移動。xが左右、yが前後。</summary>
        public Vector2 Move => _move.ReadValue<Vector2>();

        /// <summary>このフレームでマウスが動いた量。</summary>
        public Vector2 Look => _look.ReadValue<Vector2>();

        /// <summary>走るキーを押し続けているか。</summary>
        public bool IsRunHeld => _run.IsPressed();

        private void Awake()
        {
            _map = _controls.FindActionMap(MapName, throwIfNotFound: true);
            _move = _map.FindAction("Move", throwIfNotFound: true);
            _look = _map.FindAction("Look", throwIfNotFound: true);
            _run = _map.FindAction("Run", throwIfNotFound: true);
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}
