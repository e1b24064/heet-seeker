using HeatSeeker.Audio;
using HeatSeeker.Items;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 暖まった缶を飲む。飲みきった時に、まとめて体温が戻る。
    /// 途中でやめると最初からになり、走りながらは飲めないので、追われている間の回復には使えない。
    /// </summary>
    [RequireComponent(typeof(PlayerItems), typeof(PlayerMovement), typeof(PlayerTemperature))]
    public sealed class PlayerDrinking : MonoBehaviour
    {
        [SerializeField, Min(0.1f), Tooltip("飲みきるまでの秒数")] private float _drinkSeconds = 2f;
        [SerializeField, Range(0f, 100f), Tooltip("飲みきった時に戻る体温（%）")] private float _recoverPercent = 100f;

        private PlayerItems _items;
        private PlayerMovement _movement;
        private PlayerTemperature _temperature;
        private float _elapsed;
        private SoundLoop _drinking;

        /// <summary>今、飲めるか。</summary>
        public bool CanDrink => _items.IsHolding(ItemKind.WarmCan) && !_movement.IsRunning && !_temperature.IsFrozen;

        /// <summary>どこまで飲んだか。0〜1。</summary>
        public float Progress => _elapsed / _drinkSeconds;

        private void Awake()
        {
            _items = GetComponent<PlayerItems>();
            _movement = GetComponent<PlayerMovement>();
            _temperature = GetComponent<PlayerTemperature>();
            _drinking = SoundPlayer.CreateLoop(SoundNames.Drink, transform, isLoop: false);
            // 飲みきった後の、ほっとする息まで聞かせる
            _drinking.FadeOut = 1.2f;
        }

        /// <summary>飲み進める。押し続けている間、毎フレーム呼ぶ。</summary>
        public void Drink(float deltaTime)
        {
            _elapsed += deltaTime;
            _drinking.Hold();
            if (_elapsed < _drinkSeconds) return;

            _elapsed = 0f;
            _temperature.Change(_recoverPercent);
            _items.Consume();
        }

        /// <summary>飲むのをやめる。</summary>
        public void Stop() => _elapsed = 0f;
    }
}
