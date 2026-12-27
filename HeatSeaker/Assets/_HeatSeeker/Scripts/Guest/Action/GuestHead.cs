using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 普段の頭と裂けた頭を切り替える。
    /// 裂けた頭は体の揺れに関係なく、口を相手か正面に向け続ける。
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public sealed class GuestHead : MonoBehaviour
    {
        [SerializeField, Tooltip("Guestの子にした、裂けた頭")]
        private Transform _tornHead;
        [SerializeField, Tooltip("口を向ける相手。Main Cameraを入れる")]
        private Transform _target;
        [SerializeField, Tooltip("首の付け根から見た、裂けた頭の位置（m）。前に出さないと、顎が襟に食い込む")]
        private Vector3 _offset = new Vector3(0f, 0.04f, 0.07f);

        [Header("震え")]
        [SerializeField, Range(0f, 10f), Tooltip("小刻みな震えの大きさ（度）")]
        private float _trembleDegrees = 1.5f;
        [SerializeField, Min(0f), Tooltip("震えの速さ")]
        private float _trembleSpeed = 18f;

        [Header("首をカクッと傾ける")]
        [SerializeField, Range(0f, 90f)] private float _snapDegrees = 30f;
        [SerializeField, Min(0.05f), Tooltip("次に傾けるまでの、一番短い秒数")]
        private float _snapIntervalMin = 0.5f;
        [SerializeField, Min(0.05f), Tooltip("次に傾けるまでの、一番長い秒数")]
        private float _snapIntervalMax = 1.3f;
        [SerializeField, Min(1f), Tooltip("傾く速さ。大きいほど一瞬で傾く")]
        private float _snapSpeed = 25f;

        [Header("向き")]
        [SerializeField, Min(0.1f), Tooltip("顔の向きを変える速さ。大きいほど素早く向く")]
        private float _lookSpeed = 12f;

        private Transform _headBone;
        private Quaternion _facing;
        private float _roll;
        private float _targetRoll;
        private float _nextSnapTime;

        /// <summary>顔が裂けているか。</summary>
        public bool IsTorn { get; private set; }

        /// <summary>裂けた顔を相手に向けるか。falseなら、体の正面を向く。</summary>
        public bool LooksAtTarget { get; set; } = true;

        private void Awake()
        {
            _headBone = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
            Apply(false);
        }

        /// <summary>裂けた顔にする、または普段の顔に戻す。</summary>
        public void SetTorn(bool isTorn)
        {
            if (isTorn == IsTorn) return;
            Apply(isTorn);
        }

        private void Apply(bool isTorn)
        {
            IsTorn = isTorn;
            _tornHead.gameObject.SetActive(isTorn);
            // 体と頭は1つのモデルなので、普段の頭は骨を縮めて消す
            _headBone.localScale = isTorn ? Vector3.zero : Vector3.one;

            _facing = transform.rotation;
            _roll = 0f;
            _targetRoll = 0f;
            _nextSnapTime = Time.time + _snapIntervalMax;
        }

        // アニメーションが骨を動かした後に、頭の位置と向きを決める
        private void LateUpdate()
        {
            if (!IsTorn || _target == null) return;

            UpdateRoll();

            Quaternion goal = LooksAtTarget
                ? Quaternion.LookRotation(_target.position - _headBone.position)
                : transform.rotation;
            _facing = Quaternion.Slerp(_facing, goal, 1f - Mathf.Exp(-_lookSpeed * Time.deltaTime));
            Quaternion rotation = _facing * Quaternion.Euler(Tremble(0f), Tremble(10f), _roll + Tremble(20f));
            _tornHead.SetPositionAndRotation(_headBone.position + rotation * _offset, rotation);
        }

        private void UpdateRoll()
        {
            if (Time.time >= _nextSnapTime)
            {
                // 今と反対側へ傾け、傾きの大きさも毎回変える
                float side = _targetRoll > 0f ? -1f : 1f;
                _targetRoll = side * _snapDegrees * Random.Range(0.4f, 1f);
                _nextSnapTime = Time.time + Random.Range(_snapIntervalMin, _snapIntervalMax);
            }

            _roll = Mathf.Lerp(_roll, _targetRoll, 1f - Mathf.Exp(-_snapSpeed * Time.deltaTime));
        }

        private float Tremble(float seed) =>
            (Mathf.PerlinNoise(seed, Time.time * _trembleSpeed) * 2f - 1f) * _trembleDegrees;
    }
}
