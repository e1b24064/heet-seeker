using HeatSeeker.Audio;
using HeatSeeker.Guest;
using HeatSeeker.Intro;
using UnityEngine;

namespace HeatSeeker.Ending
{
    /// <summary>
    /// エンディングのGuest。裂けた顔をこちらへ向け続け、顎をガクガク鳴らす。
    /// 除雪車に取り付いている間は、顔を窓の前に置いたまま窓を叩く。振り落とされると、起き上がって立ち尽くす。
    /// </summary>
    // 足の位置を直した後、GuestHeadが裂けた頭を置く前に動かす
    [DefaultExecutionOrder(-3)]
    public sealed class EndingGuest : MonoBehaviour
    {
        [SerializeField] private GuestHead _head;
        [SerializeField] private Animator _animator;
        [SerializeField, Tooltip("裂けた頭の全体")] private Transform _tornHead;
        [SerializeField, Tooltip("裂けた頭と、つららの形")] private MeshFilter[] _shapes;
        [SerializeField, Tooltip("地面にいる時の動き")] private GuestPose _pose = GuestPose.Stand;

        [Header("除雪車に取り付いている時")]
        [SerializeField, Tooltip("頭を置く場所。入れなければ、初めから地面にいる")] private Transform _facePoint;
        [SerializeField, Tooltip("左手が窓に当たる場所")] private Transform _leftPoint;
        [SerializeField, Tooltip("右手が窓に当たる場所")] private Transform _rightPoint;
        [SerializeField, Tooltip("左の足首を置く場所。荷台にしゃがむ時だけ入れる")] private Transform _leftFootPoint;
        [SerializeField, Tooltip("右の足首を置く場所。荷台にしゃがむ時だけ入れる")] private Transform _rightFootPoint;
        [SerializeField, Tooltip("しゃがむ時の、腰から頭への向き。zが体の前")] private Vector3 _crouchLean = new Vector3(0f, 0.54f, 0.84f);
        [SerializeField, Tooltip("叩かれて揺れる除雪車")] private EndingSnowcat _snowcat;
        [SerializeField, Min(0f), Tooltip("場面が始まってから、現れるまでの秒数。Timelineの帯の始まりと合わせる")] private float _startTime;
        [SerializeField, Tooltip("叩く時刻。場面が始まってからの秒数")] private float[] _bangs = new float[0];
        [SerializeField, Tooltip("両手で代わる代わる叩くか。切ると、左手はつかまったままになる")] private bool _usesBothHands = true;
        [SerializeField, Tooltip("つかまっている間は、カメラではなく運転席を見る。除雪車の外から映す場面で使う")] private bool _facesDriver;
        [SerializeField, Min(0f), Tooltip("振り落とされる時刻。落ちない時は、場面より長くする")] private float _fallTime = 999f;
        [SerializeField, Min(0f), Tooltip("投げ出されてから、雪に落ちるまでの秒数。この間だけ手足を振り回す")] private float _airSeconds = 0.7f;
        [SerializeField, Tooltip("振りかぶった手の、窓からの離れ方（m）。zが体の前")] private Vector3 _raised = new Vector3(0f, 0.12f, -0.3f);

        [Header("顎")]
        [SerializeField, Tooltip("頭の中心から見た、動き始める高さと、一番大きく動く高さ（m）")] private Vector2 _jawHeights = new Vector2(-0.08f, -0.17f);
        [SerializeField, Min(0f), Tooltip("顎が動く幅（m）")] private float _jawDistance = 0.045f;
        [SerializeField, Min(0f), Tooltip("1秒に噛み鳴らす回数")] private float _bitesPerSecond = 9f;

        private Shape[] _jaws;
        private float _phase;
        private float _time;
        private bool _isHolding;
        private bool _isInAir;

        private void Start()
        {
            _time = _startTime;
            _head.SetTorn(true);
            _isHolding = _facePoint != null;
            _head.LooksAtTarget = !(_isHolding && _facesDriver);
            _animator.Play((_isHolding ? GuestPose.Grab : _pose).ToString());
            _jaws = new Shape[_shapes.Length];
            for (int i = 0; i < _shapes.Length; i++) _jaws[i] = new Shape(_shapes[i], _tornHead, _jawHeights);
        }

        private void LateUpdate()
        {
            float before = _time;
            _time += Time.deltaTime;
            if (_isHolding && _time >= _fallTime) LetGo();
            if (_isInAir && _time >= _fallTime + _airSeconds) Land();
            if (_isHolding) Hold(before);
            MoveJaw();
        }

        // 手を離した後は、親をTimelineが動かす
        private void LetGo()
        {
            _isHolding = false;
            _isInAir = true;
            transform.localPosition = Vector3.zero;
            _head.LooksAtTarget = true;
            _animator.Play(GuestPose.Chase.ToString());
        }

