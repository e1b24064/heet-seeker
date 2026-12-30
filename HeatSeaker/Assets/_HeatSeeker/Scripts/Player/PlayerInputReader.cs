using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.Player
{
    /// <summary>
    /// プレイヤーの入力を読む。キーの割り当てを知っているのはInput Actionsだけで、
    /// 他のクラスは「移動」「走る」といった意味だけを受け取る。
    /// </summary>
    // ホイールの向きを、ほかのクラスより先に読んでおく
    [DefaultExecutionOrder(-50)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string MapName = "Gameplay";
        // 勢いよく回しても、1つずつ持ち替わるようにする（秒）
        private const float WheelInterval = 0.15f;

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
        private InputAction _inventory;
        private InputAction _previousItem;
        private InputAction _nextItem;
        private InputAction _walkAway;
        private InputAction _itemWheel;
        private float _nextWheelTime;

        /// <summary>trueの間は、もがく以外の操作を受け付けない。</summary>
        public bool IsLocked { get; set; }

        /// <summary>メモを読んでいるか。trueの間は、マウスを紙の操作に使うので、見回すこともできない。</summary>
        public bool IsReading { get; set; }

        /// <summary>手のメニューを開いているか。trueの間は、見回すことと持ち替えることしかできない。</summary>
        public bool IsBrowsing { get; set; }

        /// <summary>メモか手のメニューを見ていて、歩くことも物を使うこともできないか。</summary>
        public bool IsLookingAtHands => IsReading || IsBrowsing;

        /// <summary>このフレームで、手のメニューを開くか閉じるキーを押したか。</summary>
        public bool WasInventoryPressed => !IsLocked && !IsReading && _inventory.WasPressedThisFrame();

        /// <summary>このフレームで、手のメニューのまま前か後ろへ歩こうとしたか。左右は持ち替えに使う。</summary>
        public bool WasWalkAwayPressed => _walkAway.WasPressedThisFrame();

        /// <summary>このフレームで、ホイールで持ち替える向き。手前に回すと1で次、奥に回すと-1で前、0なら回していない。</summary>
        public int WheelStep { get; private set; }

        /// <summary>このフレームで、手のメニューで持ち替える向き。1で次、-1で前、0なら押していない。</summary>
        public int ItemStep => _nextItem.WasPressedThisFrame() ? 1 : _previousItem.WasPressedThisFrame() ? -1 : 0;

        /// <summary>このフレームで、メモを閉じるキーを押したか。走るキーでも閉じるので、すぐに逃げられる。</summary>
        public bool WasStopReadingPressed => _run.WasPressedThisFrame() || _use.WasPressedThisFrame();

        private bool IsBusy => IsLocked || IsLookingAtHands;

        /// <summary>移動。xが左右、yが前後。</summary>
        public Vector2 Move => IsBusy ? Vector2.zero : _move.ReadValue<Vector2>();

        /// <summary>このフレームでマウスが動いた量。</summary>
        public Vector2 Look => IsLocked || IsReading ? Vector2.zero : _look.ReadValue<Vector2>();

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
            _inventory = _map.FindAction("Inventory", throwIfNotFound: true);
            _previousItem = _map.FindAction("PreviousItem", throwIfNotFound: true);
            _nextItem = _map.FindAction("NextItem", throwIfNotFound: true);
            _walkAway = _map.FindAction("WalkAway", throwIfNotFound: true);
            _itemWheel = _map.FindAction("ItemWheel", throwIfNotFound: true);
        }

        private void Update() => WheelStep = ReadWheel();

        // ポーズ中は持ち替えない。手のメニューの中では使える
        private int ReadWheel()
        {
            float turned = _itemWheel.ReadValue<float>();
            if (turned == 0f || IsLocked || IsReading || Time.timeScale <= 0f || Time.time < _nextWheelTime) return 0;

            _nextWheelTime = Time.time + WheelInterval;
            return turned < 0f ? 1 : -1;
        }

        /// <summary>このフレームで枠の番号キーを押したか。手のメニューの中でも使える。</summary>
        /// <param name="index">押した枠。0〜2</param>
        public bool TryGetSelectedSlot(out int index)
        {
            for (index = 0; index < _slots.Length; index++)
            {
                if (!IsLocked && !IsReading && _slots[index].WasPressedThisFrame()) return true;
            }
            return false;
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}
