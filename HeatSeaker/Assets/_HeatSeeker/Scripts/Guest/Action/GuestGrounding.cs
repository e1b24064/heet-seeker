using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 足の裏が床にぴったり付くように、見た目の体を上下させる。
    /// 歩ける範囲（NavMesh）の高さは床と少しずれ、足の低さも動きによって変わるため、
    /// 実際の床と足の位置を毎フレーム調べて直す。
    /// </summary>
    // アニメーションの後、GuestHeadが頭の位置を決める前に動かす
    [DefaultExecutionOrder(-5)]
    [RequireComponent(typeof(Animator))]
    public sealed class GuestGrounding : MonoBehaviour
    {
        // 腰から上へこれだけ離れた所から、真下の床を探す。体が床に埋まっていても見つけられるようにする
        private const float RayStartAboveHips = 0.8f;
        private const float RayLength = 4f;

        [SerializeField, Min(0f), Tooltip("足首の骨から靴の裏までの高さ（m）")]
        private float _ankleHeight = 0.107f;
        [SerializeField, Tooltip("床として扱うレイヤー")]
        private LayerMask _floor = 1;

        private Transform _hips;
        private Transform _leftFoot;
        private Transform _rightFoot;

        /// <summary>今立っている床の高さ。</summary>
        public float FloorHeight { get; private set; }

        private void Awake()
        {
            var animator = GetComponent<Animator>();
            _hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            _leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            _rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            FloorHeight = transform.position.y;
        }

        // 腰の位置は毎フレームアニメーションが書き直すので、ずれた分を足しても積み重ならない
        private void LateUpdate()
        {
            FindFloor();
            float lowestSole = Mathf.Min(_leftFoot.position.y, _rightFoot.position.y)
                - _ankleHeight * transform.lossyScale.y;
            _hips.position += Vector3.up * (FloorHeight - lowestSole);
        }

        private void FindFloor()
        {
            Vector3 start = _hips.position + Vector3.up * RayStartAboveHips;
            bool found = Physics.Raycast(start, Vector3.down, out RaycastHit hit, RayLength, _floor,
                QueryTriggerInteraction.Ignore);

            // Playerとぶつかっている時は、その体を床と間違えないように、さっきまでの高さを使う
            if (found && !(hit.collider is CharacterController)) FloorHeight = hit.point.y;
        }
    }
}
