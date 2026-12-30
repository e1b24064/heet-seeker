using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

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

        [Header("這いつくばっている時")]
        [SerializeField, Min(1f), Tooltip("震えを何倍にするか")]
        private float _lyingTrembleScale = 3f;
        [SerializeField, Range(0f, 60f), Tooltip("顔を上に向ける角度（度）")]
        private float _lyingFaceUp = 12f;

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

        [Header("顔の前まで伸ばす")]
        [SerializeField, Tooltip("裂けた頭の中心から見た、唇の位置（m）")]
        private Vector3 _lips = new Vector3(0f, -0.105f, 0.12f);
        [SerializeField, Tooltip("裂けた頭の中心から見た、両目の間の位置（m）")]
        private Vector3 _betweenEyes = new Vector3(0f, 0.03f, 0.11f);
        [SerializeField, Min(0.05f), Tooltip("顔が飛んできて、相手の顔に張り付くまでの秒数")]
        private float _pressSeconds = 0.22f;
        [SerializeField, Min(1f), Tooltip("相手の動きに付いていく速さ。小さいほど遅れて付いてくる")]
        private float _followSpeed = 11f;
        [SerializeField, Range(0f, 0.05f), Tooltip("首がゆらゆら揺れる幅（m）")]
        private float _swayDistance = 0.014f;
        [SerializeField, Range(0f, 20f), Tooltip("首がゆらゆら揺れる角度（度）")]
        private float _swayDegrees = 5f;

        [Header("顔の前で、首をぶるぶる振る")]
        [SerializeField, Tooltip("振る角度（度）。xが縦、yが横、zが傾き")]
        private Vector3 _wobbleDegrees = new Vector3(3.5f, 4.5f, 3f);
        [SerializeField, Range(0f, 15f), Tooltip("1秒に振る回数")]
        private float _wobbleFrequency = 7f;

        [Header("吸っている間は、もっと大きくブンブン振る")]
        [SerializeField, Tooltip("振る角度（度）。xが縦、yが横、zが傾き")]
        private Vector3 _frenzyDegrees = new Vector3(10f, 24f, 16f);
        [SerializeField, Range(0f, 15f), Tooltip("1秒に振る回数")]
        private float _frenzyFrequency = 5f;
        [SerializeField, Min(0.01f), Tooltip("振り方が変わるまでの秒数")]
        private float _frenzySeconds = 0.35f;

        private Transform _headBone;
        private Renderer[] _tornRenderers;
        private ShadowCastingMode[] _shadowModes;
        private bool _castsShadow = true;
        private Vector3 _viewpoint;
        private Quaternion _view = Quaternion.identity;
        private FaceHold _hold;
        private Vector3 _heldPosition;
        private Quaternion _heldRotation = Quaternion.identity;
        private Quaternion _facing;
        private bool _isPressing;
        private bool _isSnapped;
        private bool _isHeld;
        private float _wobblePhase;
        private float _frenzy;
        private float _roll;
        private float _targetRoll;
        private float _nextSnapTime;

        /// <summary>顔が裂けているか。</summary>
        public bool IsTorn { get; private set; }

        /// <summary>裂けた顔を相手に向けるか。falseなら、体の正面を向く。</summary>
        public bool LooksAtTarget { get; set; } = true;

        /// <summary>這いつくばっているか。trueの間は、顔を上げて激しく震える。</summary>
        public bool IsLying { get; set; }

        /// <summary>顔の向きを変える速さの倍率。ゆっくり振り向かせる時に小さくする。</summary>
        public float LookSpeedScale { get; set; } = 1f;

        /// <summary>体に付いている時の、頭の場所。</summary>
        public Vector3 Position => _headBone.position;

        /// <summary>首をブンブン振る激しさ。0〜1。0なら、小刻みに震えるだけ。</summary>
        public float Frenzy { get; set; }

        /// <summary>震えと揺れを、どれだけ止めるか。0で普段通り、1でぴたりと止まる。</summary>
        public float Stillness { get; set; }

        /// <summary>今の、相手の頭の前への置き方。</summary>
        public FaceHold Hold => _hold;

        /// <summary>裂けた口がある場所。</summary>
        public Vector3 MouthPosition => _tornHead.TransformPoint(_lips);

        /// <summary>裂けた頭の全体。</summary>
        public Transform TornRoot => _tornHead;

        /// <summary>裂けた頭を描いている部品。</summary>
        public IReadOnlyList<Renderer> TornRenderers => _tornRenderers;

        /// <summary>どれだけ相手の前まで伸びているか。0が体に付いた状態、1が伸びきった状態。</summary>
        public float PressAmount { get; private set; }

        // Guestの体を大きくした時に、頭の位置を決める長さも同じだけ伸ばす
        private float Size => transform.lossyScale.y;

        private void Awake()
        {
            _headBone = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head);
            _tornRenderers = _tornHead.GetComponentsInChildren<Renderer>(true);
            _shadowModes = new ShadowCastingMode[_tornRenderers.Length];
            for (int i = 0; i < _tornRenderers.Length; i++) _shadowModes[i] = _tornRenderers[i].shadowCastingMode;
            Apply(false);
        }

        /// <summary>裂けた顔にする、または普段の顔に戻す。</summary>
        public void SetTorn(bool isTorn)
        {
            if (isTorn == IsTorn) return;
            Apply(isTorn);
        }

        /// <summary>顔を、相手の頭の前まで伸ばす。</summary>
        /// <param name="viewpoint">相手の頭の位置</param>
        /// <param name="view">相手の頭の向き。カメラの揺れは含めない。含めると、画面に貼り付いて見える</param>
        /// <param name="hold">顔の置き方</param>
        public void HoldBefore(Vector3 viewpoint, Quaternion view, in FaceHold hold)
        {
            _viewpoint = viewpoint;
            _view = view;
            _hold = hold;
            _isPressing = true;
        }

        /// <summary>伸びていく動きをせずに、初めから相手の頭の前に置く。</summary>
        public void SnapBefore(Vector3 viewpoint, Quaternion view, in FaceHold hold)
        {
            HoldBefore(viewpoint, view, hold);
            PressAmount = 1f;
            _isSnapped = true;
        }

        /// <summary>伸ばすのをやめる。頭は体へ戻る。</summary>
        public void Release()
        {
            _isPressing = false;
            _isSnapped = false;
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
                : transform.rotation * Quaternion.Euler(IsLying ? -_lyingFaceUp : 0f, 0f, 0f);
            _facing = Quaternion.Slerp(_facing, goal, 1f - Mathf.Exp(-_lookSpeed * LookSpeedScale * Time.deltaTime));
            Quaternion rotation = _facing * Quaternion.Euler(Tremble(0f), Tremble(10f), _roll + Tremble(20f));
            Vector3 position = _headBone.position + rotation * _offset * Size;

            PressAmount = Mathf.MoveTowards(PressAmount, _isPressing ? 1f : 0f, Time.deltaTime / _pressSeconds);
            if (PressAmount > 0f) BlendToHeld(ref position, ref rotation);
            else _isHeld = false;
            SetCastsShadow(PressAmount <= 0f);
            _tornHead.SetPositionAndRotation(position, rotation);
        }

        // 目の前ではライターに近すぎて、顔に自分の影がまだらに落ちる。表情が崩れるので、影を切る
        private void SetCastsShadow(bool casts)
        {
            if (casts == _castsShadow) return;

            _castsShadow = casts;
            for (int i = 0; i < _tornRenderers.Length; i++)
                _tornRenderers[i].shadowCastingMode = casts ? _shadowModes[i] : ShadowCastingMode.Off;
        }

        private void BlendToHeld(ref Vector3 position, ref Quaternion rotation)
        {
            Quaternion toward = _view * Quaternion.Euler(0f, 180f, 0f) * _hold.Tilt;
            Quaternion facing = toward
                * Quaternion.Euler(Sway(1.3f) * _swayDegrees, Sway(4.3f) * _swayDegrees, _roll * 0.3f * (1f - Stillness))
                * Quaternion.Euler(Tremble(0f), Tremble(10f), Tremble(20f));
            var center = new Vector3(_hold.Aside.x, _hold.Aside.y, _hold.Distance);
            var sway = new Vector3(Sway(7.3f), Sway(9.3f), Sway(12.3f)) * _swayDistance;
            Vector3 goal = _viewpoint + _view * (center + sway)
                - facing * Vector3.Lerp(_lips, _betweenEyes, _hold.Focus) * Size;

            // 相手が動いても、顔は少し遅れて付いてくる
            float follow = _isSnapped ? 1f : 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
            bool isFirst = !_isHeld && !_isSnapped;
            _isHeld = true;
            _heldPosition = isFirst ? position : Vector3.Lerp(_heldPosition, goal, follow);
            _heldRotation = isFirst ? rotation : Quaternion.Slerp(_heldRotation, facing, follow);

            float blend = PressAmount * PressAmount;
            position = Vector3.Lerp(position, _heldPosition, blend);
            rotation = Quaternion.Slerp(rotation, _heldRotation, blend);
            // 付いてくる動きに混ぜると、ならされて見えなくなるので、最後に足す
            Wobble(ref position, ref rotation, blend);
        }

        // 赤べこのように、首の付け根を支点にして頭を振る。縦と横をずらして、円を描かせる
        private void Wobble(ref Vector3 position, ref Quaternion rotation, float blend)
        {
            // 速さと大きさを不規則に変えて、機械の振動に見えないようにする
            _frenzy = Mathf.MoveTowards(_frenzy, Frenzy, Time.deltaTime / _frenzySeconds);
            _wobblePhase += Time.deltaTime * 2f * Mathf.PI * Mathf.Lerp(_wobbleFrequency, _frenzyFrequency, _frenzy)
                * Mathf.Lerp(0.75f, 1.25f, Mathf.PerlinNoise(15.3f, Time.time * 2f));
            float size = blend * Mathf.Lerp(Mathf.Lerp(0.45f, 0.7f, _frenzy), 1.2f, Mathf.PerlinNoise(17.3f, Time.time * 1.7f))
                // 噛みつく時は顔が近すぎて、振ると中が見えてしまう
                * Mathf.InverseLerp(0.06f, 0.16f, _hold.Distance) * (1f - Stillness);

            Vector3 degrees = Vector3.Lerp(_wobbleDegrees, _frenzyDegrees, _frenzy) * size;
            Quaternion shaken = rotation * Quaternion.Euler(
                degrees.x * Mathf.Sin(_wobblePhase),
                degrees.y * Mathf.Cos(_wobblePhase),
                degrees.z * Mathf.Sin(_wobblePhase * 0.5f));

            Vector3 neck = -_offset * Size;
            position += rotation * neck - shaken * neck;
            rotation = shaken;
        }

        private float Sway(float seed) => (Mathf.PerlinNoise(seed, Time.time * 1.1f) * 2f - 1f) * (1f - Stillness);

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
            (Mathf.PerlinNoise(seed, Time.time * _trembleSpeed) * 2f - 1f)
            * _trembleDegrees * (IsLying ? _lyingTrembleScale : 1f) * (1f - Stillness);
    }
}
