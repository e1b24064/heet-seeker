using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>外の冷気が入り込んでいる範囲。中にいる間、体温が急に減る。</summary>
    public sealed class ColdAir : MonoBehaviour
    {
        private static readonly List<ColdAir> Active = new List<ColdAir>();

        [SerializeField, Min(0f), Tooltip("中にいる間、1秒で減る量（%）")] private float _lossPerSecond = 0.8f;
        [SerializeField, Tooltip("範囲の大きさ（m）")] private Vector3 _size = Vector3.one;

        /// <summary>今シーンにある冷気の全部。</summary>
        public static IReadOnlyList<ColdAir> All => Active;

        /// <summary>冷気がどこから入り込んでいるか。</summary>
        public ColdSource Source { get; private set; }

        /// <summary>館と一緒に、後から作った時に使う。</summary>
        /// <param name="size">範囲の大きさ（m）</param>
        /// <param name="lossPerSecond">中にいる間、1秒で減る量（%）</param>
        public void SetUp(ColdSource source, Vector3 size, float lossPerSecond)
        {
            Source = source;
            _size = size;
            _lossPerSecond = lossPerSecond;
        }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        /// <summary>その場所で、1秒に減る量（%）。冷気がなければ0。</summary>
        public static float LossPerSecondAt(Vector3 position)
        {
            float loss = 0f;
            foreach (ColdAir air in Active)
                if (air.Contains(position)) loss = Mathf.Max(loss, air._lossPerSecond);
            return loss;
        }

        /// <summary>その場所に、sourceから冷気が入り込んでいるか。</summary>
        public static bool IsFrom(ColdSource source, Vector3 position)
        {
            foreach (ColdAir air in Active)
                if (air.Source == source && air.Contains(position)) return true;
            return false;
        }

        private bool Contains(Vector3 position)
        {
            Vector3 offset = transform.InverseTransformPoint(position);
            return Mathf.Abs(offset.x) <= _size.x / 2f && Mathf.Abs(offset.y) <= _size.y / 2f
                && Mathf.Abs(offset.z) <= _size.z / 2f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position, _size);
        }
    }
}
