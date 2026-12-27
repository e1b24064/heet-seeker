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
            Vector2 look = _input.Look * _sensitivity;

            transform.Rotate(0f, look.x, 0f);

            _pitch = Mathf.Clamp(_pitch - look.y, -_maxPitch, _maxPitch);
            _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}
