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
        private InputAction _use;
        private InputAction _struggle;

        /// <summary>trueの間は、もがく以外の操作を受け付けない。</summary>
        public bool IsLocked { get; set; }

        /// <summary>移動。xが左右、yが前後。</summary>
        public Vector2 Move => IsLocked ? Vector2.zero : _move.ReadValue<Vector2>();

        /// <summary>このフレームでマウスが動いた量。</summary>
        public Vector2 Look => IsLocked ? Vector2.zero : _look.ReadValue<Vector2>();

        /// <summary>走るキーを押し続けているか。</summary>
        public bool IsRunHeld => !IsLocked && _run.IsPressed();

        /// <summary>このフレームで使うキーを押したか。押し続けても1回だけ。</summary>
        public bool WasUsePressed => !IsLocked && _use.WasPressedThisFrame();

        /// <summary>このフレームでマウスが動いた量。IsLockedの間も読める。</summary>
        public Vector2 StruggleLook => _look.ReadValue<Vector2>();

        /// <summary>このフレームでもがいたか。IsLockedの間も読める。</summary>
        public bool WasStrugglePressed => _struggle.WasPressedThisFrame();

        private void Awake()
        {
            _map = _controls.FindActionMap(MapName, throwIfNotFound: true);
            _move = _map.FindAction("Move", throwIfNotFound: true);
            _look = _map.FindAction("Look", throwIfNotFound: true);
            _run = _map.FindAction("Run", throwIfNotFound: true);
            _use = _map.FindAction("Use", throwIfNotFound: true);
            _struggle = _map.FindAction("Struggle", throwIfNotFound: true);
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}
