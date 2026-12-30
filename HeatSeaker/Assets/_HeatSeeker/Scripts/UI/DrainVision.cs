using HeatSeeker.Guest;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>
    /// 体温を吸われている間、画面の端から色を抜き、赤い熱をGuestの口へ流す。Main Cameraに付ける。
    /// 冷えの青みで赤が消えないように、ColdVisionより下に置く。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class DrainVision : MonoBehaviour
    {
        private static readonly int Mouth = Shader.PropertyToID("_Mouth");
        private static readonly int Lost = Shader.PropertyToID("_Lost");
        private static readonly int Flow = Shader.PropertyToID("_Flow");
        private static readonly int Travel = Shader.PropertyToID("_Travel");

        private const float MouthFollowSpeed = 4f;

        [SerializeField] private PlayerCapture _capture;
        [SerializeField, Tooltip("熱を吸うGuest")] private GuestHead _head;
        [SerializeField] private Shader _shader;
        [SerializeField, Min(0.1f), Tooltip("一番強く吸われた時に、色が全部抜けるまでの秒数")] private float _lossSeconds = 6f;
        [SerializeField, Min(0.1f), Tooltip("色が全部抜けてから、元に戻るまでの秒数")] private float _recoverySeconds = 6f;

        private Camera _camera;
        private Material _material;
        private HeatLoss _loss;
        private Vector2 _mouth;

        /// <summary>この見え方を、どれだけ混ぜるか。0〜1。普段は1。</summary>
        public float Weight { get; set; } = 1f;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _material = new Material(_shader);
            _loss = new HeatLoss(_lossSeconds, _recoverySeconds);
        }

        private void OnDestroy() => Destroy(_material);

        // 顔の場所が決まった後に読む
        private void LateUpdate()
        {
            bool isStarting = _loss.Amount <= 0f;
            _loss.Tick(_capture.Suction, Time.deltaTime);
            // 剥がした後は、口が最後にあった所を中心にしたまま消えていく
            if (_capture.Suction <= 0f) return;

            // Guestは首を激しく振るので、そのまま追うと煙まで揺れて見づらい
            Vector2 mouth = _camera.WorldToViewportPoint(_head.MouthPosition);
            _mouth = isStarting ? mouth : Vector2.Lerp(_mouth, mouth, 1f - Mathf.Exp(-MouthFollowSpeed * Time.deltaTime));
            _material.SetVector(Mouth, _mouth);
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (_loss.Amount <= 0f && _loss.Flow <= 0f)
            {
                Graphics.Blit(source, destination);
                return;
            }

            _material.SetFloat(Lost, _loss.Amount * Weight);
            _material.SetFloat(Flow, _loss.Flow * Weight);
            _material.SetFloat(Travel, _loss.Travel);
            Graphics.Blit(source, destination, _material);
        }
    }
}
