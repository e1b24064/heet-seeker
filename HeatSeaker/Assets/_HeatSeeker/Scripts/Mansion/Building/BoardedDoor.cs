using HeatSeeker.Core;
using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>板を釘で打ち付けた扉。何をしても開かない。</summary>
    public sealed class BoardedDoor : MonoBehaviour, IInteractable
    {
        public bool IsHold => false;

        public bool CanInteract(IHand hand) => false;

        public string GetTextKey(IHand hand) => TextKeys.BoardedUp;

        public void Interact(IHand hand, float deltaTime)
        {
        }
    }
}
