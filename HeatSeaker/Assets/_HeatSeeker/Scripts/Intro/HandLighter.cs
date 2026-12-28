using HeatSeeker.Fire;
using HeatSeeker.Items;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.Intro
{
    /// <summary>
    /// 館の外で手に持っているライター。使うキーで、館の中と同じように点けたり消したりする。
    /// まだ持ち物を増やせない場面なので、持ち替えたり置いたりはできない。
    /// </summary>
    public sealed class HandLighter : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private Lighter _lighter;
        [SerializeField] private HeldItem _hand;
        [SerializeField, Tooltip("手に持つ物。ライター")] private ItemData _item;
        [SerializeField, Tooltip("手が届く時は、ライターより扉を先にする")] private FrontDoor _door;

        private void Start() => _hand.Show(_item);

        private void Update()
        {
            if (_input.WasUsePressed && !_door.IsInReach) _lighter.Toggle();
        }
    }
}
