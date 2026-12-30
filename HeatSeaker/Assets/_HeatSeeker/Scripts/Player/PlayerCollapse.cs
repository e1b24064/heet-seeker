using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>凍えて倒れる動き。膝をつき、少しこらえてから、横へ倒れる。カメラだけを動かす。</summary>
    // 普段の目の位置と向きが決まった後、Guestが頭を置く前に動かす
    [DefaultExecutionOrder(-2)]
    public sealed class PlayerCollapse : MonoBehaviour
    {
        /// <summary>倒れて、動かなくなるまでの秒数。</summary>
        public const float Seconds = KneelSeconds + HoldSeconds + FallSeconds;

        private const float KneelSeconds = 0.45f;
        private const float HoldSeconds = 0.45f;
        private const float FallSeconds = 0.5f;

        private const float KneelHeight = 0.95f;
        private const float FloorHeight = 0.17f;
        private const float FallenRoll = 74f;
        private const float FallenAside = 0.16f;

        private Transform _eyes;
        private float _time;
        private bool _hasKnelt;
        private bool _hasFallen;

        /// <summary>倒れ始める。</summary>
        /// <param name="eyes">Playerの子にしたMain Camera</param>
        public void Begin(Transform eyes) => _eyes = eyes;

        private void LateUpdate()
        {
            if (_eyes == null) return;

            _time += Time.deltaTime;
            float kneel = Ease(_time / KneelSeconds);
            float fall = Ease((_time - KneelSeconds - HoldSeconds) / FallSeconds);
            if (!_hasKnelt && kneel >= 1f) _hasKnelt = Thud(0.35f);
            if (!_hasFallen && fall >= 1f) _hasFallen = Thud(0.8f);

            Vector3 rest = _eyes.localPosition;
            // しゃがんでいた時は、もう膝より低い
            float knee = Mathf.Min(rest.y, KneelHeight);
            float height = Mathf.Lerp(Mathf.Lerp(rest.y, knee, kneel), FloorHeight, fall);
            // こらえている間は、ふらふらする
            float sway = Mathf.Sin(_time * 7f) * 2.5f * kneel * (1f - fall);
            _eyes.localPosition = new Vector3(rest.x - FallenAside * fall, height, rest.z);
            _eyes.localRotation *= Quaternion.Euler(14f * kneel * (1f - fall), 0f, FallenRoll * fall + sway);
        }

        // だんだん速く落ちる
        private static float Ease(float time)
        {
            float amount = Mathf.Clamp(time, 0f, 1f);
            return amount * amount;
        }

        private static bool Thud(float level)
        {
            SoundPlayer.Play(SoundNames.GuestFall, level);
            return true;
        }
    }
}
