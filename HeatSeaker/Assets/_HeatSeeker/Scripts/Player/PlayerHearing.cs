using HeatSeeker.Audio;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>冷えるほど、周りの音をこもらせる。</summary>
    [RequireComponent(typeof(PlayerChill))]
    public sealed class PlayerHearing : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f), Tooltip("凍え死ぬ直前のこもり具合。強すぎると、Guestの足音も聞こえなくなる")]
        private float _strongest = 0.8f;

        private PlayerChill _chill;

        private void Awake() => _chill = GetComponent<PlayerChill>();

        private void Update() => SoundPlayer.Muffling = _chill.Current.Muffling * _strongest;

        private void OnDisable() => SoundPlayer.Muffling = 0f;
    }
}
