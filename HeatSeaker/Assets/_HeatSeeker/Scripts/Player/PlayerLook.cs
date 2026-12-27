using HeatSeeker.Core;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// マウスでの視点。左右は体ごと、上下はカメラだけを回す。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField, Tooltip("Playerの子にしたMain Cameraを入れる")]
        private Transform _camera;
        [SerializeField, Min(0f), Tooltip("マウスを1動かした時に回る角度")]
        private float _sensitivity = 0.1f;
        [SerializeField, Range(0f, 89f), Tooltip("上下に向ける角度の限界")]
        private float _maxPitch = 80f;

        private PlayerInputReader _input;
        private float _pitch;

        /// <summary>今向いている方向。カメラの揺れは含まない。</summary>
        public Quaternion ViewRotation => transform.rotation * Quaternion.Euler(_pitch, 0f, 0f);

        private void Awake() => _input = GetComponent<PlayerInputReader>();

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            // マウスの値は「このフレームで動いた量」なので、deltaTimeは掛けない
            Vector2 look = _input.Look * (_sensitivity * GameSettings.Sensitivity);

            transform.Rotate(0f, look.x, 0f);

            SetPitch(_pitch - look.y);
        }

        /// <summary>その場所の方へ、視点を少しずつ向ける。</summary>
        /// <param name="maxDegrees">今回動かしてよい角度</param>
        public void TurnTo(Vector3 point, float maxDegrees)
        {
            Vector3 direction = point - _camera.position;
            var flat = new Vector3(direction.x, 0f, direction.z);
            if (flat.sqrMagnitude < 0.0001f) return;

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(flat), maxDegrees);
            float pitch = -Mathf.Atan2(direction.y, flat.magnitude) * Mathf.Rad2Deg;
            SetPitch(Mathf.MoveTowards(_pitch, pitch, maxDegrees));
        }

        private void SetPitch(float pitch)
        {
            _pitch = Mathf.Clamp(pitch, -_maxPitch, _maxPitch);
            _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}
