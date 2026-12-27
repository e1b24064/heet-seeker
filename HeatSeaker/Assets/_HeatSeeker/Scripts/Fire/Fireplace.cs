using System.Collections.Generic;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>
    /// 暖炉。薪を手に持って使うと燃え、近くにいるPlayerを暖める。前（青い矢印）が部屋の内側を向くように置く。
    /// </summary>
    public sealed class Fireplace : MonoBehaviour, IInteractable
    {
        private static readonly List<Fireplace> Active = new List<Fireplace>();

        [SerializeField] private Light _light;
        [SerializeField] private FlickeringLight _flicker;
        [SerializeField, Tooltip("炎の見た目。燃えている間だけ出し、弱まると小さくなる")]
        private Transform _flame;

        [Header("燃え方")]
        [SerializeField, Min(1f), Tooltip("薪1つで燃える秒数")]
        private float _burnSeconds = 30f;
        [SerializeField, Min(0f), Tooltip("燃え始めの、Guestが入ってこない範囲の半径（m）")]
        private float _safeRadiusAtStart = 1.8f;
        [SerializeField, Min(0f), Tooltip("消える直前の、Guestが入ってこない範囲の半径（m）")]
        private float _safeRadiusAtEnd = 1.1f;
        [SerializeField, Range(0f, 1f), Tooltip("消える直前の明るさ。燃え始めを1とする")]
        private float _brightnessAtEnd = 0.3f;

        private HearthFire _fire;
        private Vector3 _flameScale;

        /// <summary>今シーンにある暖炉の全部。</summary>
        public static IReadOnlyList<Fireplace> All => Active;

        public bool IsBurning => _fire.IsBurning;

        /// <summary>Guestが入ってこない範囲の半径（m）。弱まるほど狭くなる。</summary>
        public float SafeRadius => _fire.SafeRadius;

        private void Awake()
        {
            _fire = new HearthFire(_burnSeconds, _safeRadiusAtStart, _safeRadiusAtEnd);
            _flameScale = _flame.localScale;
            Show();
        }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        private void Update()
        {
            _fire.Tick(Time.deltaTime);
            Show();
        }

        public bool IsHold => false;

        public bool CanInteract(IHand hand) => !IsBurning && hand.IsHolding(ItemKind.Firewood);

        public string GetTextKey(IHand hand)
        {
            if (IsBurning) return null;
            return CanInteract(hand) ? TextKeys.AddFirewood : TextKeys.NeedsFirewood;
        }

        public void Interact(IHand hand, float deltaTime)
        {
            hand.Consume();
            _fire.AddWood();
        }

        /// <summary>この場所が、燃えている暖炉の安全な範囲の中か。</summary>
        public bool IsSafeAt(Vector3 position) => IsBurning && DistanceTo(position) <= SafeRadius;

        /// <summary>高さの違いを無視した距離（m）。</summary>
        public float DistanceTo(Vector3 position)
        {
            Vector3 offset = position - transform.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        private void Show()
        {
            _light.enabled = IsBurning;
            _flame.gameObject.SetActive(IsBurning);
            if (!IsBurning) return;

            float strength = Mathf.Lerp(_brightnessAtEnd, 1f, _fire.Ratio);
            _flicker.Strength = strength;
            _flame.localScale = new Vector3(_flameScale.x, _flameScale.y * strength, _flameScale.z);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, _safeRadiusAtStart);
            Gizmos.DrawWireSphere(transform.position, _safeRadiusAtEnd);
        }
    }
}
