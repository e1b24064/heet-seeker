using HeatSeeker.Core.BehaviourTrees;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 捕まえる。真横に倒した顔を目の前まで飛ばし、目を合わせてから、口を近づけて体温を吸う。
    /// 手で払われるたびに横へそれるが、放っておくとまた口が迫ってくる。
    /// 払い続けられると怯む。体温がなくなったら、そのまま飲み込む。
    /// </summary>
    public sealed class GrabBehaviour : IBehaviour
    {
        // 前かがみで覆いかぶさるので、首が顔のすぐ後ろに来る距離
        private const float BodyDistance = 0.72f;

        // カメラと顔の距離（m）
        private const float LungeStartDistance = 0.9f;
        private const float StareDistance = 0.21f;
        private const float StareCloseDistance = 0.18f;
        private const float NearestDistance = 0.16f;
        private const float AlmostFreeDistance = 0.34f;
        // 真っ黒な口の中だけで、画面が埋まる距離
        private const float SwallowedDistance = 0.06f;

        // 画面の真ん中に置く所。0が口、1が目
        private const float StareFocus = 0.64f;
        private const float NearestFocus = 0.15f;

        // 目を合わせている間の、のけぞり具合
        private const float StarePressure = 0.35f;

        // 顔の向き。頭が左、口が右に来るように、真横へ倒す
        private static readonly Quaternion Sideways = Quaternion.Euler(4f, 5f, -80f);

        private readonly GuestBody _body;
        private readonly GuestMemory _memory;
        private readonly GuestTuning _tuning;
        private readonly PlayerCapture _captive;
        private Struggle _struggle;
        private float _seconds;
        private float _swallowed;
        private float _swatSide;
        private bool _isSucking;
        private bool _hasHit;
        private float _lastDistance;
        private float _lastFocus;

        public GrabBehaviour(GuestBody body, GuestMemory memory, GuestTuning tuning, PlayerCapture captive)
        {
            _body = body;
            _memory = memory;
            _tuning = tuning;
            _captive = captive;
        }

        public void Enter()
        {
            // 毎回少し違う長さにして、あと何回で剥がれるかを覚えられないようにする
            float required = Random.Range(_tuning.StruggleSecondsMin, _tuning.StruggleSecondsMax);
            _struggle = new Struggle(required, _tuning.PushSeconds, _tuning.SlipRate, _tuning.ApproachSeconds);
            _seconds = 0f;
            _swallowed = 0f;
            _swatSide = 1f;
            _isSucking = false;
            _hasHit = false;

            _body.Mover.Stop();
            _body.Animation.Play(GuestPose.Grab);
            _body.Head.SetTorn(true);
            _body.Head.LooksAtTarget = true;
            _body.GrabSound.PlayLunge();
            _captive.Begin();
        }

        public NodeStatus Tick(float deltaTime)
        {
            _seconds += deltaTime;
            HoldBody(deltaTime);
            _captive.TurnTo(_body.Head.Position, _tuning.CaptiveTurnSpeed * deltaTime);

            // 目を合わせるまでは、何が起きているかを見せる時間。払えないが、体温も減らない
            if (_seconds < _tuning.LungeSeconds + _tuning.StareSeconds)
            {
                ShowOpening();
                return NodeStatus.Running;
            }

            if (_captive.IsFrozen)
            {
                Swallow(deltaTime);
                return NodeStatus.Running;
            }

            if (!_isSucking)
            {
                _isSucking = true;
                _body.GrabSound.StartSuction();
                _body.Tension.StartStruggle();
            }

            if (_captive.HasPushed) Swat();
            _struggle.Tick(deltaTime);
            // 口が近いほど、速く吸われる
            float percent = Mathf.Lerp(_tuning.DrainPerSecondFar, _tuning.DrainPerSecondNear, _struggle.Threat) * deltaTime;
            _captive.Drain(percent, _struggle.Threat);
            _body.Feeding.Feed(_struggle.Threat);
            // 口が近いほど、夢中になって激しく振る
            _body.Head.Frenzy = Mathf.Lerp(0.65f, 1f, _struggle.Threat);
            _body.GrabSound.SetSuction(_struggle.Threat);
            // 目を合わせている間も少しのけぞっているので、そこから始める
            _captive.SetPressure(Mathf.Lerp(StarePressure, 1f, _struggle.Threat));

            if (_struggle.IsFree)
            {
                _body.GrabSound.PlayRip();
                _captive.Recoil(1f);
                _memory.IsGrabbingPlayer = false;
                _memory.IsStunned = true;
                return NodeStatus.Success;
            }

            ShowStruggle();
            return NodeStatus.Running;
        }

        public void Exit()
        {
            _body.Head.Release();
            _body.Head.Frenzy = 0f;
            _body.GrabSound.StopSuction();
            _body.Feeding.Stop();
            _captive.End();
        }

        // 顔が飛んでくる → 目を合わせる
        private void ShowOpening()
        {
            float distance;
            if (_seconds < _tuning.LungeSeconds)
            {
                // だんだん速くなるように飛んでくる
                float rush = _seconds / _tuning.LungeSeconds;
                distance = Mathf.Lerp(LungeStartDistance, StareDistance, rush * rush);
            }
            else
            {
                if (!_hasHit)
                {
                    // 顔が目の前で止まった勢いで、頭が後ろへ跳ねる
                    _hasHit = true;
                    _body.GrabSound.PlayScare();
                    _captive.Recoil(1f);
                    _captive.SetPressure(StarePressure);
                }
                // 止まって見えないように、じわじわ寄せる
                float stare = (_seconds - _tuning.LungeSeconds) / _tuning.StareSeconds;
                distance = Mathf.Lerp(StareDistance, StareCloseDistance, stare);
            }
            ShowFace(distance, StareFocus, Sideways, Vector2.zero);
        }

        // 手で払う。左右交互に顔がそれる
        private void Swat()
        {
            _struggle.Push();
            _swatSide = -_swatSide;
            _body.GrabSound.PlaySwat();
            // 払った手の勢いで、体は顔と反対側へひねられる
            _captive.Swing(-_swatSide);
        }

        // ゲージの代わり。口が真ん中に来て大きいほど危なく、顔が遠いほどもうすぐ剥がれる
        private void ShowStruggle()
        {
            float threat = Mathf.SmoothStep(0f, 1f, _struggle.Threat);
            float far = Mathf.Lerp(StareCloseDistance, AlmostFreeDistance, _struggle.Progress);
            float distance = Mathf.Lerp(far, NearestDistance, threat);
            float focus = Mathf.Lerp(StareFocus, NearestFocus, threat);

            // 払った瞬間に大きくそれて、すぐ戻ってくる
            float swat = _struggle.Power * _struggle.Power;
            Quaternion turned = Quaternion.Euler(-10f * swat, 24f * _swatSide * swat, 16f * _swatSide * swat);
            var aside = new Vector2(0.13f * _swatSide, 0.02f) * swat;
            ShowFace(distance + 0.05f * swat, focus, turned * Sideways, aside);
        }

        private void ShowFace(float distance, float focus, Quaternion tilt, Vector2 aside)
        {
            _lastDistance = distance;
            _lastFocus = focus;
            _body.Head.HoldBefore(_captive.HeadPosition, _captive.HeadRotation,
                new FaceHold(distance, focus, tilt, aside));
        }

        // 体温がなくなった。もう払えず、口がゆっくり来て、目の前が真っ暗になる
        private void Swallow(float deltaTime)
        {
            if (_swallowed >= 1f) return;
            if (_swallowed <= 0f)
            {
                _body.GrabSound.PlayStick();
                _body.Feeding.Stop();
                _body.Head.Frenzy = 0f;
                _captive.StopDrain();
            }
            _swallowed = Mathf.MoveTowards(_swallowed, 1f, deltaTime / _tuning.SwallowSeconds);

            float amount = Mathf.SmoothStep(0f, 1f, _swallowed);
            float distance = Mathf.Lerp(_lastDistance, SwallowedDistance, amount);
            _body.Head.HoldBefore(_captive.HeadPosition, _captive.HeadRotation,
                new FaceHold(distance, _lastFocus * (1f - amount), Sideways, Vector2.zero));
            _captive.SetPressure(1f - amount);
            if (_swallowed < 1f) return;

            // 真っ暗になった瞬間に、全部の音がなくなる
            _body.GrabSound.StopSuction();
            _body.Tension.Silence();
            _body.Feeding.Finish();
        }

        private void HoldBody(float deltaTime)
        {
            Vector3 fromPlayer = _body.Mover.transform.position - _captive.transform.position;
            fromPlayer.y = 0f;
            _body.Mover.TurnTowards(-fromPlayer, deltaTime);

            float distance = fromPlayer.magnitude;
            float next = Mathf.MoveTowards(distance, BodyDistance, 3f * deltaTime);
            _body.Mover.Slide(fromPlayer.normalized * (next - distance));
        }
    }
}
