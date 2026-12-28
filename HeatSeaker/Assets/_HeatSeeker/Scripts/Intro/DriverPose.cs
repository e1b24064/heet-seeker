using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 運転している人の姿勢。座る動きのないモデルでも運転して見えるように、骨の向きを毎フレーム計算する。
    /// 手はハンドル、足はペダルに届かせ、話している間だけ、ときどき助手席の方を見る。
    /// </summary>
    public sealed class DriverPose : MonoBehaviour
    {
        [SerializeField] private Animator _animator;

        [Header("体を置く場所。zが車の前")]
        [SerializeField, Tooltip("ももの付け根")] private Transform _seat;
        [SerializeField] private Transform _leftHand;
        [SerializeField] private Transform _rightHand;
        [SerializeField] private Transform _leftFoot;
        [SerializeField] private Transform _rightFoot;
        [SerializeField, Min(0.1f), Tooltip("ももの付け根から首の上までの長さ（m）。車の中に収まる大きさにする")] private float _torso = 0.465f;
        [SerializeField, Tooltip("背もたれに寄りかかる角度")] private float _lean = 9f;

        [Header("話している時")]
        [SerializeField, Tooltip("助手席を見る時の、首の角度")] private float _glanceAngle = 52f;
        [SerializeField, Min(0.01f), Tooltip("首を回すのにかかる秒数の目安")] private float _glanceSeconds = 0.22f;
        [SerializeField, Tooltip("助手席を見ている秒数")] private Vector2 _glanceLength = new Vector2(0.9f, 1.7f);

        private static readonly HumanBodyBones[] UsedBones =
        {
            HumanBodyBones.Hips, HumanBodyBones.Neck, HumanBodyBones.Head,
            HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand,
            HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand,
            HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot,
        };

        private readonly Dictionary<HumanBodyBones, Transform> _bones = new Dictionary<HumanBodyBones, Transform>();
        private readonly Dictionary<Transform, Quaternion> _rest = new Dictionary<Transform, Quaternion>();
        private float _glance;
        private float _glanceSpeed;
        private float _glanceEnd;

        /// <summary>今、声を出しているか。頭が少し揺れる。</summary>
        public bool IsTalking { get; set; }

        /// <summary>しばらくの間、助手席の方を見る。</summary>
        public void Glance() => _glanceEnd = Time.time + Random.Range(_glanceLength.x, _glanceLength.y);

        /// <summary>前だけを見る。</summary>
        public void LookAhead() => _glanceEnd = 0f;

        private void Start()
        {
            if (!_animator.isHuman)
            {
                Debug.LogError("運転する人のモデルのRigが、Humanoidになっていない", _animator);
                enabled = false;
                return;
            }

            foreach (HumanBodyBones bone in UsedBones)
            {
                Transform found = _animator.GetBoneTransform(bone);
                _bones[bone] = found;
                // 首の骨がないモデルもある
                if (found != null) _rest[found] = found.localRotation;
            }
            // これから先は、骨をこのスクリプトだけで動かす
            _animator.enabled = false;
            FitToSeat();
        }

        // 体の大きさと向きを、座席に合わせる
        private void FitToSeat()
        {
            Transform body = _animator.transform;
            float torso = Vector3.Distance(ThighRoot(), Bone(HumanBodyBones.Head).position);
            body.localScale *= _torso / torso;

            Vector3 right = Bone(HumanBodyBones.RightUpperArm).position - Bone(HumanBodyBones.LeftUpperArm).position;
            Vector3 forward = Vector3.Cross(right, _seat.up);
            float turn = Vector3.SignedAngle(Vector3.ProjectOnPlane(forward, _seat.up), _seat.forward, _seat.up);
            body.rotation = Quaternion.AngleAxis(turn, _seat.up) * body.rotation;
        }

        private void LateUpdate()
        {
            foreach (KeyValuePair<Transform, Quaternion> bone in _rest) bone.Key.localRotation = bone.Value;

            Turn(HumanBodyBones.Hips, -_lean, _seat.right);
            _animator.transform.position += _seat.position - ThighRoot();

            // ひざは、ハンドルをよけて外の上へ、ひじは外の下へ曲げる
            Bend(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, _leftFoot, _seat.up + _seat.forward * 0.4f - _seat.right * 0.4f);
            Bend(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, _rightFoot, _seat.up + _seat.forward * 0.4f + _seat.right * 0.4f);
            Bend(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, _leftHand, -_seat.up - _seat.right * 0.6f);
            Bend(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, _rightHand, -_seat.up + _seat.right * 0.6f);
            MoveHead();
        }

        private void MoveHead()
        {
            float target = Time.time < _glanceEnd ? 1f : 0f;
            _glance = Mathf.SmoothDamp(_glance, target, ref _glanceSpeed, _glanceSeconds);

            float strength = IsTalking ? 1f : 0.25f;
            float nod = (Mathf.PerlinNoise(Time.time * 2.6f, 3f) - 0.5f) * 11f * strength;
            float tilt = (Mathf.PerlinNoise(Time.time * 1.7f, 9f) - 0.5f) * 8f * strength;
            float yaw = _glance * _glanceAngle + (Mathf.PerlinNoise(Time.time * 0.5f, 15f) - 0.5f) * 7f;

            // 寄りかかった分だけ前へ戻し、首と頭で半分ずつ回す
            foreach (HumanBodyBones bone in new[] { HumanBodyBones.Neck, HumanBodyBones.Head })
            {
                Turn(bone, yaw / 2f, _seat.up);
                Turn(bone, (nod + _lean) / 2f, _seat.right);
                Turn(bone, tilt / 2f, _seat.forward);
            }
        }

        private void Bend(HumanBodyBones upperBone, HumanBodyBones lowerBone, HumanBodyBones endBone, Transform target, Vector3 bendTo)
        {
            Transform upper = Bone(upperBone);
            Transform lower = Bone(lowerBone);
            Transform end = Bone(endBone);
            Vector3 joint = LimbBend.FindJoint(upper.position, target.position, bendTo,
                Vector3.Distance(upper.position, lower.position), Vector3.Distance(lower.position, end.position));
            upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, joint - upper.position) * upper.rotation;
            lower.rotation = Quaternion.FromToRotation(end.position - lower.position, target.position - lower.position) * lower.rotation;
        }

        private void Turn(HumanBodyBones boneName, float angle, Vector3 axis)
        {
            Transform bone = Bone(boneName);
            if (bone != null) bone.rotation = Quaternion.AngleAxis(angle, axis) * bone.rotation;
        }

        // 腰の骨の高さはモデルごとに違うので、座席には、両ももの付け根の真ん中を合わせる
        private Vector3 ThighRoot() =>
            (Bone(HumanBodyBones.LeftUpperLeg).position + Bone(HumanBodyBones.RightUpperLeg).position) / 2f;

        private Transform Bone(HumanBodyBones bone) => _bones[bone];
    }
}
