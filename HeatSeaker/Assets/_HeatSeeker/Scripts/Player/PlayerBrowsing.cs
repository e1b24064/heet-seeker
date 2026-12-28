using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 手のメニューの操作。Tabで開け閉めし、AとDで持ち替える。時間は止まらないので、歩き出すとすぐ閉じて逃げられる。
    /// どう見えるかは知らない。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerItems))]
    public sealed class PlayerBrowsing : MonoBehaviour
    {
        private PlayerInputReader _input;
        private PlayerItems _items;
        private bool _wasOpen;

        public bool IsOpen => _input.IsBrowsing;

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _items = GetComponent<PlayerItems>();
        }

        private void Update()
        {
            Browse();
            if (_wasOpen != IsOpen) SoundPlayer.Play(SoundNames.HandMenu);
            _wasOpen = IsOpen;
        }

        private void Browse()
        {
            if (_input.WasInventoryPressed) _input.IsBrowsing = !IsOpen;
            if (!IsOpen) return;

            // 捕まった時、凍えた時、脱出した時は、操作が止められる
            if (_input.IsLocked || _input.WasWalkAwayPressed) _input.IsBrowsing = false;
            else if (_input.ItemStep != 0) _items.SelectNext(_input.ItemStep);
        }
    }
}
