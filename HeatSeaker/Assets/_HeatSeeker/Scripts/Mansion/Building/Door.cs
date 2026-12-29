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
        private static readonly List<Door> Active = new List<Door>();

        [SerializeField, Tooltip("蝶番。扉の板とノブは、この子にする")] private Transform _hinge;
        [SerializeField, Tooltip("扉の板の当たり判定")] private Collider _panel;
        [SerializeField, Tooltip("ノブの氷。凍っていない扉では空のままにする")] private Ice _ice;
        [SerializeField, Tooltip("この扉を開ける鍵。鍵のかかっていない扉では空のままにする")] private ItemData _key;
        [SerializeField, Tooltip("開けられない間、Guestの道を塞ぐ")] private NavMeshObstacle _blocker;
        [SerializeField, Range(10f, 120f)] private float _openAngle = 95f;
        [SerializeField, Min(0.05f), Tooltip("開け閉めにかかる秒数")] private float _swingSeconds = 0.7f;
        [SerializeField, Min(0f), Tooltip("鍵を回し始めてから、開くまでの秒数。鍵の音が鳴り終わる長さにする")] private float _unlockSeconds = 1.1f;

        private bool _isUnlocked;
        private bool _isUnlocking;
        private float _unlockElapsed;
        private float _angle;
        private float _targetAngle;
        private float _degreesPerSecond;

        /// <summary>今シーンにある扉の全部。</summary>
        public static IReadOnlyList<Door> All => Active;

        public bool IsOpen => !Mathf.Approximately(_targetAngle, 0f);

        /// <summary>凍っていて開かないか。</summary>
        public bool IsFrozen => _ice != null && !_ice.IsMelted;

        /// <summary>鍵がかかっているか。</summary>
        public bool IsLocked => _key != null && !_isUnlocked;

        /// <summary>凍っているか鍵がかかっていて、開かないか。</summary>
        public bool IsBlocked => IsFrozen || IsLocked;

        /// <summary>扉の真ん中の場所。</summary>
        public Vector3 Center => transform.position;

        public bool IsHold => false;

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
                StartCoroutine(Unlock(hand.Position));
                return;
            }

            if (IsOpen) Close();
            else Open(hand.Position, _swingSeconds);
        }

        // 回している間は、まだ開かない。追われている時に、待つ怖さを作る
        private IEnumerator Unlock(Vector3 opener)
        {
            _isUnlocking = true;
            SoundPlayer.PlayAt(SoundNames.DoorUnlock, Center);
            for (_unlockElapsed = 0f; _unlockElapsed < _unlockSeconds; _unlockElapsed += Time.deltaTime) yield return null;
            _isUnlocking = false;
            _isUnlocked = true;
            Open(opener, _swingSeconds);
        }

        public void Refuse()
        {
            if (!_isUnlocking) SoundPlayer.PlayAt(SoundNames.DoorLocked, Center);
        }

        /// <summary>開ける人から離れる向きに開く。</summary>
        /// <param name="opener">開ける人の場所</param>
        /// <param name="seconds">開ききるまでの秒数</param>
        public void Open(Vector3 opener, float seconds)
        {
            if (IsBlocked || IsOpen) return;

            bool isInFront = Vector3.Dot(opener - transform.position, transform.forward) > 0f;
            Swing(isInFront ? _openAngle : -_openAngle, seconds);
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
            _degreesPerSecond = _openAngle / Mathf.Max(seconds, 0.05f);
        }

        private void Update()
        {
            _blocker.enabled = IsBlocked;

            _angle = Mathf.MoveTowards(_angle, _targetAngle, _degreesPerSecond * Time.deltaTime);
            _hinge.localRotation = Quaternion.Euler(0f, _angle, 0f);
            // 動いている扉に、歩いている人が挟まって動けなくならないようにする
            _panel.isTrigger = !Mathf.Approximately(_angle, _targetAngle);
        }
    }
}
