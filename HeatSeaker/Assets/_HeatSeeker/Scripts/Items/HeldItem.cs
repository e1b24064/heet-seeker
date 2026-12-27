using HeatSeeker.Fire;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatSeeker.Items
{
    /// <summary>
    /// 手に持っている物の見た目。持ち替える時は、下げてから次の物を上げる。Main Cameraの子に付ける。
    /// </summary>
    public sealed class HeldItem : MonoBehaviour
    {
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる。手のライターの炎を合わせる")]
        private Lighter _lighter;
        [SerializeField, Min(0.01f), Tooltip("上げる、下げるのそれぞれにかかる秒数")]
        private float _moveSeconds = 0.18f;
        [SerializeField, Min(0f), Tooltip("画面の外まで下げる距離（m）")]
        private float _dropDistance = 0.35f;
        [SerializeField, Tooltip("氷に火を当てる時などに、手を伸ばす向きと距離（m）")]
        private Vector3 _reachOffset = new Vector3(-0.09f, 0.05f, 0.14f);

        private ItemData _wanted;
        private ItemData _shown;
        private GameObject _model;
        private float _raised;
        private float _reached;

        /// <summary>trueの間は、手を画面の外に下げておく。</summary>
        public bool IsHidden { get; set; }

        /// <summary>trueの間は、手を前へ伸ばす。</summary>
        public bool IsReaching { get; set; }

        /// <summary>この物に持ち替える。nullなら手ぶらになる。</summary>
        public void Show(ItemData item) => _wanted = item;

        /// <summary>手から物が離れた。下げる動きをせずに、すぐ消す。</summary>
        public void Release()
        {
            _raised = 0f;
            ReplaceModel(null);
        }

        private void Update()
        {
            if (_shown != _wanted && _raised <= 0f) ReplaceModel(_wanted);

            bool isUp = _shown != null && _shown == _wanted && !IsHidden;
            _raised = Mathf.MoveTowards(_raised, isUp ? 1f : 0f, Time.deltaTime / _moveSeconds);
            _reached = Mathf.MoveTowards(_reached, IsReaching ? 1f : 0f, Time.deltaTime / _moveSeconds);
            Pose();
        }

        private void ReplaceModel(ItemData item)
        {
            if (_model != null) Destroy(_model);
            _model = null;
            _shown = item;
            if (item == null) return;

            _model = Instantiate(item.Model, transform);
            // 目の前にある物の影が、部屋いっぱいに伸びないようにする
            foreach (Renderer part in _model.GetComponentsInChildren<Renderer>(true))
                part.shadowCastingMode = ShadowCastingMode.Off;

            var flame = _model.GetComponent<LighterFlame>();
            if (flame != null) flame.Follow(_lighter);
            Pose();
        }

        private void Pose()
        {
            if (_model == null) return;
            float lowered = 1f - Mathf.SmoothStep(0f, 1f, _raised);
            _model.transform.localPosition = _shown.HoldPosition + Vector3.down * (_dropDistance * lowered)
                + _reachOffset * Mathf.SmoothStep(0f, 1f, _reached);
            _model.transform.localRotation =
                Quaternion.Euler(30f * lowered, 0f, 0f) * Quaternion.Euler(_shown.HoldAngles);
        }
    }
}
