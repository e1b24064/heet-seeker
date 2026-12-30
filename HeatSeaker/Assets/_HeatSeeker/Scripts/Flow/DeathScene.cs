using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Guest;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using HeatSeeker.UI;
using UnityEngine;

namespace HeatSeeker.Flow
{
    /// <summary>
    /// 死んでから、GAME OVERが出るまでの場面。どちらの死に方でも、音が消えた後に、Guestの顔で驚かせる。
    /// 吸い尽くされた時は、凍った視界の向こうで震えの止まった顔が、最後に噛みつく。
    /// 凍えて死んだ時は、倒れて閉じた目を開けると、のぞき込んでいる。
    /// </summary>
    public sealed class DeathScene : MonoBehaviour
    {
        // 直前の連打では、飛ばさないようにする（秒）
        private const float SkipDelay = 1.2f;
        private const float RushSeconds = 0.11f;
        private const float FaceSeconds = 0.6f;
        // 顔を消した後、赤い文字が出るまでの静けさ
        private const float AfterSeconds = 0.45f;

        // 視界が凍っていく秒数と、震えの止まった顔に見つめられる秒数と、噛みつかれる秒数
        private const float IcingSeconds = 1.6f;
        private const float StillSeconds = 1.1f;
        private const float BiteSeconds = 0.36f;
        private const float IcedFrost = 0.88f;
        private const float StareDistance = 0.19f;
        private const float BiteDistance = 0.08f;

        private static readonly Vector3 SideLight = new Vector3(0.12f, 0.16f, 0.03f);
        private static readonly Color FrozenLight = new Color(0.7f, 0.85f, 1f);

        // 一度見た死に方だけ、飛ばせるようにする
        private static bool _hasSeenDrained;
        private static bool _hasSeenFrozen;

        private PlayerCapture _player;
        private PlayerInputReader _input;
        private Transform _eyes;
        private DeathFace _face;
        private bool _canSkip;
        private bool _isSkipped;
        private float _time;

        /// <summary>死ぬ場面を、終わりまで見せる。終わった時は、画面は真っ暗で、音もない。</summary>
        public IEnumerator Play(PlayerCapture player, PlayerInputReader input)
        {
            _player = player;
            _input = input;
            _eyes = Camera.main.transform;
            _input.IsLocked = true;
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.IsDying = true;

            var guest = FindObjectOfType<GuestBrain>(true);
            bool isDrained = player.IsCaught;
            _canSkip = isDrained ? _hasSeenDrained : _hasSeenFrozen;
            if (isDrained) _hasSeenDrained = true;
            else _hasSeenFrozen = true;

            yield return isDrained ? Drain(guest) : Freeze(guest);
            Darken(1f, 1f);
            if (!_isSkipped) yield return new WaitForSeconds(AfterSeconds);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_canSkip && _time > SkipDelay && AnyPress.WasPressedThisFrame) _isSkipped = true;
        }

        // 顔は、捕まった時からずっと目の前にある。奪った熱で火照り、震えが止まって、こちらは凍る
        private IEnumerator Drain(GuestBrain guest)
        {
            // 体温が0になると霜が全面を覆うので、その前の広がりで止めておく
            var vision = _eyes.GetComponent<ColdVision>();
            vision.FixedFrost = ColdSymptoms.LastFrost;
            var drain = _eyes.GetComponent<DrainVision>();
            // 体温がなくなった瞬間は、まだGuestの行動の途中なので、1コマ待ってから引き取る
            yield return null;
            FaceHold last = guest.GetComponent<GuestHead>().Hold;
            TakeOver(guest, keepsFace: true);
            _face.Prepare(FrozenLight, 0.9f);
            guest.GetComponent<GuestFeeding>().Flush();
            SoundPlayer.Play(SoundNames.GrabFreeze);
            SoundLoop chatter = SoundPlayer.CreateLoop(SoundNames.TensionJaw, transform);
            chatter.Level = 0.8f;

            // 端から凍っていく。真ん中だけは残して、顔が見えるようにする
            for (float time = 0f; time < IcingSeconds && !_isSkipped; time += Time.deltaTime)
            {
                float iced = time / IcingSeconds;
                vision.FixedFrost = Mathf.Lerp(ColdSymptoms.LastFrost, IcedFrost, iced);
                // 奪われた赤い熱は、Guestの顔に残る
                vision.Heat = Mathf.Clamp(iced * 2f, 0f, 1f);
                drain.Weight = 1f - vision.Heat;
                float moved = Mathf.SmoothStep(0f, 1f, iced);
                _face.Move(_player.HeadPosition, _player.HeadRotation, new FaceHold(
                    Mathf.Lerp(last.Distance, StareDistance, moved), Mathf.Lerp(last.Focus, GrabBehaviour.StareFocus, moved),
                    Quaternion.Slerp(last.Tilt, GrabBehaviour.Sideways, moved), last.Aside * (1f - moved)), SideLight);
                yield return null;
            }

            // 全部の音と一緒に、ずっと続いていた震えが、初めて止まる
            chatter.Level = 0f;
            _face.HoldStill();
            Darken(0f, 1f);
            for (float time = 0f; time < StillSeconds && !_isSkipped; time += Time.deltaTime)
            {
                _face.Move(_player.HeadPosition, _player.HeadRotation,
                    new FaceHold(StareDistance, GrabBehaviour.StareFocus, GrabBehaviour.Sideways, Vector2.zero), SideLight);
                yield return null;
            }
            if (_isSkipped) yield break;

            // まだ足りずに、噛みつく
            Darken(0f, 0f);
            SoundPlayer.Play(SoundNames.GrabShatter);
            SoundPlayer.Play(SoundNames.GrabScare);
            for (float time = 0f; time < BiteSeconds && !_isSkipped; time += Time.deltaTime)
            {
                float rush = Mathf.Clamp(time / RushSeconds, 0f, 1f);
                _face.Show(_player.HeadPosition, _player.HeadRotation, new FaceHold(
                    Mathf.Lerp(StareDistance, BiteDistance, rush), Mathf.Lerp(GrabBehaviour.StareFocus, 0.12f, rush),
                    GrabBehaviour.Sideways, Shake(0.01f * rush)), rush, SideLight);
                if (rush >= 0.5f)
                {
                    // 真ん中の氷は砕けて落ち、口がはっきり見える
                    vision.Crack = 1f;
                    vision.FixedFrost = 0.5f;
                }
                yield return null;
            }
        }

