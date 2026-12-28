namespace HeatSeeker.Items
{
    /// <summary>
    /// 持ち物3枠の状態。使って空いた枠は詰めないので、番号と物の位置は変わらない。
    /// </summary>
    public sealed class Inventory
    {
        public const int SlotCount = 3;

        private readonly ItemData[] _slots = new ItemData[SlotCount];

        /// <summary>選んでいる枠。0〜2。</summary>
        public int SelectedIndex { get; private set; }

        /// <summary>手に持っている物。空の枠を選んでいる時はnull。</summary>
        public ItemData Selected => _slots[SelectedIndex];

        /// <summary>その枠に入っている物。空ならnull。</summary>
        public ItemData this[int index] => _slots[index];

        /// <summary>枠を選ぶ。空の枠も選べる（手ぶらになる）。</summary>
        public void Select(int index) => SelectedIndex = index;

        /// <summary>隣の枠を選ぶ。端まで行くと、反対の端に回る。</summary>
        /// <param name="step">1で次、-1で前</param>
        public void SelectNext(int step) => SelectedIndex = (SelectedIndex + step + SlotCount) % SlotCount;

        /// <summary>
        /// 拾う。手ぶらなら手に持ち、そうでなければ空いている一番小さい番号の枠に入れる。
        /// 満杯なら、手に持っている物と入れ替える。
        /// </summary>
        /// <returns>入れ替わりで手から出た物。なければnull</returns>
        public ItemData PickUp(ItemData item)
        {
            int index = FindEmpty();
            if (index >= 0)
            {
                _slots[index] = item;
                return null;
            }

            ItemData released = Selected;
            _slots[SelectedIndex] = item;
            return released;
        }

        /// <summary>手に持っている物を、同じ枠のまま別の物に変える。</summary>
        public void ReplaceSelected(ItemData item) => _slots[SelectedIndex] = item;

        /// <summary>手に持っている物をなくす。置いた時と、使い切った時に呼ぶ。</summary>
        /// <returns>なくした物。手ぶらならnull</returns>
        public ItemData RemoveSelected()
        {
            ItemData removed = Selected;
            _slots[SelectedIndex] = null;
            return removed;
        }

        private int FindEmpty()
        {
            if (Selected == null) return SelectedIndex;
            for (int i = 0; i < SlotCount; i++)
            {
                if (_slots[i] == null) return i;
            }
            return -1;
        }
    }
}
