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
        private static readonly int SelfGlow = Shader.PropertyToID("_SelfGlow");

        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる。手のライターの炎を合わせる")]
        private Lighter _lighter;
        [SerializeField, Min(0.01f), Tooltip("上げる、下げるのそれぞれにかかる秒数")]
        private float _moveSeconds = 0.18f;
        [SerializeField, Min(0f), Tooltip("画面の外まで下げる距離（m）")]
        private float _dropDistance = 0.35f;
        [SerializeField, Tooltip("口元へ運ぶ向きと距離（m）")]
        private Vector3 _drinkOffset = new Vector3(-0.14f, 0.1f, -0.15f);
        [SerializeField, Tooltip("飲む時に傾ける角度（度）")]
        private Vector3 _drinkAngles = new Vector3(-60f, 0f, 0f);
        [SerializeField, Tooltip("氷に火を当てる時などに、手を伸ばす向きと距離（m）")]
        private Vector3 _reachOffset = new Vector3(-0.09f, 0.05f, 0.14f);

        [SerializeField, Range(0f, 1f), Tooltip("ライター以外の物が、暗闇でうっすら見える明るさ。周りは照らさない")]
        private float _glow = 0.2f;

        private ItemData _wanted;
        private ItemData _shown;
        private GameObject _model;
        private float _raised;
        private float _reached;
        private float _drunk;

        /// <summary>trueの間は、手を画面の外に下げておく。</summary>
        public bool IsHidden { get; set; }

        /// <summary>手の動き。</summary>
        public HandMotion Motion { get; set; }

        /// <summary>この物に持ち替える。nullなら手ぶらになる。</summary>
        public void Show(ItemData item) => _wanted = item;

        /// <summary>手の中で、別の物に変わる。持ち替える動きはしない。</summary>
        public void ChangeInto(ItemData item)
        {
            _wanted = item;
            ReplaceModel(item);
        }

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
            _reached = MoveTo(_reached, HandMotion.Reach);
            _drunk = MoveTo(_drunk, HandMotion.Drink);
            Pose();
        }

        private float MoveTo(float current, HandMotion motion) =>
            Mathf.MoveTowards(current, Motion == motion ? 1f : 0f, Time.deltaTime / _moveSeconds);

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
            // ライターは、火を点ければ見える
            if (item.Kind != ItemKind.Lighter) LightUp();

            var flame = _model.GetComponent<LighterFlame>();
            if (flame != null) flame.Follow(_lighter);
            Pose();
        }

        // 熱ではないので、Guestは気づかない
        private void LightUp()
        {
            var block = new MaterialPropertyBlock();
            block.SetFloat(SelfGlow, _glow);
            foreach (Renderer part in _model.GetComponentsInChildren<Renderer>(true)) part.SetPropertyBlock(block);
        }

        private void Pose()
        {
            if (_model == null) return;
            float lowered = 1f - Mathf.SmoothStep(0f, 1f, _raised);
            float drunk = Mathf.SmoothStep(0f, 1f, _drunk);
            _model.transform.localPosition = _shown.HoldPosition + Vector3.down * (_dropDistance * lowered)
                + _reachOffset * Mathf.SmoothStep(0f, 1f, _reached) + _drinkOffset * drunk;
            _model.transform.localRotation =
                Quaternion.Euler(30f * lowered, 0f, 0f) * Quaternion.Euler(_drinkAngles * drunk) * Quaternion.Euler(_shown.HoldAngles);
        }
    }
}
