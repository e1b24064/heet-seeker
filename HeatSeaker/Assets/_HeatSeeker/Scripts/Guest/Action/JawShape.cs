using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>裂けた頭の、顎のあたりの頂点だけを上下に動かせるようにした形。</summary>
    public sealed class JawShape
    {
        private readonly Mesh _mesh;
        private readonly Vector3[] _rest;
        private readonly Vector3[] _moved;
        private readonly float[] _weights;
        private readonly Vector3 _up;

        /// <param name="head">頭の全体。高さは、ここから測る</param>
        /// <param name="heights">動き始める高さと、一番大きく動く高さ（m）</param>
        public JawShape(MeshFilter filter, Transform head, Vector2 heights)
        {
            // 元の形を書き換えないように、写しを動かす
            _mesh = Object.Instantiate(filter.sharedMesh);
            filter.sharedMesh = _mesh;
            _rest = _mesh.vertices;
            _moved = _mesh.vertices;
            _weights = new float[_rest.Length];
            Transform place = filter.transform;
            for (int i = 0; i < _rest.Length; i++)
            {
                float height = head.InverseTransformPoint(place.TransformPoint(_rest[i])).y;
                _weights[i] = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(heights.x, heights.y, height));
            }
            _up = place.InverseTransformVector(head.TransformVector(Vector3.up));
        }

        /// <summary>顎を上げる。負の値なら、下げて口を開ける。</summary>
        /// <param name="distance">動かす距離（m）</param>
        public void Close(float distance)
        {
            for (int i = 0; i < _rest.Length; i++) _moved[i] = _rest[i] + _up * (_weights[i] * distance);
            _mesh.vertices = _moved;
        }

        /// <summary>作った写しを捨てる。</summary>
        public void Clear() => Object.Destroy(_mesh);
    }
}
