using HeatSeeker.Core;
using HeatSeeker.Items;
using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>持ち物と体温を読み取り、メニューの手と文字に伝える。Player側は、画面のことを知らない。</summary>
    public sealed class InventoryPresenter : MonoBehaviour
    {
        [SerializeField] private InventoryView _view;
        [SerializeField] private MenuHand _hand;
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField] private PlayerBrowsing _browsing;
        [SerializeField] private PlayerItems _items;
        [SerializeField] private PlayerTemperature _temperature;

        private int _percent = -1;

        // Playerが持ち替えた後に読む
        private void LateUpdate()
        {
            _view.IsVisible = _browsing.IsOpen;
            _hand.IsOpen = _browsing.IsOpen;
            if (!_browsing.IsOpen) return;

            ShowTemperature();
            ShowItems(_items.Inventory);
        }

        private void ShowTemperature()
        {
            // 0%と出るのは、凍死した時だけにする
            int percent = Mathf.CeilToInt(_temperature.Percent);
            if (percent == _percent) return;

            _percent = percent;
            _view.SetTemperature(percent, _texts.Get(ColdFeeling.KeyOf(percent)));
            _hand.SetTemperature(percent);
        }

        private void ShowItems(Inventory inventory)
        {
            ItemData held = inventory.Selected;
            _hand.Hold(held, inventory.SelectedIndex);
            _view.SetItemName(_texts.Get(held == null ? TextKeys.EmptySlot : held.NameKey));
            for (int i = 0; i < Inventory.SlotCount; i++)
                _view.SetSlot(i, i == inventory.SelectedIndex, inventory[i] != null);
        }
    }
}
