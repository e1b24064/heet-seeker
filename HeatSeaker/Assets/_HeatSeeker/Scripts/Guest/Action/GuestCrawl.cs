using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 暖炉の前で、床に這いつくばって手を伸ばし、ガクガク震える姿勢。
    /// 手を床や火に合わせるため、アニメーションの後から骨の向きを直接決める。
    /// 這って進むと、動いた分だけ両腕を交互に出す。
    /// </summary>
    // GuestGroundingが体を床に合わせた後、GuestHeadが頭を置く前に動かす
    [DefaultExecutionOrder(-4)]
    [RequireComponent(typeof(Animator), typeof(GuestAnimation), typeof(GuestGrounding))]
    public sealed class GuestCrawl : MonoBehaviour
    {
        private const float HipsHeight = 0.2f;

        [SerializeField, Min(0.1f), Tooltip("立った姿勢から、床に這いつくばるまでの秒数")]
        private float _downSeconds = 1.1f;
        [SerializeField, Min(0.1f), Tooltip("這いつくばった姿勢から、立ち上がるまでの秒数")]
        private float _upSeconds = 1.4f;
        [SerializeField, Min(0f), Tooltip("立っていた位置から、腰をどれだけ後ろに置くか（m）。大きいほど、手が火から遠くなる")]
        private float _hipsBehind = 0.62f;

        [Header("震え")]
        [SerializeField, Range(0f, 0.1f), Tooltip("手の震えの大きさ（m）")]
        private float _handShiver = 0.035f;
        [SerializeField, Range(0f, 0.2f), Tooltip("背中と足の震えの大きさ")]
        private float _bodyShiver = 0.05f;
        [SerializeField, Min(0f), Tooltip("震えの速さ")]
        private float _shiverSpeed = 20f;

        [Header("這って進む")]
        [SerializeField, Min(0.05f), Tooltip("両腕を1回ずつ出す間に進む距離（m）")]
        private float _strideLength = 0.4f;
        [SerializeField, Min(0f), Tooltip("腕を前後に動かす幅（m）")]
        private float _strideReach = 0.14f;

        private readonly List<Bone> _bones = new List<Bone>();
        private GuestAnimation _animation;
        private GuestGrounding _grounding;
        private Bone _hips, _spine, _chest, _upperChest, _neck;
        private Leg _leftLeg, _rightLeg;
        private Arm _leftArm, _rightArm;
        private Vector3 _lastPosition;
        private float _weight;
        private float _stride;
        private float _strideAmount;

        // アニメーションが動かす前の、元の姿勢から骨の向きを覚える
        private void Awake()
        {
            _animation = GetComponent<GuestAnimation>();
            _grounding = GetComponent<GuestGrounding>();
            _lastPosition = transform.position;

            Vector3 back = -transform.forward;
            _hips = AddBone(HumanBodyBones.Hips, HumanBodyBones.Spine, back);
            _spine = AddBone(HumanBodyBones.Spine, HumanBodyBones.Chest, back);
            _chest = AddBone(HumanBodyBones.Chest, HumanBodyBones.UpperChest, back);
            _upperChest = AddBone(HumanBodyBones.UpperChest, HumanBodyBones.Neck, back);
            _neck = AddBone(HumanBodyBones.Neck, HumanBodyBones.Head, back);
            _leftLeg = new Leg(
                AddBone(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, transform.forward),
                AddBone(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, transform.forward),
                AddFoot(HumanBodyBones.LeftFoot));
            _rightLeg = new Leg(
                AddBone(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, transform.forward),
                AddBone(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, transform.forward),
                AddFoot(HumanBodyBones.RightFoot));
            _leftArm = new Arm(
                AddBone(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, transform.up),
                AddBone(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, transform.up),
                AddBone(HumanBodyBones.LeftHand, HumanBodyBones.LeftMiddleProximal, transform.up));
            _rightArm = new Arm(
                AddBone(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, transform.up),
                AddBone(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, transform.up),
                AddBone(HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal, transform.up));
        }

        private void LateUpdate()
        {
            UpdateStride();
            bool isLying = _animation.Current == GuestPose.WarmHands;
            _weight = Mathf.MoveTowards(_weight, isLying ? 1f : 0f, Time.deltaTime / (isLying ? _downSeconds : _upSeconds));
            if (_weight <= 0f) return;

            foreach (Bone bone in _bones) bone.RememberAnimated();
            Vector3 standingHips = _hips.Transform.position;

            LieDown();

            float blend = Mathf.SmoothStep(0f, 1f, _weight);
            Vector3 lyingHips = _hips.Transform.position;
            foreach (Bone bone in _bones) bone.BlendFromAnimated(blend);
            _hips.Transform.position = Vector3.Lerp(standingHips, lyingHips, blend);
            LiftAboveFloor();
        }

        // 動いた分だけ腕を進める。止まると、手を伸ばした姿勢に落ち着く
        private void UpdateStride()
        {
            float moved = Vector3.Distance(transform.position, _lastPosition);
            _lastPosition = transform.position;
            _stride += moved / _strideLength * 2f * Mathf.PI;
            bool isMoving = moved > 0.02f * Time.deltaTime;
            _strideAmount = Mathf.MoveTowards(_strideAmount, isMoving ? 1f : 0f, Time.deltaTime * 3f);
        }

        // ---- 姿勢。向きも位置も、Guestから見たもの（右がx、上がy、前がz） ----

        private void LieDown()
        {
            _hips.Transform.position = new Vector3(transform.position.x, _grounding.FloorHeight + HipsHeight, transform.position.z)
                - transform.forward * _hipsBehind;

            // 腹を床に付け、胸から上だけを反らして顔を上げる
            Aim(_hips, new Vector3(0f, 0.06f, 1f), Vector3.up);
            Aim(_spine, new Vector3(0f, 0.12f, 1f) + Shiver(0f) * _bodyShiver, Vector3.up);
            Aim(_chest, new Vector3(-0.02f, 0.28f, 1f) + Shiver(10f) * _bodyShiver, Vector3.up);
            Aim(_upperChest, new Vector3(-0.04f, 0.4f, 1f) + Shiver(20f) * _bodyShiver, Vector3.up);
            Aim(_neck, new Vector3(0f, 0.75f, 1f), Vector3.up);

            // 左膝は横に曲げ、右足は引きずる
            Vector3 shiver = Shiver(30f) * _bodyShiver;
            Aim(_leftLeg.Thigh, new Vector3(-0.55f, -0.1f, -0.55f), new Vector3(-1f, -0.4f, 0f));
            Aim(_leftLeg.Shin, new Vector3(0.05f, -0.06f, -1f) + shiver, new Vector3(-1f, -0.4f, 0f));
            Aim(_leftLeg.Foot, new Vector3(-0.35f, -0.15f, -1f) + shiver, Vector3.down);
            Aim(_rightLeg.Thigh, new Vector3(0.14f, -0.12f, -1f), Vector3.down);
            Aim(_rightLeg.Shin, new Vector3(0.05f, -0.05f, -1f) + shiver, Vector3.down);
            Aim(_rightLeg.Foot, new Vector3(0.35f, -0.15f, -1f) + shiver, Vector3.down);

            // 左手は浮かせて火へ伸ばし、右手は床をつかむ
            float swing = Mathf.Sin(_stride) * _strideReach * _strideAmount;
            float leftLift = 0.03f - 0.27f * _strideAmount * Mathf.Max(0f, -Mathf.Cos(_stride));
            Reach(_leftArm, new Vector3(0.02f, leftLift, 0.62f + swing), new Vector3(-1f, -0.3f, 0f));
            Aim(_leftArm.Hand, new Vector3(0.05f, 0.25f, 1f) + Shiver(40f) * _bodyShiver * 3f, Vector3.up);

            float shoulderHeight = _rightArm.Upper.Transform.position.y - _grounding.FloorHeight;
            float rightLift = 0.1f + 0.08f * _strideAmount * Mathf.Max(0f, -Mathf.Cos(_stride));
            Reach(_rightArm, new Vector3(0.1f, rightLift - shoulderHeight, 0.42f - swing), new Vector3(1f, 0.6f, 0f));
            Aim(_rightArm.Hand, new Vector3(-0.1f, -0.02f, 1f) + Shiver(50f) * _bodyShiver, Vector3.up);
        }

        private void Aim(Bone bone, Vector3 direction, Vector3 up) =>
            bone.Aim(transform.TransformDirection(direction), transform.TransformDirection(up));

        // 手首を置きたい場所（肩から見た位置）から、肘の位置を逆算する
        private void Reach(Arm arm, Vector3 fromShoulder, Vector3 elbowSide)
        {
            fromShoulder += Shiver(arm == _leftArm ? 60f : 70f) * _handShiver;
            float upper = arm.Upper.Length;
            float lower = arm.Lower.Length;
            float distance = Mathf.Min(fromShoulder.magnitude, (upper + lower) * 0.995f);
            Vector3 toHand = fromShoulder.normalized;
            Vector3 side = Vector3.ProjectOnPlane(elbowSide, toHand).normalized;

            float cos = Mathf.Clamp((upper * upper + distance * distance - lower * lower) / (2f * upper * distance), -1f, 1f);
            Vector3 toElbow = (toHand * cos + side * Mathf.Sqrt(1f - cos * cos)) * upper;
            Aim(arm.Upper, toElbow, Vector3.up);
            Aim(arm.Lower, toHand * distance - toElbow, Vector3.up);
        }

        // 小刻みに震え続け、ときどき大きくなる
        private Vector3 Shiver(float seed)
        {
            float strength = 0.45f + 0.9f * Mathf.PerlinNoise(100.37f, Time.time * 0.9f);
            float time = Time.time * _shiverSpeed;
            // ちょうど整数の所は値が動きにくいので、少しずらす
            seed += 0.37f;
            return new Vector3(
                Mathf.PerlinNoise(seed, time) - 0.5f,
                Mathf.PerlinNoise(seed + 3f, time) - 0.5f,
                Mathf.PerlinNoise(seed + 6f, time) - 0.5f) * (2f * strength);
        }

        // 倒れ込む途中で、手足が床を突き抜けないようにする
        private void LiftAboveFloor()
        {
            float lift = 0f;
            foreach (Bone bone in _bones)
                lift = Mathf.Max(lift, _grounding.FloorHeight + bone.Thickness - bone.Transform.position.y);
            _hips.Transform.position += Vector3.up * lift;
        }

        // ---- 骨 ----

        private Bone AddBone(HumanBodyBones id, HumanBodyBones next, Vector3 up)
        {
            var animator = GetComponent<Animator>();
            Transform bone = animator.GetBoneTransform(id);
            Vector3 toNext = animator.GetBoneTransform(next).position - bone.position;
            return Add(new Bone(bone, toNext, up, thickness: 0.03f));
        }

        private Bone AddFoot(HumanBodyBones id) =>
            Add(new Bone(GetComponent<Animator>().GetBoneTransform(id), transform.forward, transform.up, thickness: 0.05f));

        private Bone Add(Bone bone)
        {
            _bones.Add(bone);
            return bone;
        }

        /// <summary>向きを直接決められる骨。</summary>
        private sealed class Bone
        {
            private readonly Quaternion _fromLook;
            private Quaternion _animated;

            public Transform Transform { get; }
            public float Length { get; }
            public float Thickness { get; }

            /// <param name="direction">元の姿勢で、骨が伸びている向き</param>
            /// <param name="up">元の姿勢で、ねじれの基準にする向き</param>
            public Bone(Transform transform, Vector3 direction, Vector3 up, float thickness)
            {
                Transform = transform;
                Length = direction.magnitude;
                Thickness = thickness;
                _fromLook = Quaternion.Inverse(Quaternion.LookRotation(direction, up)) * transform.rotation;
            }

            public void Aim(Vector3 direction, Vector3 up) =>
                Transform.rotation = Quaternion.LookRotation(direction, up) * _fromLook;

            public void RememberAnimated() => _animated = Transform.localRotation;

            public void BlendFromAnimated(float blend) =>
                Transform.localRotation = Quaternion.Slerp(_animated, Transform.localRotation, blend);
        }

        private sealed class Leg
        {
            public Bone Thigh { get; }
            public Bone Shin { get; }
            public Bone Foot { get; }

            public Leg(Bone thigh, Bone shin, Bone foot)
            {
                Thigh = thigh;
                Shin = shin;
                Foot = foot;
            }
        }

        private sealed class Arm
        {
            public Bone Upper { get; }
            public Bone Lower { get; }
            public Bone Hand { get; }

            public Arm(Bone upper, Bone lower, Bone hand)
            {
                Upper = upper;
                Lower = lower;
                Hand = hand;
            }
        }
    }
}
