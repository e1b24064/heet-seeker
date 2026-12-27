using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// このオブジェクトの子にある床や壁から、Guestが歩ける範囲を作る。
    /// 館は毎回変わるので、あらかじめ作っておかず、始まった時に作る。
    /// </summary>
    // Guestが動き出すより先に作っておく
    [DefaultExecutionOrder(-100)]
    public sealed class WalkableArea : MonoBehaviour
    {
        private const int HumanoidAgentType = 0;

        [SerializeField, Min(0.1f), Tooltip("Guestの体の半径（m）。大きいと狭い扉を通れない")]
        private float _agentRadius = 0.3f;
        [SerializeField, Min(0.1f), Tooltip("Guestの高さ（m）")]
        private float _agentHeight = 2f;
        [SerializeField, Min(0f), Tooltip("越えられる段差（m）")]
        private float _agentClimb = 0.3f;

        private NavMeshDataInstance _instance;

        private void Awake() => Build();

        private void OnDestroy() => Clear();

        /// <summary>歩ける範囲を作り直す。間取りを並べ終えた後に呼ぶ。</summary>
        public void Build()
        {
            Clear();

            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(transform, Physics.AllLayers, NavMeshCollectGeometry.PhysicsColliders,
                0, IgnoreDoors(), sources);

            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(HumanoidAgentType);
            settings.agentRadius = _agentRadius;
            settings.agentHeight = _agentHeight;
            settings.agentClimb = _agentClimb;

            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, CalculateBounds(),
                Vector3.zero, Quaternion.identity);
            _instance = NavMesh.AddNavMeshData(data);
        }

        // 閉まった扉を壁として扱うと、Guestが隣の部屋へ行けなくなる。凍っている間だけ、扉が自分で道を塞ぐ
        private List<NavMeshBuildMarkup> IgnoreDoors()
        {
            var markups = new List<NavMeshBuildMarkup>();
            foreach (Door door in GetComponentsInChildren<Door>())
                markups.Add(new NavMeshBuildMarkup { root = door.transform, ignoreFromBuild = true });
            return markups;
        }

        private void Clear()
        {
            if (_instance.valid) _instance.Remove();
        }

        private Bounds CalculateBounds()
        {
            Collider[] colliders = GetComponentsInChildren<Collider>();
            if (colliders.Length == 0) return new Bounds(transform.position, Vector3.one);

            Bounds bounds = colliders[0].bounds;
            foreach (Collider part in colliders) bounds.Encapsulate(part.bounds);
            bounds.Expand(1f);
            return bounds;
        }
    }
}
