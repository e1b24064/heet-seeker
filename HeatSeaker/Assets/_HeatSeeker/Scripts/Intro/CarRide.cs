using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 雪道を走る車。車は動かさず、道の方を後ろへ流す。
    /// 車体の細かい揺れと、ときどき大きく跳ねる動き、道の曲がりに合わせたハンドルも受け持つ。
    /// </summary>
    public sealed class CarRide : MonoBehaviour
    {
        private static readonly int CurveId = Shader.PropertyToID("_RoadCurve");
        private static readonly int HillId = Shader.PropertyToID("_RoadHill");
        private static readonly int TravelId = Shader.PropertyToID("_RoadTravel");
        private static readonly int SpeedId = Shader.PropertyToID("_RoadSpeed");
        private static readonly int WorldToCarId = Shader.PropertyToID("_WorldToCar");

        [SerializeField, Tooltip("揺れる車体。人とカメラも、この子にする")] private Transform _body;
        [SerializeField, Tooltip("ハンドルの真ん中。zが運転する人の方を向く")] private Transform _wheel;
        [SerializeField, Tooltip("並べてくり返す道")] private Transform[] _chunks;
        [SerializeField, Min(1f), Tooltip("道1枚の長さ（m）")] private float _chunkLength = 24f;

        [Header("走り")]
        [SerializeField, Min(0f), Tooltip("速さ（m/秒）")] private float _speed = 11f;
        [SerializeField, Range(0f, 0.01f), Tooltip("道の曲がりの強さ")] private float _maxCurve = 0.0045f;
        [SerializeField, Min(0f), Tooltip("一番曲がった時の、ハンドルの角度")] private float _maxWheelAngle = 38f;

        [Header("揺れ")]
        [SerializeField, Min(0f), Tooltip("細かい揺れの大きさ（m）")] private float _shake = 0.006f;
        [SerializeField, Min(0f), Tooltip("細かい揺れで傾く角度")] private float _shakeAngle = 0.35f;
        [SerializeField, Min(0f), Tooltip("跳ねた時の勢い（m/秒）")] private float _bump = 0.32f;
        [SerializeField, Tooltip("跳ねる間隔（秒）。この間で、毎回変わる")] private Vector2 _bumpGap = new Vector2(2.5f, 7f);

        private Vector3 _restPosition;
        private Quaternion _restWheel;
        private float _travel;
        private float _lift;
        private float _liftSpeed;
        private float _nextBump;

        /// <summary>跳ねて、車体が浮いている高さ（m）。沈んでいる時は負。</summary>
        public float Lift => _lift;

        private void Awake()
        {
            _restPosition = _body.localPosition;
            _restWheel = _wheel.localRotation;
            _nextBump = Time.time + _bumpGap.y;
        }

        private void Update()
        {
            _travel += _speed * Time.deltaTime;
            MoveRoad();
            Shake();
        }

        private void MoveRoad()
        {
            float total = _chunkLength * _chunks.Length;
            for (int i = 0; i < _chunks.Length; i++)
            {
                float z = Mathf.Repeat(i * _chunkLength - _travel, total) - _chunkLength;
                _chunks[i].localPosition = new Vector3(0f, 0f, z);
            }

            float curve = Wave(0.021f, 3f);
            Shader.SetGlobalFloat(CurveId, curve * _maxCurve);
            Shader.SetGlobalFloat(HillId, Wave(0.013f, 41f) * 0.0011f);
            Shader.SetGlobalFloat(TravelId, _travel);
            Shader.SetGlobalFloat(SpeedId, _speed);
            // 切れ目なく持ち直しているように、少し遊びも入れる
            float angle = curve * _maxWheelAngle + (Mathf.PerlinNoise(Time.time * 0.9f, 7f) - 0.5f) * 9f;
            _wheel.localRotation = _restWheel * Quaternion.Euler(0f, 0f, angle);
        }

        private void Shake()
        {
            if (Time.time >= _nextBump)
            {
                _nextBump = Time.time + Random.Range(_bumpGap.x, _bumpGap.y);
                _liftSpeed += _bump * Random.Range(0.6f, 1f);
            }
            // ばねで元の高さへ戻る
            _liftSpeed += (-_lift * 190f - _liftSpeed * 9f) * Time.deltaTime;
            _lift += _liftSpeed * Time.deltaTime;

            float time = Time.time * 9f;
            float sway = Mathf.PerlinNoise(time, 0f) - 0.5f;
            float roll = Mathf.PerlinNoise(time * 0.6f, 20f) - 0.5f;
            float pitch = Mathf.PerlinNoise(time * 0.8f, 40f) - 0.5f;
            _body.localPosition = _restPosition + new Vector3(roll * _shake, sway * 2f * _shake + _lift, 0f);
            _body.localRotation = Quaternion.Euler(pitch * _shakeAngle - _lift * 40f, 0f, roll * 2f * _shakeAngle);
            Shader.SetGlobalMatrix(WorldToCarId, _body.worldToLocalMatrix);
        }

        // -1〜1で、走った距離とともにゆっくり変わる
        private float Wave(float frequency, float seed) => Mathf.Clamp((Mathf.PerlinNoise(_travel * frequency, seed) - 0.5f) * 3f, -1f, 1f);
    }
}
