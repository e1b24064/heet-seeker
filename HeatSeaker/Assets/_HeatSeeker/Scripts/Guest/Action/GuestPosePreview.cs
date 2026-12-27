using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 動きを見比べるための確認用。1〜4で切り替え、歩く動きの時はtargetへまっすぐ向かう。
    /// 本物の行動（#10）ができたら消す。
    /// </summary>
    [RequireComponent(typeof(GuestAnimation), typeof(GuestHead))]
    public sealed class GuestPosePreview : MonoBehaviour
    {
        [SerializeField, Tooltip("向かう相手。Playerを入れる")]
        private Transform _target;
        [SerializeField, Min(0f)] private float _glideSpeed = 1.1f;
        [SerializeField, Min(0f)] private float _chaseSpeed = 3.4f;
        [SerializeField, Min(0f), Tooltip("ここまで近づいたら、始めの場所に戻る")]
        private float _stopDistance = 0.8f;
        [SerializeField, Min(0f), Tooltip("顔が裂けてから、走り出すまでの秒数")]
        private float _revealSeconds = 0.8f;

        private GuestAnimation _animation;
        private GuestHead _head;
        private Vector3 _startPosition;
        private float _chaseStartTime = float.PositiveInfinity;

        private void Awake()
        {
            _animation = GetComponent<GuestAnimation>();
            _head = GetComponent<GuestHead>();
            _startPosition = transform.position;
        }

        private void Update()
        {
            ReadKeys();
            if (Time.time >= _chaseStartTime)
            {
                _chaseStartTime = float.PositiveInfinity;
                _animation.Play(GuestPose.Chase);
            }
            Approach();
        }

        private void ReadKeys()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.digit1Key.wasPressedThisFrame) Restart(GuestPose.Stand);
            if (keyboard.digit2Key.wasPressedThisFrame) Restart(GuestPose.Glide);
            if (keyboard.digit3Key.wasPressedThisFrame) Restart(GuestPose.WarmHands);
            if (keyboard.digit4Key.wasPressedThisFrame) RevealAndChase();
        }

        private void Restart(GuestPose pose)
        {
            transform.position = _startPosition;
            _chaseStartTime = float.PositiveInfinity;
            _head.SetTorn(false);
            _animation.Play(pose);
        }

        // 立ち止まったまま顔だけが裂け、少し間を置いてから走り出す
        private void RevealAndChase()
        {
            Restart(GuestPose.Stand);
            _head.SetTorn(true);
            _chaseStartTime = Time.time + _revealSeconds;
        }

        private void Approach()
        {
            float speed = SpeedOf(_animation.Current);
            if (speed <= 0f || _target == null) return;

            Vector3 toTarget = _target.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude <= _stopDistance)
            {
                transform.position = _startPosition;
                return;
            }

            transform.rotation = Quaternion.LookRotation(toTarget);
            transform.position += toTarget.normalized * (speed * Time.deltaTime);
        }

        private float SpeedOf(GuestPose pose)
        {
            switch (pose)
            {
                case GuestPose.Glide: return _glideSpeed;
                case GuestPose.Chase: return _chaseSpeed;
                default: return 0f;
            }
        }
    }
}
