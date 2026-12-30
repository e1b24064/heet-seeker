using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 歩き、走り、しゃがみ。体温が下がっても、捕まった後でも、速さは変えない。
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        // 接地中も下へ押しておかないと、階段を走って下りる時に地面から離れてしまう
        private const float GroundedFallSpeed = -4f;

        [Header("速さ（m/秒）")]
        [SerializeField, Min(0f)] private float _walkSpeed = 2f;
        [SerializeField, Min(0f)] private float _runSpeed = 4f;

        [Header("スタミナ")]
        [SerializeField, Min(0.1f), Tooltip("走り続けて空になるまでの秒数")]
        private float _secondsToEmpty = 5f;
        [SerializeField, Min(0.1f), Tooltip("空から満タンに戻るまでの秒数")]
        private float _secondsToFull = 8f;
        [SerializeField, Range(0f, 1f), Tooltip("使い切った後、ここまで戻るとまた走れる")]
        private float _resumeRatio = 0.3f;

        [Header("しゃがむ")]
        [SerializeField, Min(0f), Tooltip("しゃがんで歩く速さ（m/秒）")] private float _crouchSpeed = 1f;
        [SerializeField, Min(0.6f), Tooltip("しゃがんだ時の背の高さ（m）")] private float _crouchHeight = 0.9f;
        [SerializeField, Min(0.01f), Tooltip("しゃがむのと、立つのにかかる秒数")] private float _crouchSeconds = 0.25f;

        private CharacterController _controller;
        private PlayerInputReader _input;
        private Stamina _stamina;
        private float _fallSpeed;
        private float _standHeight;

        /// <summary>スタミナの残り。0〜1。息切れの音などで使う。</summary>
        public float StaminaRatio => _stamina.Ratio;

        /// <summary>スタミナを使い切って、まだ走れないか。</summary>
        public bool IsExhausted => _stamina.IsExhausted;

        /// <summary>走ってもスタミナが減らない、残りの秒数。0なら、いつも通り減る。</summary>
        public float StaminaKeptSeconds => _stamina.KeptSeconds;

        /// <summary>今、実際に走っているか。</summary>
        public bool IsRunning { get; private set; }

        /// <summary>しゃがんでいるか。</summary>
        public bool IsCrouching { get; private set; }

        /// <summary>しゃがんだことで、目が下がっている距離（m）。</summary>
        public float EyeDrop => _standHeight - _controller.height;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputReader>();
            _standHeight = _controller.height;
            _stamina = new Stamina(_secondsToEmpty, _secondsToFull, _resumeRatio);
        }

        private void Update()
        {
            // 斜め移動だけ速くならないように、長さを1までにする
            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);
            bool isMoving = move.sqrMagnitude > 0f;

            // 走ろうとすると立ち上がる。逃げる時に、立つ操作を忘れて遅いままにならないようにする
            bool wantsToRun = isMoving && _input.IsRunHeld;
            if (wantsToRun) StandUp();
            else if (_input.WasCrouchPressed) IsCrouching = !IsCrouching;
            UpdateHeight();

            IsRunning = _stamina.Tick(wantsToRun, Time.deltaTime);

            float speed = IsCrouching ? _crouchSpeed : IsRunning ? _runSpeed : _walkSpeed;
            Vector3 velocity = (transform.right * move.x + transform.forward * move.y) * speed;

            _fallSpeed = _controller.isGrounded
                ? GroundedFallSpeed
                : _fallSpeed + Physics.gravity.y * Time.deltaTime;
            velocity.y = _fallSpeed;

            _controller.Move(velocity * Time.deltaTime);
        }

        /// <summary>スタミナを満タンに戻し、しばらく減らないようにする。</summary>
        public void KeepStamina(float seconds) => _stamina.Keep(seconds);

        /// <summary>立ち上がる。</summary>
        public void StandUp() => IsCrouching = false;

        // 足元の位置は変えずに、背だけを変える
        private void UpdateHeight()
        {
            float target = IsCrouching ? _crouchHeight : _standHeight;
            float step = (_standHeight - _crouchHeight) / _crouchSeconds * Time.deltaTime;
            _controller.height = Mathf.MoveTowards(_controller.height, target, step);
            _controller.center = new Vector3(0f, _controller.height / 2f, 0f);
        }

        // コンポーネントを付けた時に、人の大きさを自動で入れる（エディタだけで呼ばれる）
        private void Reset()
        {
            var controller = GetComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.3f;
            controller.skinWidth = 0.03f;
            controller.minMoveDistance = 0f;
        }
    }
}
