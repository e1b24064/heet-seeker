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
        [SerializeField, Min(0f), Tooltip("暖炉のそばにいる間、1秒で戻る量（%）")]
        private float _recoverPerSecond = 4f;

        private PlayerTemperature _temperature;

        private void Awake() => _temperature = GetComponent<PlayerTemperature>();

        private void Update()
        {
            foreach (Fireplace fireplace in Fireplace.All)
            {
                if (!fireplace.IsSafeAt(transform.position)) continue;

                _temperature.Change(_recoverPerSecond * Time.deltaTime);
                return;
            }
        }
    }
}
