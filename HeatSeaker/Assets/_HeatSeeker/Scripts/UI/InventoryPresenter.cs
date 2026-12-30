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
        [SerializeField, Tooltip("Main Cameraに付いている")] private InventoryStage _stage;
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField] private PlayerBrowsing _browsing;
        [SerializeField] private PlayerItems _items;
        [SerializeField] private PlayerTemperature _temperature;

        private int _percent = -1;

        private void OnEnable() => GameSettings.LanguageChanged += ForgetTemperature;

        private void OnDisable() => GameSettings.LanguageChanged -= ForgetTemperature;

        // 次に開いた時に、新しい言語で書き直す
        private void ForgetTemperature() => _percent = -1;

        // Playerが持ち替えた後に読む
        private void LateUpdate()
        {
            _view.IsVisible = _browsing.IsOpen;
            _hand.IsOpen = _browsing.IsOpen;
            _stage.ShowOnlyHand(_browsing.IsOpen);
            if (!_browsing.IsOpen) return;

            ShowTemperature();
            ShowItems(_items.Inventory);
        }

        private void ShowTemperature()
        {
            int percent = _temperature.WholePercent;
            if (percent == _percent) return;

            _percent = percent;
            _view.SetFeeling(_texts.Get(ColdFeeling.KeyOf(percent)));
            _hand.SetTemperature(percent);
        }

        private static string AboutKeyOf(ItemData item) =>
            item.Kind == ItemKind.Lighter && Murmur.Knows(TextKeys.LighterAboutHunted) ? TextKeys.LighterAboutHunted : item.AboutKey;

        private void ShowItems(Inventory inventory)
        {
            ItemData held = inventory.Selected;
            _hand.Hold(held, inventory.SelectedIndex);
            if (held == null) _view.SetItem(_texts.Get(TextKeys.EmptySlot), string.Empty);
            else _view.SetItem(_texts.Get(held.NameKey), _texts.Get(AboutKeyOf(held)));
            for (int i = 0; i < Inventory.SlotCount; i++)
                _view.SetSlot(i, i == inventory.SelectedIndex, inventory[i] != null);
        }
    }
}
