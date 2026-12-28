using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>車を上から見下ろすカメラ。ゆっくり近づきながら、風に少しあおられる。</summary>
    public sealed class OverheadView : MonoBehaviour
    {
        [SerializeField, Tooltip("画面の真ん中に置く場所")] private Vector3 _target = new Vector3(0f, 0f, 10f);
        [SerializeField, Min(0f), Tooltip("近づく速さ（m/秒）")] private float _approachSpeed = 0.16f;
        [SerializeField, Min(0f), Tooltip("これ以上は近づかない（m）")] private float _maxApproach = 6f;
        [SerializeField, Min(0f), Tooltip("風で揺れる大きさ（m）")] private float _sway = 0.25f;

        private Vector3 _start;
        private float _startTime;

        private void Awake()
        {
            _start = transform.localPosition;
            _startTime = Time.time;
        }

        private void LateUpdate()
        {
            float time = Time.time - _startTime;
            float approach = Mathf.Min(time * _approachSpeed, _maxApproach);
            var sway = new Vector3(Mathf.PerlinNoise(time * 0.35f, 0f) - 0.5f, Mathf.PerlinNoise(time * 0.3f, 10f) - 0.5f, 0f);
            transform.localPosition = _start + (_target - _start).normalized * approach + sway * (_sway * 2f);
            transform.localRotation = Quaternion.LookRotation(_target - transform.localPosition);
        }
    }
}
