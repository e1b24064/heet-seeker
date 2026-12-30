using HeatSeeker.Fire;
using HeatSeeker.Items;
using HeatSeeker.Temperature;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatSeeker.UI
{
    /// <summary>
    /// メニューで見せる3Dの手。物を手のひらに載せて、画面の下から出てくる。物を替えるたびに、一度下げて掴み直す。
    /// 何を持つか、どれだけ冷えているかは、外から教えてもらう。
    /// </summary>
    public sealed class MenuHand : MonoBehaviour
    {
        // 手の絵で、この明るさの所が、そのままの肌の色になる
        private const float PlainShade = 0.8f;

        private static readonly int MainTexture = Shader.PropertyToID("_MainTex");

        [SerializeField, Tooltip("手のライターの炎を合わせる")] private Lighter _lighter;

        [Header("手の部品")]
        [SerializeField, Tooltip("上げ下げする所。閉じている間は隠す")] private Transform _mover;
        [SerializeField, Tooltip("物を載せる所。手のひらの表面に置く")] private Transform _palm;
        [SerializeField, Tooltip("曲げる関節")] private Transform[] _joints;
        [SerializeField, Tooltip("関節ごとの曲がりやすさ。_jointsと同じ順")] private float[] _bendiness;
        [SerializeField, Tooltip("手のひらから指先までの、ひと続きの肌")] private Renderer _skin;
        [SerializeField, Tooltip("手の絵。赤が指先への近さ、緑がしわの影")] private Texture2D _map;

        [Header("動き")]
        [SerializeField, Min(0.01f), Tooltip("上げる、下げるのそれぞれにかかる秒数")] private float _moveSeconds = 0.2f;
        [SerializeField, Min(0.01f), Tooltip("掴むのにかかる秒数")] private float _gripSeconds = 0.18f;
        [SerializeField, Min(0f), Tooltip("画面の外まで下げる距離（m）")] private float _dropDistance = 0.3f;
        [SerializeField, Range(0f, 60f), Tooltip("開いている時の、指の曲がり（度）")] private float _openBend = 6f;
        [SerializeField, Range(0f, 60f), Tooltip("掴んだ時の、指の曲がり（度）")] private float _gripBend = 26f;
        [SerializeField, Range(0f, 60f), Tooltip("凍えて縮こまる分の、指の曲がり（度）")] private float _coldBend = 22f;
        [SerializeField, Min(0.01f), Tooltip("載せる物の一番長い辺（m）。大きい物は、指先が隠れないように縮めて見せる")]
        private float _maxItemSize = 0.1f;

        private Quaternion[] _restRotations;
        private Texture2D _skinTexture;
        private Color[] _mapPixels;
        private Color[] _pixels;
        private ItemData _wanted;
        private ItemData _shown;
        private int _wantedSlot;
        private int _shownSlot = -1;
        private GameObject _model;
        private bool _isOpen;
        private float _raised;
        private float _gripped;
        private int _percent = -1;

        /// <summary>手を出しておくか。閉じる時は、すぐに消す。下げながら消すと、戻ってきた景色を手の明かりが照らしてしまう。</summary>
        public bool IsOpen
        {
            get => _isOpen;
            set
            {
                if (_isOpen == value) return;

                _isOpen = value;
                if (value) return;

                _raised = 0f;
                _gripped = 0f;
                _mover.gameObject.SetActive(false);
            }
        }

        private void Awake()
        {
            _restRotations = new Quaternion[_joints.Length];
            for (int i = 0; i < _joints.Length; i++) _restRotations[i] = _joints[i].localRotation;

            _mapPixels = _map.GetPixels();
            _pixels = new Color[_mapPixels.Length];
            _skinTexture = new Texture2D(_map.width, _map.height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var block = new MaterialPropertyBlock();
            block.SetTexture(MainTexture, _skinTexture);
            _skin.SetPropertyBlock(block);
            // 手だけを照らし、周りの景色には届かないようにする
            foreach (Light lamp in _mover.GetComponentsInChildren<Light>(true)) lamp.cullingMask = 1 << gameObject.layer;
            _mover.gameObject.SetActive(false);
        }

        private void OnDestroy() => Destroy(_skinTexture);

        /// <summary>この物を持つ。枠が違えば、同じ種類の物でも掴み直す。</summary>
        /// <param name="item">空の枠ならnull</param>
        public void Hold(ItemData item, int slot)
        {
            _wanted = item;
            _wantedSlot = slot;
        }

        /// <summary>肌の色を、体温に合わせる。</summary>
        public void SetTemperature(int percent)
        {
            if (percent == _percent) return;
            _percent = percent;

            for (int i = 0; i < _pixels.Length; i++)
            {
                // 細かすぎると砂のように見えるので、少し大きなまだらにする
                float patch = Mathf.Clamp01(Mathf.PerlinNoise(i % _map.width * 0.17f, i / _map.width * 0.17f));
                Color color = HandSkin.At(percent, _mapPixels[i].r, patch) * (_mapPixels[i].g / PlainShade);
                color.a = 1f;
                _pixels[i] = color;
            }
            _skinTexture.SetPixels(_pixels);
            _skinTexture.Apply();
        }

        private void Update()
        {
            bool isChanging = _shown != _wanted || _shownSlot != _wantedSlot;
            if (isChanging && _raised <= 0f)
            {
                Replace();
                isChanging = false;
            }

            _raised = Mathf.MoveTowards(_raised, IsOpen && !isChanging ? 1f : 0f, Time.deltaTime / _moveSeconds);
            // 上がりきる少し前から、指を閉じ始める
            _gripped = Mathf.MoveTowards(_gripped, _raised > 0.6f ? 1f : 0f, Time.deltaTime / _gripSeconds);
            _mover.gameObject.SetActive(_raised > 0f);
            Pose();
        }

        private void Pose()
        {
            float lowered = 1f - Mathf.SmoothStep(0f, 1f, _raised);
            _mover.localPosition = Vector3.down * (_dropDistance * lowered);
            _mover.localRotation = Quaternion.Euler(25f * lowered, 0f, 0f);

            // 手ぶらの時は、握り込まない
            float grip = _shown == null ? 0.4f : 1f;
            float bend = Mathf.Lerp(_openBend, _gripBend, Mathf.SmoothStep(0f, 1f, _gripped) * grip)
                + _coldBend * (1f - _percent / BodyTemperature.MaxPercent);
            for (int i = 0; i < _joints.Length; i++)
                _joints[i].localRotation = _restRotations[i] * Quaternion.Euler(-bend * _bendiness[i], 0f, 0f);
        }

        private void Replace()
        {
            if (_model != null) Destroy(_model);
            _model = null;
            _shown = _wanted;
            _shownSlot = _wantedSlot;
            if (_shown == null) return;

            _model = Instantiate(_shown.Model, _palm);
            // カメラが手だけを映している間も見えるように、手と同じレイヤーに入れる
            foreach (Renderer part in _model.GetComponentsInChildren<Renderer>(true))
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
                part.gameObject.layer = gameObject.layer;
            }
            Fit(_model.transform);

            var flame = _model.GetComponent<LighterFlame>();
            if (flame != null) flame.Follow(_lighter);
        }

        // 手のひらの真ん中に、底を付けて載せる
        private void Fit(Transform model)
        {
            Bounds bounds = MeasureItem(model);
            float longest = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            float scale = Mathf.Min(1f, _maxItemSize / longest);
            model.localScale = Vector3.one * scale;
            model.localPosition = new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z) * scale;
        }

        private static Bounds MeasureItem(Transform model)
        {
            var bounds = new Bounds(Vector3.zero, Vector3.zero);
            foreach (MeshFilter part in model.GetComponentsInChildren<MeshFilter>())
            {
                Bounds mesh = part.sharedMesh.bounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    var side = new Vector3((corner & 1) * 2 - 1, (corner & 2) - 1, (corner & 4) / 2 - 1);
                    Vector3 point = mesh.center + Vector3.Scale(mesh.extents, side);
                    bounds.Encapsulate(model.InverseTransformPoint(part.transform.TransformPoint(point)));
                }
            }
            return bounds;
        }
    }
}
