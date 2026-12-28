using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// Guestの動きを切り替える。いつ切り替えるかは決めない（それは行動の仕事）。
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public sealed class GuestAnimation : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("次の動きに移るまでの秒数")]
        private float _blendSeconds = 0.25f;

        private Animator _animator;

        /// <summary>今の動き。</summary>
        public GuestPose Current { get; private set; } = GuestPose.Stand;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            // 位置は行動の側で動かす。アニメーションに動かさせない
            _animator.applyRootMotion = false;
        }

        // 消えている間に、Animatorは最初の動きに戻る。覚えている動きも合わせる
        private void OnEnable() => Current = GuestPose.Stand;

        public void Play(GuestPose pose) => Play(pose, _blendSeconds);

        /// <param name="blendSeconds">次の動きに移るまでの秒数。大きいほどゆっくり変わる</param>
        public void Play(GuestPose pose, float blendSeconds)
        {
            if (pose == Current) return;

            Current = pose;
            _animator.CrossFadeInFixedTime(pose.ToString(), blendSeconds);
        }
    }
}
