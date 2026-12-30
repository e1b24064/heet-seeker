using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>壁の電気のスイッチ。停電しているので、上げても下げても、カチッと鳴るだけで何も点かない。</summary>
    public sealed class LightSwitch : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform _lever;
        [SerializeField, Range(0f, 60f), Tooltip("上げた時と下げた時の傾き（度）")] private float _angle = 24f;

        private bool _isUp;

        public bool IsHold => false;

        private void Awake() => Tilt();

        public bool CanInteract(IHand hand) => true;

        public string GetTextKey(IHand hand) => TextKeys.LightSwitch;

        public void Interact(IHand hand, float deltaTime)
        {
            _isUp = !_isUp;
            Tilt();
            SoundPlayer.Play(SoundNames.Switch);
            Murmur.Say(TextKeys.MurmurLightSwitch);
        }

        private void Tilt() => _lever.localRotation = Quaternion.Euler(_isUp ? -_angle : _angle, 0f, 0f);
    }
}