        private IEnumerator Freeze(GuestBrain guest)
        {
            _player.gameObject.AddComponent<PlayerCollapse>().Begin(_eyes);
            yield return Wait(PlayerCollapse.Seconds + 0.35f);
            TakeOver(guest, keepsFace: false);

            // まぶたが落ちかけて、一度開き、また閉じる。閉じる直前に、すぐ後ろで歯が鳴る
            yield return CloseEyes(0f, 0.85f, 0.7f);
            SoundPlayer.PlayAt(SoundNames.GuestJaw, _eyes.position - _eyes.forward * 0.8f);
            yield return CloseEyes(0.85f, 0.45f, 0.35f);
            yield return CloseEyes(0.45f, 1f, 0.6f);
            Darken(1f, 1f);
            yield return Wait(1f);

            // 目を開けると、横からのぞき込んでいる
            yield return ShowFace(FrozenLight, SideLight, (rush, held) => new FaceHold(
                Mathf.Lerp(0.34f, Mathf.Lerp(0.21f, 0.17f, held), rush), 0.6f,
                Quaternion.Euler(0f, 0f, Mathf.Lerp(-58f, -38f, rush)),
                Vector2.Lerp(new Vector2(0.1f, 0.12f), Vector2.zero, rush) + Shake(0.008f)));
        }

        private void TakeOver(GuestBrain guest, bool keepsFace)
        {
            if (guest == null) return;

            guest.gameObject.SetActive(true);
            _face = guest.gameObject.AddComponent<DeathFace>();
            _face.TakeOver(keepsFace);
            // 捕まえるのをやめると、操作が戻ってしまう
            _input.IsLocked = true;
        }

        // 迫る間の進み具合と、止まってからの進み具合（どちらも0〜1）から、顔の置き方を決める
        private delegate FaceHold Placing(float rush, float held);

        private IEnumerator ShowFace(Color color, Vector3 lightFrom, Placing placing)
        {
            if (_isSkipped || _face == null) yield break;

            ClearView();
            _face.Prepare(color, 1.9f);
            // 倒れた時の向きのまま、震えていない視点を基準にする
            Vector3 viewpoint = _eyes.position;
            Quaternion view = _eyes.rotation;
            _face.Show(viewpoint, view, placing(0f, 0f), 0f, lightFrom);
            // 頭の場所が決まるまで、1コマだけ待ってから見せる
            yield return null;

            Darken(0f, 0f);
            SoundPlayer.Play(SoundNames.TensionHit);
            SoundPlayer.Play(SoundNames.GrabScare);
            for (float time = 0f; time < FaceSeconds && !_isSkipped; time += Time.deltaTime)
            {
                float rush = Mathf.Clamp(time / RushSeconds, 0f, 1f);
                float held = Mathf.Clamp((time - RushSeconds) / (FaceSeconds - RushSeconds), 0f, 1f);
                _face.Show(viewpoint, view, placing(rush, held), rush, lightFrom);
                yield return null;
            }
        }

        // 顔が、霜や、色の抜けた画面に隠れないようにする
        private void ClearView()
        {
            foreach (var vision in _eyes.GetComponents<MonoBehaviour>())
                if (vision is ColdVision || vision is DrainVision) vision.enabled = false;
        }

        private IEnumerator CloseEyes(float from, float to, float seconds)
        {
            for (float time = 0f; time < seconds && !_isSkipped; time += Time.deltaTime)
            {
                float closed = Mathf.SmoothStep(from, to, time / seconds);
                Darken(closed, closed * 0.6f);
                yield return null;
            }
        }

        private IEnumerator Wait(float seconds)
        {
            for (float time = 0f; time < seconds && !_isSkipped; time += Time.deltaTime) yield return null;
        }

        private static void Darken(float amount, float silence)
        {
            if (GameFlowRunner.Current != null) GameFlowRunner.Current.Darken(amount, silence);
        }

        private static Vector2 Shake(float distance) => new Vector2(
            Mathf.PerlinNoise(1.7f, Time.time * 30f) - 0.5f, Mathf.PerlinNoise(8.3f, Time.time * 30f) - 0.5f) * (distance * 2f);
    }
}
