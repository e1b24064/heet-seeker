using UnityEngine;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>手のメニューの文字。操作を左、体の感じを右、持っている物の名前と説明と3つの枠を下に出す。</summary>
    public sealed class InventoryView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Text _feeling;
        [SerializeField] private Text _itemName;
        [SerializeField] private Text _itemAbout;
        [SerializeField, Tooltip("枠の番号。1から順に並べる")] private Text[] _slots;

        [Header("枠の番号の色")]
        [SerializeField] private Color _selectedColor = new Color(0.75f, 0.08f, 0.06f);
        [SerializeField] private Color _filledColor = new Color(0.8f, 0.82f, 0.85f);
        [SerializeField] private Color _emptyColor = new Color(0.3f, 0.31f, 0.34f);

        /// <summary>出すか。後ろの景色と一緒に切り替わるように、すぐに出して、すぐに消す。</summary>
        public bool IsVisible { set => _group.alpha = value ? 1f : 0f; }

        private void Awake()
        {
            IsVisible = false;
            LanguageSize.Attach(_feeling);
            LanguageSize.Attach(_itemAbout);
        }

        public void SetFeeling(string feeling) => _feeling.text = feeling;

        public void SetItem(string itemName, string about)
        {
            _itemName.text = itemName;
            _itemAbout.text = about;
        }

        /// <param name="index">枠。0から数える</param>
        public void SetSlot(int index, bool isSelected, bool isFilled) =>
            _slots[index].color = isSelected ? _selectedColor : isFilled ? _filledColor : _emptyColor;
    }
}
