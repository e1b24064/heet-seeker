using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>炎の舌1枚の揺らぎ。背が伸び縮みし、先が左右に傾く。並べた1枚ずつが、違う動きになる。</summary>
    public sealed class FlameTongue : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f), Tooltip("伸び縮みの大きさ")] private float _stretch = 0.35f;
        [SerializeField, Range(0f, 45f), Tooltip("傾く角度（度）")] private float _lean = 11f;
        [SerializeField, Min(0f), Tooltip("揺らぎの速さ")] private float _speed = 4.5f;

        private Vector3 _scale;
        private float _seed;

        private void Awake()
        {
            _scale = transform.localScale;
            _seed = Random.value * 100f;
        }

        private void Update()
        {
            float time = Time.time * _speed;
            float height = 1f + Wave(time, 0f) * _stretch;
            transform.localScale = new Vector3(_scale.x * (1f - Wave(time, 31f) * _stretch * 0.4f), _scale.y * height, _scale.z);
            transform.localRotation = Quaternion.Euler(0f, 0f, Wave(time * 0.7f, 67f) * _lean);
        }

        // なめらかにつながる乱れ。-1〜1
        private float Wave(float time, float offset) => Mathf.PerlinNoise(_seed + offset, time) * 2f - 1f;
    }
}
