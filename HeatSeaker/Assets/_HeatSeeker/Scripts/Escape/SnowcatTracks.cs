using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Escape
{
    /// <summary>除雪車のキャタピラと車輪を、進んだ距離だけ回す。動かさない間は、何も計算しない。</summary>
    public sealed class SnowcatTracks : MonoBehaviour
    {
        [SerializeField, Tooltip("左右の、鉄の歯の形")] private MeshFilter[] _cleats;
        [SerializeField, Tooltip("車輪。大きさ（Scaleのy）が半径になる")] private Transform[] _wheels;
        [SerializeField, Min(0.01f), Tooltip("歯の幅の半分（m）")] private float _halfWidth = 0.21f;

        private readonly List<Vector3> _corners = new List<Vector3>();
        private Mesh _mesh;
        private float _distance;

        /// <summary>前へ進んだ分だけ回す。空回りさせる時は、車体を動かさずに呼ぶ。</summary>
        /// <param name="meters">進んだ距離。後ろへ下がる時は負の数</param>
        public void Roll(float meters)
        {
            if (_mesh == null) CopyMesh();

            _distance = Mathf.Repeat(_distance + meters, TrackLoop.Length);
            TrackLoop.WriteCleats(_distance, _halfWidth, _corners);
            _mesh.SetVertices(_corners);
            _mesh.RecalculateNormals();

            foreach (Transform wheel in _wheels)
                wheel.Rotate(meters / wheel.localScale.y * Mathf.Rad2Deg, 0f, 0f);
        }

        // 元の形を書き換えないように、写しを動かす。左右は同じ動きなので、1つを使い回す
        private void CopyMesh()
        {
            _mesh = Instantiate(_cleats[0].sharedMesh);
            foreach (MeshFilter side in _cleats) side.sharedMesh = _mesh;
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}
