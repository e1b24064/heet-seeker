using System;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Fire;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 持ち物の操作。1、2、3かマウスホイールで持ち替え、Qで置く。
    /// 「使う」キーの行き先はPlayerInteractionが決め、こちらは手としての動きだけを受け持つ。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerCapture))]
    public sealed class PlayerItems : MonoBehaviour, IHand
    {
        [SerializeField, Tooltip("Playerの子にしたMain Cameraを入れる")] private Transform _eyes;
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる")] private Lighter _lighter;
        [SerializeField, Tooltip("Main Cameraの子にしたHandを入れる")] private HeldItem _hand;
        [SerializeField, Tooltip("最初から持っている物。上から順に、1、2、3の枠に入る")]
        private ItemData[] _startItems = Array.Empty<ItemData>();
        [SerializeField, Min(0f), Tooltip("物を置ける距離（m）")] private float _placeReach = 1.5f;

        [SerializeField, Min(0f), Tooltip("ブランデーで、走ってもスタミナが減らない秒数")] private float _brandySeconds = 15f;

        private PlayerInputReader _input;
        private PlayerCapture _capture;
        private PlayerTemperature _temperature;
        private PlayerMovement _movement;

        public Inventory Inventory { get; } = new Inventory();

        /// <summary>拾った時。</summary>
        public event Action<ItemKind> PickedUp;

        /// <summary>使って、手からなくなった時。置いただけの時は呼ばれない。</summary>
        public event Action<ItemKind> Used;

        public ItemData Held => Inventory.Selected;

        /// <summary>カイロを手に持っていて、使えるか。</summary>
        public bool CanUseWarmer => IsHolding(ItemKind.HandWarmer);

        /// <summary>ブランデーを手に持っていて、飲めるか。</summary>
        public bool CanDrinkBrandy => IsHolding(ItemKind.Brandy);

        public bool HasFire => IsHoldingLighter && _lighter.IsLit;

        private bool IsHoldingLighter => IsHolding(ItemKind.Lighter);

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _capture = GetComponent<PlayerCapture>();
            _temperature = GetComponent<PlayerTemperature>();
            _movement = GetComponent<PlayerMovement>();
            for (int i = 0; i < _startItems.Length && i < Inventory.SlotCount; i++)
            {
                Inventory.Select(i);
                Inventory.PickUp(_startItems[i]);
                Murmur.Learn(_startItems[i].AboutKey);
            }
            Inventory.Select(0);
            _hand.Show(Inventory.Selected);
        }

        private void Update()
        {
            // 捕まっている間は、両手で払っている
            // 手のメニューでは、同じ物をメニューの手が持つ
            // 凍えて倒れる時は、手から力が抜ける
            _hand.IsHidden = _capture.IsCaught || _input.IsBrowsing || _capture.IsFrozen;
            if (_capture.IsFrozen && !_capture.IsCaught) _lighter.Extinguish();

            if (_input.TryGetSelectedSlot(out int slot)) Select(slot);
            else if (_input.WheelStep != 0) SelectNextFilled(_input.WheelStep);
            else if (_input.WasPlacePressed) Place();
        }

        private void Select(int slot)
        {
            ItemData before = Held;
            Inventory.Select(slot);
            if (Held != before) SoundPlayer.Play(SoundNames.SwapItem);
            RefreshHand();
        }

        /// <summary>隣の枠の物に持ち替える。</summary>
        /// <param name="step">1で次、-1で前</param>
        public void SelectNext(int step)
        {
            Inventory.SelectNext(step);
            SoundPlayer.Play(SoundNames.SwapItem);
            RefreshHand();
        }

        private void SelectNextFilled(int step)
        {
            if (!Inventory.TrySelectNextFilled(step)) return;

            SoundPlayer.Play(SoundNames.SwapItem);
            RefreshHand();
        }

        /// <summary>手の動きを変える。</summary>
        public void SetMotion(HandMotion motion) => _hand.Motion = motion;

        /// <summary>手に持っている物を、1回押すだけで使う。</summary>
        public void UseInHand()
        {
            if (IsHoldingLighter) _lighter.Toggle();
            else if (CanUseWarmer) UseWarmer();
            else if (CanDrinkBrandy) DrinkBrandy();
        }

        // 袋を開けて、服の中に入れる。手からはなくなる
        private void UseWarmer()
        {
            _temperature.UseWarmer();
            SoundPlayer.Play(SoundNames.NoteOpen);
            Consume();
        }

        // 追われながらでも使えるように、一口で飲み干す
        private void DrinkBrandy()
        {
            _movement.KeepStamina(_brandySeconds);
            _temperature.DrinkBrandy(_brandySeconds);
            SoundPlayer.Play(SoundNames.DrinkBrandy);
            Consume();
        }

        public bool IsHolding(ItemKind kind) => Inventory.Selected != null && Inventory.Selected.Kind == kind;

        public void PickUp(ItemData item, Vector3 position)
        {
            SoundPlayer.PlayAt(ItemSounds.Of(item.Kind), position);
            Murmur.SayOnce(item.AboutKey);
            ItemData released = Inventory.PickUp(item);
            if (released != null)
            {
                Instantiate(released.Placed, position, FacingRotation());
                _hand.Release();
            }
            RefreshHand();
            PickedUp?.Invoke(item.Kind);
        }

        public void Consume()
        {
            ItemKind used = Held.Kind;
            RemoveHeld();
            Used?.Invoke(used);
        }

        private void RemoveHeld()
        {
            Inventory.RemoveSelected();
            _hand.Release();
            RefreshHand();
        }

        public void Replace(ItemData item)
        {
            Inventory.ReplaceSelected(item);
            Murmur.SayOnce(item.AboutKey);
            _hand.ChangeInto(item);
        }

        private void Place()
        {
            if (Inventory.Selected == null) return;
            if (!PlacementFinder.TryFind(_eyes.position, _eyes.forward, _placeReach, out Vector3 point)) return;

            Instantiate(Inventory.Selected.Placed, point, FacingRotation());
            SoundPlayer.PlayAt(ItemSounds.Of(Inventory.Selected.Kind), point);
            RemoveHeld();
        }

        private void RefreshHand()
        {
            _hand.Show(Inventory.Selected);
            // ライターが手から離れたら、火も消える
            if (!IsHoldingLighter) _lighter.Extinguish();
        }

        // 置いた物は、Playerが見ている向きに合わせる
        private Quaternion FacingRotation() => transform.rotation;
    }
}
