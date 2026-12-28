using System;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 館の玄関の扉。近くで見ながら使うキーを押すと、中へ入る。
    /// 館の中の扉と違って、まだ持ち物も体温もない場面なので、Playerの持ち物とは関係なく動く。
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class FrontDoor : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField, Tooltip("主人公のカメラ")] private Transform _eyes;
        [SerializeField, Min(0f), Tooltip("手が届く距離（m）")] private float _reach = 2.4f;

        private Collider _collider;
        private bool _isOpened;

        /// <summary>今見ていて、手が届くか。</summary>
        public bool IsInReach { get; private set; }

        /// <summary>扉を開けた。1回だけ呼ばれる。</summary>
        public event Action Opened;

        private void Awake() => _collider = GetComponent<Collider>();

        private void Update()
        {
            IsInReach = !_isOpened && _input.isActiveAndEnabled
                && _collider.Raycast(new Ray(_eyes.position, _eyes.forward), out RaycastHit _, _reach);
            if (!IsInReach || !_input.WasUsePressed) return;

            _isOpened = true;
            IsInReach = false;
            Opened?.Invoke();
        }
    }
}
