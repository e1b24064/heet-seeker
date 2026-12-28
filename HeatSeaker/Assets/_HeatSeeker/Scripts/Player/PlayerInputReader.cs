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
        private InputAction _crouch;
        private InputAction _use;
        private InputAction _place;
        private InputAction[] _slots;
        private InputAction _struggle;

        /// <summary>trueの間は、もがく以外の操作を受け付けない。</summary>
        public bool IsLocked { get; set; }

        /// <summary>メモを読んでいるか。trueの間は、見回すことしかできない。</summary>
        public bool IsReading { get; set; }

        /// <summary>このフレームで、メモを閉じるキーを押したか。歩き出しても閉じるので、すぐに逃げられる。</summary>
        public bool WasStopReadingPressed => _move.WasPressedThisFrame() || _use.WasPressedThisFrame();

        private bool IsBusy => IsLocked || IsReading;

        /// <summary>移動。xが左右、yが前後。</summary>
        public Vector2 Move => IsBusy ? Vector2.zero : _move.ReadValue<Vector2>();

        /// <summary>このフレームでマウスが動いた量。</summary>
        public Vector2 Look => IsLocked ? Vector2.zero : _look.ReadValue<Vector2>();

        /// <summary>走るキーを押し続けているか。</summary>
        public bool IsRunHeld => !IsBusy && _run.IsPressed();

        /// <summary>このフレームでしゃがむキーを押したか。</summary>
        public bool WasCrouchPressed => !IsBusy && _crouch.WasPressedThisFrame();

        /// <summary>このフレームで使うキーを押したか。押し続けても1回だけ。</summary>
        public bool WasUsePressed => !IsBusy && _use.WasPressedThisFrame();

        /// <summary>使うキーを押し続けているか。押したフレームも含む。</summary>
        public bool IsUseHeld => !IsBusy && _use.IsPressed();

        /// <summary>このフレームで置くキーを押したか。</summary>
        public bool WasPlacePressed => !IsBusy && _place.WasPressedThisFrame();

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
            _crouch = _map.FindAction("Crouch", throwIfNotFound: true);
            _use = _map.FindAction("Use", throwIfNotFound: true);
            _place = _map.FindAction("Place", throwIfNotFound: true);
            _slots = new[]
            {
                _map.FindAction("Slot1", throwIfNotFound: true),
                _map.FindAction("Slot2", throwIfNotFound: true),
                _map.FindAction("Slot3", throwIfNotFound: true),
            };
            _struggle = _map.FindAction("Struggle", throwIfNotFound: true);
        }

        /// <summary>このフレームで枠の番号キーを押したか。</summary>
        /// <param name="index">押した枠。0〜2</param>
        public bool TryGetSelectedSlot(out int index)
        {
            for (index = 0; index < _slots.Length; index++)
            {
                if (!IsBusy && _slots[index].WasPressedThisFrame()) return true;
            }
            return false;
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}
