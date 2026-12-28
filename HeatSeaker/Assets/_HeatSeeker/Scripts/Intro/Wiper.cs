using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>フロントガラスのワイパー。車の中の音（Intro_Car）に入っている、拭く音の間隔に合わせてある。</summary>
    public sealed class Wiper : MonoBehaviour
    {
        // 1回拭くのに0.55秒かけ、1秒ごとに向きが変わる
        private const float Interval = 1f;
        private const float SweepSeconds = 0.55f;
        private const float FirstSweep = 0.3f;

        [SerializeField, Tooltip("拭く角度")] private float _angle = 98f;

        private Quaternion _rest;
        private float _startTime;

        private void Awake()
        {
            _rest = transform.localRotation;
            _startTime = Time.time;
        }

        private void Update()
        {
            float time = Time.time - _startTime - FirstSweep;
            int count = Mathf.FloorToInt(time / Interval);
            float raised = Mathf.SmoothStep(0f, 1f, (time - count * Interval) / SweepSeconds);
            if (count < 0) raised = 0f;
            else if (count % 2 != 0) raised = 1f - raised;
            transform.localRotation = _rest * Quaternion.Euler(0f, 0f, raised * _angle);
        }
    }
}
