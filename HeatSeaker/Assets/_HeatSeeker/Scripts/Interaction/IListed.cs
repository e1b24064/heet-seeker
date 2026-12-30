using System.Collections.Generic;

namespace HeatSeeker.Interaction
{
    /// <summary>見ている時に、足りない物の名前も並べて出す物。</summary>
    public interface IListed
    {
        /// <summary>並べる物の名前（TextKeys）。中身が変わった時は、別の一覧にして返す。並べない時はnull。</summary>
        IReadOnlyList<string> GetListedKeys(IHand hand);
    }
}
