using HeatSeeker.Fire;
using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// 燃えている暖炉の近くにいる間、Playerの体温を戻す。
    /// </summary>
    [RequireComponent(typeof(PlayerTemperature))]
    public sealed class FireplaceWarmth : MonoBehaviour
    {
        private const float SecondsPerMinute = 60f;

        [SerializeField, Min(0f), Tooltip("暖炉のそばに1分いた時に戻る量（%）")]
        private float _recoverPerMinute = 40f;

        private PlayerTemperature _temperature;

        private void Awake() => _temperature = GetComponent<PlayerTemperature>();

        private void Update()
        {
            foreach (Fireplace fireplace in Fireplace.All)
            {
                if (!fireplace.IsSafeAt(transform.position)) continue;

                _temperature.Change(_recoverPerMinute / SecondsPerMinute * Time.deltaTime);
                return;
            }
        }
    }
}
