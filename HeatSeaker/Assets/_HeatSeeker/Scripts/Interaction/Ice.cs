using HeatSeeker.Audio;
using HeatSeeker.Core;
using UnityEngine;

namespace HeatSeeker.Interaction
{
    /// <summary>ドアノブなどを覆う氷。火の点いたライターを持って、Eを押し続けると溶ける。</summary>
    public sealed class Ice : MonoBehaviour, IInteractable, ITimedWork
    {
        [SerializeField, Min(0.1f), Tooltip("溶けきるまでに、火を当て続ける秒数")]
        private float _thawSeconds = 6f;
        [SerializeField, Tooltip("氷の見た目。溶けるほど小さくなる")] private Transform _visual;
        [SerializeField, Range(0f, 1f), Tooltip("溶けきる直前の大きさ")] private float _smallest = 0.35f;

        private Thaw _thaw;
        private Vector3 _fullScale;
        private SoundLoop _melting;

        public bool IsMelted => _thaw.IsDone;

        public bool IsHold => true;

        private void Awake()
        {
            _thaw = new Thaw(_thawSeconds);
            _fullScale = _visual.localScale;
            _melting = SoundPlayer.CreateLoop(SoundNames.IceMelt, transform);
        }

        public bool CanInteract(IHand hand) => !IsMelted && hand.HasFire;

        // 火がない時は「凍っている」とだけ伝え、火が要ることに自分で気づかせる
        public string GetTextKey(IHand hand) => CanInteract(hand) ? TextKeys.Melt : TextKeys.Frozen;

        public float GetProgress(IHand hand) => IsMelted ? 0f : _thaw.Progress;

        public void Interact(IHand hand, float deltaTime)
        {
            _thaw.Heat(deltaTime);
            _melting.Hold();
            _visual.localScale = _fullScale * Mathf.Lerp(1f, _smallest, _thaw.Progress);
            if (IsMelted) gameObject.SetActive(false);
        }
    }
}
