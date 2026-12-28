using HeatSeeker.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 助手席から見る視点。道か、運転している人を見る。その向きから少しだけ、マウスで見回せる。
    /// </summary>
    public sealed class PassengerView : MonoBehaviour
    {
        [SerializeField, Tooltip("揺れを伝えてもらう車")] private CarRide _ride;
        [SerializeField, Tooltip("運転している人を見る時の、画面の真ん中")] private Transform _driver;
        [SerializeField, Tooltip("道を見ている時の向き（上下、左右）")] private Vector2 _roadAngles = new Vector2(5f, -3f);
        [SerializeField, Min(0.01f), Tooltip("向きを変えるのにかかる秒数の目安")] private float _turnSeconds = 0.75f;

        [Header("マウスで見回す")]
        [SerializeField, Min(0f)] private float _sensitivity = 0.06f;
        [SerializeField, Tooltip("見回せる角度（上下、左右）")] private Vector2 _maxOffset = new Vector2(14f, 30f);

        private Vector3 _restPosition;
        private Vector2 _angles;
        private Vector2 _speed;
        private Vector2 _offset;
        private float _lag;
        private bool _isLookingAtDriver;

        private void Awake()
        {
            _restPosition = transform.localPosition;
            _angles = _roadAngles;
        }

        public void LookAtRoad() => _isLookingAtDriver = false;

        public void LookAtDriver() => _isLookingAtDriver = true;

        private void LateUpdate()
        {
            Vector2 target = _isLookingAtDriver ? AnglesTo(_driver) : _roadAngles;
            _angles.x = Mathf.SmoothDampAngle(_angles.x, target.x, ref _speed.x, _turnSeconds);
            _angles.y = Mathf.SmoothDampAngle(_angles.y, target.y, ref _speed.y, _turnSeconds);

            if (Mouse.current != null)
            {
                Vector2 moved = Mouse.current.delta.ReadValue() * (_sensitivity * GameSettings.Sensitivity);
                _offset.x = Mathf.Clamp(_offset.x - moved.y, -_maxOffset.x, _maxOffset.x);
                _offset.y = Mathf.Clamp(_offset.y + moved.x, -_maxOffset.y, _maxOffset.y);
            }

            // 車が跳ねても、頭は少し遅れて付いていく
            _lag = Mathf.Lerp(_lag, _ride.Lift, 1f - Mathf.Exp(-9f * Time.deltaTime));
            transform.localPosition = _restPosition + Vector3.up * ((_lag - _ride.Lift) * 0.7f);
            transform.localRotation = Quaternion.Euler(_angles.x + _offset.x - _lag * 60f, _angles.y + _offset.y, 0f);
        }

        // 車の中での向きを出す。車が揺れても、狙いは揺れない
        private Vector2 AnglesTo(Transform target)
        {
            Vector3 direction = transform.parent.InverseTransformPoint(target.position) - _restPosition;
            float flat = new Vector2(direction.x, direction.z).magnitude;
            return new Vector2(-Mathf.Atan2(direction.y, flat) * Mathf.Rad2Deg, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
        }
    }
}