        // 手足の動きを止めて、棒のように起き上がらせる
        private void Land()
        {
            const float StiffenSeconds = 0.25f;
            _isInAir = false;
            _animator.CrossFadeInFixedTime(_pose.ToString(), StiffenSeconds);
        }

        private void Hold(float before)
        {
            bool isCrouching = _leftFootPoint != null && _rightFootPoint != null;
            Quaternion leftSole = BoneOf(HumanBodyBones.LeftFoot).rotation, rightSole = BoneOf(HumanBodyBones.RightFoot).rotation;
            if (isCrouching) LeanForward();
            transform.position += _facePoint.position - _head.Position;
            if (isCrouching)
            {
                Step(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, _leftFootPoint, leftSole, -1f);
                Step(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, _rightFootPoint, rightSole, 1f);
            }
            Reach(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, _leftPoint, 0);
            Reach(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, _rightPoint, 1);

            if (Pounding.CountBetween(before, _time, _bangs) == 0) return;
            SoundPlayer.Play(SoundNames.EndingBang);
            _snowcat.Jolt();
        }

        // 腰を後ろの低い所へ引き、頭だけを前へ突き出す
        private void LeanForward()
        {
            Transform hips = BoneOf(HumanBodyBones.Hips);
            hips.rotation = Quaternion.FromToRotation(_head.Position - hips.position, transform.rotation * _crouchLean) * hips.rotation;
        }

        // ひざを外へ開いて、足の裏を荷台に付ける
        private void Step(HumanBodyBones thigh, HumanBodyBones shin, HumanBodyBones foot, Transform point, Quaternion sole, float side)
        {
            Bend(BoneOf(thigh), BoneOf(shin), BoneOf(foot), point.position, transform.right * side + transform.up * 0.4f);
            BoneOf(foot).rotation = sole;
        }

        private Transform BoneOf(HumanBodyBones bone) => _animator.GetBoneTransform(bone);

        private void Reach(HumanBodyBones upperBone, HumanBodyBones lowerBone, HumanBodyBones handBone, Transform point, int hand)
        {
            bool isGripping = hand == 0 && !_usesBothHands;
            float reach = isGripping ? 1f : Pounding.ReachAt(_time, _bangs, hand, _usesBothHands);
            Vector3 target = point.position + transform.rotation * (_raised * (1f - reach));

            // ひじは、外の下へ曲げる
            Vector3 bendTo = transform.right * (hand == 0 ? -0.8f : 0.8f) - transform.up;
            Bend(BoneOf(upperBone), BoneOf(lowerBone), BoneOf(handBone), target, bendTo);
        }

        private static void Bend(Transform upper, Transform lower, Transform end, Vector3 target, Vector3 bendTo)
        {
            Vector3 joint = LimbBend.FindJoint(upper.position, target, bendTo,
                Vector3.Distance(upper.position, lower.position), Vector3.Distance(lower.position, end.position));
            upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, joint - upper.position) * upper.rotation;
            lower.rotation = Quaternion.FromToRotation(end.position - lower.position, target - lower.position) * lower.rotation;
        }

        private void MoveJaw()
        {
            // 速さをむらにして、機械の動きに見えないようにする
            _phase += Time.deltaTime * _bitesPerSecond * Mathf.Lerp(0.7f, 1.3f, Mathf.PerlinNoise(3.1f, Time.time * 3f));
            float closed = Mathf.Abs(Mathf.Sin(_phase * Mathf.PI)) * _jawDistance;
            foreach (Shape jaw in _jaws) jaw.Close(closed);
        }

        private void OnDestroy()
        {
            if (_jaws == null) return;
            foreach (Shape jaw in _jaws) jaw.Clear();
        }

        /// <summary>顎のあたりの頂点だけを、上へ動かせるようにした形。</summary>
        private sealed class Shape
        {
            private readonly Mesh _mesh;
            private readonly Vector3[] _rest;
            private readonly Vector3[] _moved;
            private readonly float[] _weights;
            private readonly Vector3 _up;

            public Shape(MeshFilter filter, Transform head, Vector2 heights)
            {
                // 元の形を書き換えないように、写しを動かす
                _mesh = Instantiate(filter.sharedMesh);
                filter.sharedMesh = _mesh;
                _rest = _mesh.vertices;
                _moved = _mesh.vertices;
                _weights = new float[_rest.Length];
                Transform place = filter.transform;
                for (int i = 0; i < _rest.Length; i++)
                {
                    float height = head.InverseTransformPoint(place.TransformPoint(_rest[i])).y;
                    _weights[i] = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(heights.x, heights.y, height));
                }
                _up = place.InverseTransformVector(head.TransformVector(Vector3.up));
            }

            public void Close(float distance)
            {
                for (int i = 0; i < _rest.Length; i++) _moved[i] = _rest[i] + _up * (_weights[i] * distance);
                _mesh.vertices = _moved;
            }

            public void Clear() => Destroy(_mesh);
        }
    }
}
