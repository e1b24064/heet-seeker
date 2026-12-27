using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 歩きと走り。体温が下がっても、捕まった後でも、速さは変えない。
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        // 接地中も少し下へ押しておかないと、段差や坂で地面から離れてしまう
        private const float GroundedFallSpeed = -2f;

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

        private CharacterController _controller;
        private PlayerInputReader _input;
        private Stamina _stamina;
        private float _fallSpeed;

        /// <summary>スタミナの残り。0〜1。息切れの音などで使う。</summary>
        public float StaminaRatio => _stamina.Ratio;

        /// <summary>今、実際に走っているか。</summary>
        public bool IsRunning { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputReader>();
            _stamina = new Stamina(_secondsToEmpty, _secondsToFull, _resumeRatio);
        }

        private void Update()
        {
            // 斜め移動だけ速くならないように、長さを1までにする
            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);
            bool isMoving = move.sqrMagnitude > 0f;

            IsRunning = _stamina.Tick(isMoving && _input.IsRunHeld, Time.deltaTime);

            float speed = IsRunning ? _runSpeed : _walkSpeed;
            Vector3 velocity = (transform.right * move.x + transform.forward * move.y) * speed;

            _fallSpeed = _controller.isGrounded
                ? GroundedFallSpeed
                : _fallSpeed + Physics.gravity.y * Time.deltaTime;
            velocity.y = _fallSpeed;

            _controller.Move(velocity * Time.deltaTime);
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
