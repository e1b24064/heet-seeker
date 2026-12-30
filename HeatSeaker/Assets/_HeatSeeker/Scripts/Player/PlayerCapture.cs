using System;
using HeatSeeker.Core;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 捕まっている間のPlayer。歩けなくなり、のけぞりながら抵抗する体の動きを、カメラで見せる。
    /// 視点を動かして顔を背けようとしても、引き戻される。誰に捕まったかは知らない。
    /// </summary>
    // Guestが頭を置く（GuestHead）より先に、カメラを動かしておく
    [DefaultExecutionOrder(-3)]
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerLook), typeof(PlayerTemperature))]
    [RequireComponent(typeof(PlayerMovement))]
    public sealed class PlayerCapture : MonoBehaviour
    {
        // 後ろの壁に、カメラがめり込まない範囲
        private const float MaxBack = 0.24f;

        [SerializeField, Tooltip("Playerの子にしたMain Cameraを入れる")]
        private Transform _eyes;

        [Header("のけぞる（迫られるほど大きくなる）")]
        [SerializeField, Range(0f, 0.2f), Tooltip("後ろへ下がる距離（m）")] private float _leanBack = 0.14f;
        [SerializeField, Range(0f, 0.3f), Tooltip("腰が落ちる距離（m）")] private float _leanDown = 0.1f;
        [SerializeField, Range(0f, 30f), Tooltip("上を向く角度（度）")] private float _leanPitch = 9f;
        [SerializeField, Range(0f, 30f), Tooltip("横へ傾く角度（度）")] private float _leanRoll = 9f;

        [Header("払う")]
        [SerializeField, Range(0f, 40f), Tooltip("体をひねる角度（度）")] private float _swingYaw = 13f;
        [SerializeField, Range(0f, 40f), Tooltip("体が傾く角度（度）")] private float _swingRoll = 11f;
        [SerializeField, Range(0f, 0.15f), Tooltip("体が横へ動く距離（m）")] private float _swingAside = 0.06f;

        [Header("顔を背ける")]
        [SerializeField, Range(0f, 60f), Tooltip("マウスで背けられる角度（度）")] private float _maxTurnAway = 28f;
        [SerializeField, Min(0f), Tooltip("引き戻される速さ。大きいほどすぐ戻される")] private float _pullBack = 3.5f;
        [SerializeField, Min(0f), Tooltip("マウスを1動かした時に回る角度")] private float _sensitivity = 0.1f;

        [Header("震えと息")]
        [SerializeField, Range(0f, 10f), Tooltip("震えの大きさ（度）。迫られると2倍になる")] private float _tremble = 1.1f;
        [SerializeField, Range(0f, 5f), Tooltip("息で上下する角度（度）")] private float _breath = 1.4f;

        private readonly Spring _swing = new Spring(frequency: 2.6f, damping: 0.4f);
        private readonly Spring _recoil = new Spring(frequency: 2.2f, damping: 0.5f);

        private PlayerInputReader _input;
        private PlayerLook _look;
        private PlayerTemperature _temperature;
        private PlayerMovement _movement;
        private Vector3 _standPosition;
        private Vector2 _turnedAway;
        private float _pressure;
        private float _lean;
        private float _weight;

        /// <summary>払いが届いた時。飛びつかれている間や、力尽きた後に押しても起きない。</summary>
        public event Action Swatted;

        /// <summary>捕まった時。</summary>
        public event Action Caught;

        /// <summary>振り払って、自由になった時。死んだ時や、脱出した時は呼ばれない。</summary>
        public event Action BrokeFree;

        /// <summary>捕まっているか。</summary>
        public bool IsCaught { get; private set; }

        /// <summary>このフレームで払ったか。</summary>
        public bool HasPushed => IsCaught && _input.WasStrugglePressed;

        /// <summary>今の体温。0〜100。</summary>
        public float Percent => _temperature.Percent;

        public bool IsFrozen => _temperature.IsFrozen;

        /// <summary>体温を吸われている強さ。0〜1。0なら吸われていない。画面と音で使う。</summary>
        public float Suction { get; private set; }

        /// <summary>頭の位置。のけぞりは含み、震えやひねりは含まない。顔を置く時の基準にする。</summary>
        public Vector3 HeadPosition => transform.TransformPoint(RestPosition + LeanOffset);

        /// <summary>頭が向かされている方向。震えやひねりは含まない。</summary>
        public Quaternion HeadRotation => _look.ViewRotation;

        // のけぞる前の目の位置。しゃがんでいる分だけ低い
        private Vector3 RestPosition => _standPosition + Vector3.down * _movement.EyeDrop;

        private Vector3 LeanOffset => new Vector3(0f, -_leanDown, -_leanBack) * _lean;

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _look = GetComponent<PlayerLook>();
            _temperature = GetComponent<PlayerTemperature>();
            _movement = GetComponent<PlayerMovement>();
            _standPosition = _eyes.localPosition;
        }

        public void Begin()
        {
            IsCaught = true;
            _input.IsLocked = true;
            // しゃがんでいても、つかまれて引き起こされる
            _movement.StandUp();
            _turnedAway = Vector2.zero;
            _pressure = 0f;
            Caught?.Invoke();
        }

        /// <summary>振り払った。剥がれた勢いで、頭が後ろへ跳ねる。</summary>
        public void BreakFree()
        {
            Recoil(1f);
            BrokeFree?.Invoke();
        }

        public void End()
        {
            IsCaught = false;
            StopDrain();
            _input.IsLocked = false;
            _pressure = 0f;
        }

        /// <summary>体温を奪う。</summary>
        /// <param name="percent">奪う量（%）</param>
        /// <param name="closeness">口の近さ。0〜1</param>
        public void Drain(float percent, float closeness)
        {
            _temperature.Change(-percent);
            // 口が遠い時も、吸われていることは分かるようにする
            Suction = Mathf.Lerp(0.45f, 1f, closeness);
        }

        /// <summary>体温を奪うのをやめる。</summary>
        public void StopDrain() => Suction = 0f;

        /// <summary>どれだけ迫られているか。0〜1。大きいほど、のけぞって激しく震える。</summary>
        public void SetPressure(float pressure) => _pressure = pressure;

        /// <summary>手で払って、体ごとひねる。</summary>
        /// <param name="side">1で右、-1で左へひねる</param>
        public void Swing(float side)
        {
            _swing.Kick(side);
            Swatted?.Invoke();
        }

        /// <summary>ぶつかられて、頭が後ろへ跳ねる。</summary>
        public void Recoil(float strength) => _recoil.Kick(strength);

        /// <summary>頭を、その場所へ向けさせる。</summary>
        public void TurnTo(Vector3 point, float maxDegrees)
        {
            // カメラは揺れているので、揺れる前の位置から見た方向を使う
            _look.TurnTo(point + _eyes.position - HeadPosition, maxDegrees);
        }

        private void LateUpdate()
        {
            // 離された後も急に止まらず、少しずつ普段の姿勢に戻る
            _weight = Mathf.MoveTowards(_weight, IsCaught ? 1f : 0f, Time.deltaTime / (IsCaught ? 0.15f : 0.6f));
            _lean = Mathf.Lerp(_lean, _pressure, 1f - Mathf.Exp(-5f * Time.deltaTime));
            _swing.Tick(Time.deltaTime);
            _recoil.Tick(Time.deltaTime);
            if (_weight <= 0f)
            {
                _eyes.localPosition = RestPosition;
                return;
            }

            UpdateTurnedAway();
            MoveEyes();
        }

        // マウスで顔を背けられるが、手を止めると引き戻される
        private void UpdateTurnedAway()
        {
            Vector2 look = IsCaught ? _input.StruggleLook * (_sensitivity * GameSettings.Sensitivity) : Vector2.zero;
            _turnedAway = Vector2.ClampMagnitude(_turnedAway + look, _maxTurnAway);
            _turnedAway *= Mathf.Exp(-_pullBack * Time.deltaTime);
        }

        private void MoveEyes()
        {
            float swing = _swing.Value;
            float recoil = _recoil.Value;
            float breath = Mathf.Sin(Time.time * 8f);
            float tremble = _tremble * (1f + _pressure);

            Vector3 offset = LeanOffset + new Vector3(swing * _swingAside, breath * 0.006f, -recoil * 0.09f);
            offset.z = Mathf.Max(offset.z, -MaxBack);
            _eyes.localPosition = RestPosition + offset * _weight;

            // 向きはPlayerLookが毎フレーム決め直すので、ここで足しても積み重ならない
            float pitch = -_turnedAway.y - _leanPitch * _lean - recoil * 12f + breath * _breath + Noise(0.3f) * tremble;
            float yaw = _turnedAway.x + swing * _swingYaw + Noise(5.3f) * tremble;
            float roll = _leanRoll * _lean - swing * _swingRoll + Noise(9.3f) * tremble;
            _eyes.localRotation *= Quaternion.Euler(pitch * _weight, yaw * _weight, roll * _weight);
        }

        private static float Noise(float seed) => Mathf.PerlinNoise(seed, Time.time * 7f) * 2f - 1f;

        // コンポーネントを付けた時に、カメラを探して入れる（エディタだけで呼ばれる）
        private void Reset()
        {
            var view = GetComponentInChildren<Camera>();
            if (view != null) _eyes = view.transform;
        }

        /// <summary>はじくと揺れて、だんだん0に戻る値。</summary>
        private sealed class Spring
        {
            private const float MaxStep = 1f / 120f;

            private readonly float _angular;
            private readonly float _damping;
            private float _velocity;

            public float Value { get; private set; }

            /// <param name="frequency">1秒に揺れる回数</param>
            /// <param name="damping">揺れの収まりやすさ。1で揺れずに戻る</param>
            public Spring(float frequency, float damping)
            {
                _angular = frequency * 2f * Mathf.PI;
                _damping = damping;
            }

            /// <summary>はじく。strengthが1なら、おおよそ1まで振れる。</summary>
            public void Kick(float strength) => _velocity = strength * _angular * 1.6f;

            public void Tick(float deltaTime)
            {
                // コマ落ちした時に、揺れが大きくなり続けないように細かく進める
                while (deltaTime > 0f)
                {
                    float step = Mathf.Min(deltaTime, MaxStep);
                    _velocity += (-_angular * _angular * Value - 2f * _damping * _angular * _velocity) * step;
                    Value += _velocity * step;
                    deltaTime -= step;
                }
            }
        }
    }
}
