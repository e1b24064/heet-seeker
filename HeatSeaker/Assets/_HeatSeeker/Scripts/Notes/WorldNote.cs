using System;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Notes
{
    /// <summary>館に置いてあるメモ。見てEを押すと、読んだことにして消える。持ち物の枠は使わない。</summary>
    // 当たり判定は、アイテムと同じ理由でトリガーにする
    [RequireComponent(typeof(BoxCollider))]
    public sealed class WorldNote : MonoBehaviour, IInteractable
    {
        private int _number;

        /// <summary>どれかのメモを拾った時に、その番号で呼ばれる。</summary>
        public static event Action<int> PickedUp;

        public bool IsHold => false;

        /// <param name="number">何枚目のメモか。0から数える</param>
        public void SetUp(int number) => _number = number;

        public bool CanInteract(IHand hand) => true;

        public string GetTextKey(IHand hand) => TextKeys.ReadNote;

        public void Interact(IHand hand, float deltaTime)
        {
            // 消えるのはフレームの終わりなので、もう一度拾えないよう先に隠す
            gameObject.SetActive(false);
            Destroy(gameObject);
            NoteRecord.MarkRead(_number);
            PickedUp?.Invoke(_number);
        }
    }
}
