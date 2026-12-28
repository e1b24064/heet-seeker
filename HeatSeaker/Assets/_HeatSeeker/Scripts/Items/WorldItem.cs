using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Items
{
    /// <summary>部屋に置いてあるアイテム。見てEを押すと拾える。</summary>
    // 当たり判定はトリガーにする。歩く時に引っかからず、Guestの道や視線も塞がない
    [RequireComponent(typeof(BoxCollider))]
    public sealed class WorldItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData _data;

        public ItemKind Kind => _data.Kind;

        public bool IsHold => false;

        public bool CanInteract(IHand hand) => true;

        public string GetTextKey(IHand hand) => _data.NameKey;

        public void Interact(IHand hand, float deltaTime)
        {
            // 消えるのはフレームの終わりなので、入れ替わりで置く物と重ならないよう先に隠す
            gameObject.SetActive(false);
            Destroy(gameObject);
            hand.PickUp(_data, transform.position);
        }
    }
}
