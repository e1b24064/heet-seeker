using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 館の前まで走ってきて止まり、また走り去る車。ライトの向きを、舞う雪にも伝える。
    /// </summary>
    public sealed class CarDrive : MonoBehaviour
    {
        private static readonly int WorldToCarId = Shader.PropertyToID("_WorldToCar");
        private static readonly int LampPositionId = Shader.PropertyToID("_CarLampPosition");
        private static readonly int LampDirectionId = Shader.PropertyToID("_CarLampDirection");

        [SerializeField, Tooltip("来る時の道。始まり、始まりの向き、終わりの向き、終わり")] private Vector3[] _approach = new Vector3[4];
        [SerializeField, Tooltip("去る時の道")] private Vector3[] _departure = new Vector3[4];
        [SerializeField, Min(0.1f)] private float _approachSeconds = 7f;
        [SerializeField, Min(0.1f)] private float _departSeconds = 9f;
        [SerializeField, Tooltip("車体。窓に付いた雪の場所を決めるのに使う")] private Transform _body;
        [SerializeField, Tooltip("前のライト")] private Transform _lamp;
        [SerializeField] private Transform[] _tires;
        [SerializeField, Min(0.01f), Tooltip("タイヤの半径（m）")] private float _tireRadius = 0.29f;

        private Vector3[] _path;
        private float _elapsed;
        private float _seconds;
        private bool _isLeaving;

        /// <summary>館の前で止まっているか。</summary>
        public bool IsStopped { get; private set; }

        /// <summary>館の前まで走ってきて止まる。</summary>
        public void Approach() => Begin(_approach, _approachSeconds, isLeaving: false);

        /// <summary>走り去り、見えなくなったら消える。</summary>
        public void Depart() => Begin(_departure, _departSeconds, isLeaving: true);

        private void Begin(Vector3[] path, float seconds, bool isLeaving)
        {
            _path = path;
            _seconds = seconds;
            _isLeaving = isLeaving;
            _elapsed = 0f;
            IsStopped = false;
            Place(0f);
        }

        private void Update()
        {
            if (_path == null || IsStopped) return;

            _elapsed += Time.deltaTime;
            float time = Mathf.Clamp(_elapsed / _seconds, 0f, 1f);
            // 来る時はゆっくり止まり、去る時はゆっくり走り出す
            float ratio = _isLeaving ? time * time : 1f - (1f - time) * (1f - time);
            Vector3 before = transform.position;
            Place(ratio);
            RollTires((transform.position - before).magnitude);

            if (time < 1f) return;
            if (_isLeaving) gameObject.SetActive(false);
            else IsStopped = true;
        }

        private void Place(float ratio)
        {
            transform.localPosition = CurvePath.PointAt(_path, ratio);
            transform.localRotation = Quaternion.LookRotation(CurvePath.DirectionAt(_path, ratio));
            Shader.SetGlobalMatrix(WorldToCarId, _body.worldToLocalMatrix);
            Shader.SetGlobalVector(LampPositionId, _lamp.position);
            Shader.SetGlobalVector(LampDirectionId, _lamp.forward);
        }

        private void RollTires(float distance)
        {
            float angle = distance / _tireRadius * Mathf.Rad2Deg;
            foreach (Transform tire in _tires)
                tire.RotateAround(tire.GetComponent<Renderer>().bounds.center, transform.right, angle);
        }

        // 去った後に、ライトの明かりだけが雪に残らないようにする
        private void OnDisable() => Shader.SetGlobalVector(LampDirectionId, Vector3.zero);
    }
}
