using System;
using HeatSeeker.Fire;
using HeatSeeker.Items;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 持ち物の操作。1、2、3で持ち替え、Eで拾うか使う、Qで置く。
    /// 使う相手が増えたら、「Eで使う」の部分を別のクラスに分ける（#15）。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerCapture))]
    public sealed class PlayerItems : MonoBehaviour
    {
        [SerializeField, Tooltip("Playerの子にしたMain Cameraを入れる")] private Transform _eyes;
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる")] private Lighter _lighter;
        [SerializeField, Tooltip("Main Cameraの子にしたHandを入れる")] private HeldItem _hand;
        [SerializeField, Tooltip("最初から持っている物。上から順に、1、2、3の枠に入る")]
        private ItemData[] _startItems = Array.Empty<ItemData>();
        [SerializeField, Min(0f), Tooltip("手が届く距離（m）")] private float _reach = 2f;
        [SerializeField, Min(0f), Tooltip("物を置ける距離（m）")] private float _placeReach = 1.5f;

        private PlayerInputReader _input;
        private PlayerCapture _capture;

        public Inventory Inventory { get; } = new Inventory();

        private bool IsHoldingLighter => IsHolding(ItemKind.Lighter);

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _capture = GetComponent<PlayerCapture>();
            for (int i = 0; i < _startItems.Length && i < Inventory.SlotCount; i++)
            {
                Inventory.Select(i);
                Inventory.PickUp(_startItems[i]);
            }
            Inventory.Select(0);
            _hand.Show(Inventory.Selected);
        }

        private void Update()
        {
            // 捕まっている間は、両手で払っている
            _hand.IsHidden = _capture.IsCaught;

            if (_input.TryGetSelectedSlot(out int slot)) Select(slot);
            else if (_input.WasUsePressed) Use();
            else if (_input.WasPlacePressed) Place();
        }

        private void Select(int slot)
        {
            Inventory.Select(slot);
            RefreshHand();
        }

        private void Use()
        {
            bool isLooking = Physics.Raycast(_eyes.position, _eyes.forward, out RaycastHit hit, _reach);
            WorldItem item = isLooking ? hit.collider.GetComponentInParent<WorldItem>() : null;
            Fireplace fireplace = isLooking ? hit.collider.GetComponentInParent<Fireplace>() : null;

            if (item != null) PickUp(item);
            else if (fireplace != null && !fireplace.IsBurning && IsHolding(ItemKind.Firewood)) AddWood(fireplace);
            else if (IsHoldingLighter) _lighter.Toggle();
        }

        private void PickUp(WorldItem item)
        {
            Vector3 position = item.transform.position;
            Quaternion rotation = FacingRotation();
            ItemData released = Inventory.PickUp(item.Data);
            item.Remove();

            if (released != null)
            {
                Instantiate(released.Placed, position, rotation);
                _hand.Release();
            }
            RefreshHand();
        }

        private void AddWood(Fireplace fireplace)
        {
            fireplace.AddWood();
            RemoveFromHand();
        }

        private void Place()
        {
            if (Inventory.Selected == null) return;
            if (!PlacementFinder.TryFind(_eyes.position, _eyes.forward, _placeReach, out Vector3 point)) return;

            Instantiate(Inventory.Selected.Placed, point, FacingRotation());
            RemoveFromHand();
        }

        private void RemoveFromHand()
        {
            Inventory.RemoveSelected();
            _hand.Release();
            RefreshHand();
        }

        private void RefreshHand()
        {
            _hand.Show(Inventory.Selected);
            // ライターが手から離れたら、火も消える
            if (!IsHoldingLighter) _lighter.Extinguish();
        }

        private bool IsHolding(ItemKind kind) => Inventory.Selected != null && Inventory.Selected.Kind == kind;

        // 置いた物は、Playerが見ている向きに合わせる
        private Quaternion FacingRotation() => transform.rotation;
    }
}
