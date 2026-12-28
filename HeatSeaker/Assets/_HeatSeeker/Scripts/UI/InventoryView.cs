using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>手のメニューの文字。体温とひとことを左に、持っている物の名前と3つの枠を右に出す。</summary>
    public sealed class InventoryView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Text _temperature;
        [SerializeField] private Text _feeling;
        [SerializeField] private Text _itemName;
        [SerializeField, Tooltip("枠の番号。1から順に並べる")] private Text[] _slots;

        [Header("枠の番号の色")]
        [SerializeField] private Color _selectedColor = new Color(0.75f, 0.08f, 0.06f);
        [SerializeField] private Color _filledColor = new Color(0.8f, 0.82f, 0.85f);
        [SerializeField] private Color _emptyColor = new Color(0.3f, 0.31f, 0.34f);
        [SerializeField, Min(0.01f), Tooltip("出るのと消えるのにかかる秒数")] private float _fadeSeconds = 0.15f;

        public bool IsVisible { get; set; }

        private void Awake() => _group.alpha = 0f;

        public void SetTemperature(int percent, string feeling)
        {
            _temperature.text = $"{percent}%";
            _feeling.text = feeling;
        }

        public void SetItemName(string itemName) => _itemName.text = itemName;

        /// <param name="index">枠。0から数える</param>
        public void SetSlot(int index, bool isSelected, bool isFilled) =>
            _slots[index].color = isSelected ? _selectedColor : isFilled ? _filledColor : _emptyColor;

        private void Update() =>
            _group.alpha = Mathf.MoveTowards(_group.alpha, IsVisible ? 1f : 0f, Time.deltaTime / _fadeSeconds);
    }
}
