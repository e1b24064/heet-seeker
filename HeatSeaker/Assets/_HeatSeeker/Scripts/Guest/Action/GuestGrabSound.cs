using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 捕まえた時の音。頭の中で鳴っているように聞かせるため、場所に関係なく同じ大きさで鳴らす。
    /// </summary>
    public sealed class GuestGrabSound : MonoBehaviour
    {
        private SoundLoop _suction;

        private void Awake() => _suction = SoundPlayer.CreateLoop(SoundNames.GrabSuction, transform);

        public void PlayLunge() => SoundPlayer.Play(SoundNames.GrabLunge);

        /// <summary>顔が目の前で止まった。</summary>
        public void PlayScare() => SoundPlayer.Play(SoundNames.GrabScare);

        /// <summary>吸う強さを変える。強いほど大きく、低く鳴る。</summary>
        /// <param name="strength">0〜1</param>
        public void SetSuction(float strength)
        {
            _suction.Level = Mathf.Lerp(0.45f, 1f, strength);
            _suction.Pitch = Mathf.Lerp(1.1f, 0.75f, strength);
        }

        public void StopSuction() => _suction.Level = 0f;

        /// <summary>手で払う。続けて鳴っても同じ音に聞こえないように、毎回大きさを変える。</summary>
        public void PlaySwat() => SoundPlayer.Play(SoundNames.GrabSwat, Random.Range(0.6f, 1f));

        /// <summary>肌が張り付く。</summary>
        public void PlayStick() => SoundPlayer.Play(SoundNames.GrabStick);

        public void PlayRip() => SoundPlayer.Play(SoundNames.GrabRip);
    }
}
