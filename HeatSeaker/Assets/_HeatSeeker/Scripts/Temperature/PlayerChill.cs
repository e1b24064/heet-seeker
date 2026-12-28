using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// 体温から、今の症状を決める。急に切り替わらないよう、少しずつ変える。
    /// 画面、息、手の震え、音のこもりは、どれもここだけを見て動く。
    /// </summary>
    [RequireComponent(typeof(PlayerTemperature))]
    public sealed class PlayerChill : MonoBehaviour
    {
        [SerializeField, Min(0.01f), Tooltip("症状が変わる速さ。1秒に変わる量")] private float _changePerSecond = 0.35f;
        [SerializeField, Min(0.01f), Tooltip("凍死した時に、画面が凍りつく速さ")] private float _freezePerSecond = 0.6f;

        private PlayerTemperature _temperature;

        /// <summary>今出ている症状。</summary>
        public ColdSymptoms Current { get; private set; }

        private void Awake() => _temperature = GetComponent<PlayerTemperature>();

        private void Update()
        {
            bool isInColdAir = ColdAir.LossPerSecondAt(transform.position) > 0f;
            float speed = _temperature.IsFrozen ? _freezePerSecond : _changePerSecond;
            Current = Current.MoveTo(ColdSymptoms.At(_temperature.Percent, isInColdAir), speed * Time.deltaTime);
        }
    }
}
