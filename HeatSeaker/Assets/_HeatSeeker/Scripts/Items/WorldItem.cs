using UnityEngine;

namespace HeatSeeker.Items
{
    /// <summary>部屋に置いてあるアイテム。見て使うと拾える。</summary>
    // 当たり判定はトリガーにする。歩く時に引っかからず、Guestの道や視線も塞がない
    [RequireComponent(typeof(BoxCollider))]
    public sealed class WorldItem : MonoBehaviour
    {
        [SerializeField] private ItemData _data;

        public ItemData Data => _data;

        /// <summary>拾われて、部屋からなくなる。</summary>
        public void Remove()
        {
            // 消えるのはフレームの終わりなので、同じ場所に置く物の邪魔をしないよう先に隠す
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
