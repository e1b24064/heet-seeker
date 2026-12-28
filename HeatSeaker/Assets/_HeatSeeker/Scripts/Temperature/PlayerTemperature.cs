using System;
using HeatSeeker.Fire;
using UnityEngine;

namespace HeatSeeker.Temperature
{
    /// <summary>
    /// プレイヤーの体温を、ゲームの時間に合わせて進める。計算はBodyTemperatureが受け持つ。
    /// </summary>
    public sealed class PlayerTemperature : MonoBehaviour
    {
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる")]
        private Lighter _lighter;

        [Header("1分で減る量（%）")]
        [SerializeField, Min(0f)] private float _lossPerMinute = 8f;
        [SerializeField, Min(0f)] private float _lossPerMinuteWithLighter = 6.5f;

        [Header("確認用")]
        [SerializeField, Min(0f), Tooltip("減る速さの倍率。確認が終わったら必ず1に戻す")]
        private float _debugSpeed = 1f;
#pragma warning disable 0414 // Inspectorに見せるだけで、コードからは読まない
        [SerializeField, Tooltip("今の体温（見るだけ。書き換えても変わらない）")]
        private float _currentPercent = BodyTemperature.MaxPercent;
#pragma warning restore 0414

        private BodyTemperature _temperature;

        /// <summary>今の体温。0〜100。</summary>
        public float Percent => _temperature.Percent;

        /// <summary>凍死したか。</summary>
        public bool IsFrozen => _temperature.IsFrozen;

        /// <summary>凍死した瞬間に1回だけ呼ばれる。</summary>
        public event Action Frozen;

        private void Awake()
        {
            _temperature = new BodyTemperature(_lossPerMinute, _lossPerMinuteWithLighter);
            _temperature.Frozen += OnFrozen;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime * _debugSpeed;
            _temperature.Tick(_lighter.IsLit, deltaTime);
            _temperature.Change(-ColdAir.LossPerSecondAt(transform.position) * deltaTime);
            _currentPercent = _temperature.Percent;
        }

        /// <summary>外から増減する（%）。暖炉や缶は正、Guestや屋外は負の値を渡す。</summary>
        public void Change(float amount) => _temperature.Change(amount);

        private void OnFrozen()
        {
            // ゲームオーバーの処理（#26、#31）ができるまでの確認用
            Debug.Log("凍死した", this);
            Frozen?.Invoke();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private GUIStyle _style;

        // 冷えを伝える画面と音（#24）ができるまで、数字で出す。開発用で、完成版には出ない
        private void OnGUI()
        {
            if (_style == null) _style = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            string cold = ColdAir.LossPerSecondAt(transform.position) > 0f ? "　冷気の中" : string.Empty;
            GUI.Label(new Rect(16f, 152f, 600f, 50f), $"体温：{Percent:F0}%{cold}", _style);
        }
#endif
    }
}
