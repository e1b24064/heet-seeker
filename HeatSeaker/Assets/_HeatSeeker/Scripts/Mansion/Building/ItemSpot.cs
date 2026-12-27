using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>アイテムを置ける場所の印。家具の上や棚に付ける。</summary>
    public sealed class ItemSpot : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.08f);
        }
    }
}
