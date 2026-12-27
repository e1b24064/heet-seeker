using HeatSeeker.Items;
using UnityEngine;

namespace HeatSeeker.Interaction
{
    /// <summary>調べられる物から見た、Playerの手。持ち物の仕組みそのものは見せない。</summary>
    public interface IHand
    {
        /// <summary>手の持ち主がいる場所。</summary>
        Vector3 Position { get; }

        /// <summary>火の点いたライターを持っているか。</summary>
        bool HasFire { get; }

        /// <summary>今手に持っている物。手ぶらならnull。</summary>
        ItemData Held { get; }

        /// <summary>その種類の物を、今手に持っているか。</summary>
        bool IsHolding(ItemKind kind);

        /// <summary>手に持っている物を使い切る。</summary>
        void Consume();

        /// <summary>手に持っている物を、別の物に変える。</summary>
        void Replace(ItemData item);

        /// <summary>拾う。持ち物が満杯なら、手の物をその場所に置いて入れ替える。</summary>
        void PickUp(ItemData item, Vector3 position);
    }
}
