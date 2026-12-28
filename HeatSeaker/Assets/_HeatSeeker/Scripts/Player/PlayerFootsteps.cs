using HeatSeeker.Audio;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>足音と、しゃがむ時の衣擦れ。実際に進んだ距離で鳴らすので、壁に向かって歩いても鳴らない。</summary>
    [RequireComponent(typeof(PlayerMovement))]
    public sealed class PlayerFootsteps : MonoBehaviour
    {
        [Header("歩幅（m）")]
        [SerializeField, Min(0.1f)] private float _walkStride = 1.05f;
        [SerializeField, Min(0.1f)] private float _runStride = 1.45f;
        [SerializeField, Min(0.1f)] private float _crouchStride = 0.75f;
        [SerializeField, Range(0f, 1f), Tooltip("しゃがんで歩く時の大きさ")] private float _crouchLevel = 0.3f;

        [SerializeField, Tooltip("雪の上を歩いているか。導入の、館の外だけ")] private bool _isOnSnow;

        private readonly StepCounter _steps = new StepCounter();
        private PlayerMovement _movement;
        private Vector3 _lastPosition;
        private bool _wasCrouching;

        private void Awake() => _movement = GetComponent<PlayerMovement>();

        private void Start() => _lastPosition = transform.position;

        private void LateUpdate()
        {
            Vector3 moved = transform.position - _lastPosition;
            _lastPosition = transform.position;
            moved.y = 0f;
            if (_steps.Move(moved.magnitude, Stride())) Step();

            if (_wasCrouching != _movement.IsCrouching) SoundPlayer.Play(SoundNames.Crouch);
            _wasCrouching = _movement.IsCrouching;
        }

        // 毎回、大きさを少し変える
        private void Step() =>
            SoundPlayer.Play(SoundName(), (_movement.IsCrouching ? _crouchLevel : 1f) * Random.Range(0.8f, 1f));

        private float Stride() => _movement.IsCrouching ? _crouchStride : _movement.IsRunning ? _runStride : _walkStride;

        private string SoundName()
        {
            if (_isOnSnow) return _movement.IsRunning ? SoundNames.RunOnSnow : SoundNames.WalkOnSnow;
            // 冷気が入り込むのは、床がコンクリートのガレージだけ
            if (ColdAir.IsFrom(ColdSource.Shutter, transform.position)) return SoundNames.StepOnConcrete;
            return _movement.IsRunning ? SoundNames.RunOnWood : SoundNames.WalkOnWood;
        }
    }
}
