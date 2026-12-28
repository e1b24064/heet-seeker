using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeatSeeker.UI
{
    /// <summary>マウスを重ねただけで選ぶ。キーで選んだ物とマウスの下の物が、別々に光らないようにする。</summary>
    [RequireComponent(typeof(Selectable))]
    public sealed class SelectOnHover : MonoBehaviour, IPointerEnterHandler
    {
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (GetComponent<Selectable>().IsInteractable()) EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }
}
