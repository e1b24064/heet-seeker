using System.Collections;
using System.Collections.Generic;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using UnityEngine;
using UnityEngine.AI;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 扉。Eで開け閉めする。凍っている間と、鍵がかかっている間は、PlayerもGuestも開けられない。
    /// </summary>
    public sealed class Door : MonoBehaviour, IInteractable, IRefusable, ITimedWork
    {
        /// <summary>出入り口の幅（m）。</summary>
        public const float Width = DoorOpening.Width;

        private static readonly List<Door> Active = new List<Door>();
        private static readonly Collider[] Overlapped = new Collider[16];

        [SerializeField, Tooltip("蝶番。扉の板とノブは、この子にする")] private Transform _hinge;
        [SerializeField, Tooltip("扉の板の当たり判定")] private Collider _panel;
        [SerializeField, Tooltip("ノブの氷。凍っていない扉では空のままにする")] private Ice _ice;
        [SerializeField, Tooltip("この扉を開ける鍵。鍵のかかっていない扉では空のままにする")] private ItemData _key;
        [SerializeField, Tooltip("開けられない間、Guestの道を塞ぐ")] private NavMeshObstacle _blocker;
        [SerializeField, Range(-175f, 175f), Tooltip("開いた時の角度（度）。正なら裏側へ、負なら表側へ開く。館では、置く時に決まる")] private float _openAngle = 95f;
        [SerializeField, Min(0.05f), Tooltip("開け閉めにかかる秒数")] private float _swingSeconds = 0.7f;
        [SerializeField, Min(0f), Tooltip("鍵を回し始めてから、開くまでの秒数。鍵の音が鳴り終わる長さにする")] private float _unlockSeconds = 1.1f;

        private bool _isUnlocked;
        private bool _isUnlocking;
        private float _unlockElapsed;
        private float _angle;
        private float _targetAngle;
        private float _degreesPerSecond;
        private NavMeshObstacle _openLeaf;

        /// <summary>今シーンにある扉の全部。</summary>
        public static IReadOnlyList<Door> All => Active;

        public bool IsOpen => !Mathf.Approximately(_targetAngle, 0f);

        /// <summary>どれだけ開いているか。0で閉じていて、1で開ききっている。</summary>
        public float Openness => _angle / _openAngle;

        /// <summary>凍っていて開かないか。</summary>
        public bool IsFrozen => _ice != null && !_ice.IsMelted;

        /// <summary>鍵がかかっているか。</summary>
        public bool IsLocked => _key != null && !_isUnlocked;

        /// <summary>凍っているか鍵がかかっていて、開かないか。</summary>
        public bool IsBlocked => IsFrozen || IsLocked;

        /// <summary>扉の真ん中の場所。</summary>
        public Vector3 Center => transform.position;

        public bool IsHold => false;

        private void Awake()
        {
            // 開いた板を、Guestが通り抜けずによけるようにする
            _openLeaf = _hinge.gameObject.AddComponent<NavMeshObstacle>();
            _openLeaf.shape = NavMeshObstacleShape.Box;
            _openLeaf.center = _panel.transform.localPosition;
            _openLeaf.size = _panel.transform.localScale;
            _openLeaf.carving = true;
            _openLeaf.carveOnlyStationary = false;
            _openLeaf.enabled = false;
        }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        public bool CanInteract(IHand hand) => !IsFrozen && !_isUnlocking && (!IsLocked || hand.Held == _key);

        public string GetTextKey(IHand hand)
        {
            if (IsFrozen) return TextKeys.Frozen;
            if (_isUnlocking) return TextKeys.Unlocking;
            if (IsLocked) return CanInteract(hand) ? TextKeys.Unlock : TextKeys.Locked;
            return IsOpen ? TextKeys.CloseDoor : TextKeys.OpenDoor;
        }

        public float GetProgress(IHand hand)
        {
            if (IsFrozen) return _ice.GetProgress(hand);
            return _isUnlocking ? _unlockElapsed / _unlockSeconds : 0f;
        }

        public void Interact(IHand hand, float deltaTime)
        {
            if (IsLocked)
            {
                // 鍵は使うとなくなり、枠が空く
                hand.Consume();
                StartCoroutine(Unlock());
                return;
            }

            if (IsOpen) Close();
            else Open(_swingSeconds);
        }

        // 回している間は、まだ開かない。追われている時に、待つ怖さを作る
        private IEnumerator Unlock()
        {
            _isUnlocking = true;
            SoundPlayer.PlayAt(SoundNames.DoorUnlock, Center);
            for (_unlockElapsed = 0f; _unlockElapsed < _unlockSeconds; _unlockElapsed += Time.deltaTime) yield return null;
            _isUnlocking = false;
            _isUnlocked = true;
            Open(_swingSeconds);
        }

        public void Refuse()
        {
            if (!_isUnlocking) SoundPlayer.PlayAt(SoundNames.DoorLocked, Center);
        }

        /// <summary>開く向きを決める。扉を置いた時に、1回だけ呼ぶ。</summary>
        /// <param name="angle">開いた時の角度（度）。正なら裏側へ、負なら表側へ開く</param>
        public void SetOpenAngle(float angle) => _openAngle = angle;

        /// <summary>その場所の側へ開くか。</summary>
        public bool OpensToward(Vector3 position) =>
            Vector3.Dot(position - transform.position, transform.forward) > 0f != _openAngle > 0f;

        /// <summary>開ける。誰がどちらから開けても、同じ向きに開く。</summary>
        /// <param name="seconds">開ききるまでの秒数</param>
        public void Open(float seconds)
        {
            if (IsBlocked || IsOpen) return;

            Swing(_openAngle, seconds);
            SoundPlayer.PlayAt(SoundNames.DoorOpen, Center);
        }

        private void Close()
        {
            Swing(0f, _swingSeconds);
            SoundPlayer.PlayAt(SoundNames.DoorClose, Center);
        }

        private void Swing(float angle, float seconds)
        {
            _targetAngle = angle;
            _degreesPerSecond = Mathf.Abs(_openAngle) / Mathf.Max(seconds, 0.05f);
        }

        private void Update()
        {
            _blocker.enabled = IsBlocked;

            _angle = Mathf.MoveTowards(_angle, _targetAngle, _degreesPerSecond * Time.deltaTime);
            _hinge.localRotation = Quaternion.Euler(0f, _angle, 0f);
            bool isMoving = !Mathf.Approximately(_angle, _targetAngle);
            _openLeaf.enabled = IsOpen && !isMoving;

            // 動いている扉はすり抜けられる。止まった時に重なっていたら、離れるまで待ってから固くする
            if (isMoving) _panel.isTrigger = true;
            else if (_panel.isTrigger && !IsPlayerInside()) _panel.isTrigger = false;
        }

        private bool IsPlayerInside()
        {
            Transform panel = _panel.transform;
            int count = Physics.OverlapBoxNonAlloc(panel.position, panel.lossyScale / 2f, Overlapped, panel.rotation);
            for (int i = 0; i < count; i++)
            {
                if (Overlapped[i] is CharacterController) return true;
            }
            return false;
        }
    }
}
