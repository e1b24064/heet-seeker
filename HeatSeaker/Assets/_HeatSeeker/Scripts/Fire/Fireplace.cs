using System.Collections.Generic;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>
    /// 暖炉。薪を手に持って使うと燃え、近くにいるPlayerを暖める。燃えている間は、凍った缶も温められる。前（青い矢印）が部屋の内側を向くように置く。
    /// </summary>
    public sealed class Fireplace : MonoBehaviour, IInteractable, ITimedWork
    {
        private static readonly List<Fireplace> Active = new List<Fireplace>();

        [SerializeField] private Light _light;
        [SerializeField] private FlickeringLight _flicker;
        [SerializeField, Tooltip("炎の見た目。燃えている間だけ出し、弱まると小さくなる")]
        private Transform _flame;

        [SerializeField, Min(0.1f), Tooltip("缶を1つ温めるのに、かざし続ける秒数")]
        private float _heatSeconds = 5f;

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
        private Thaw _heating;
        private Vector3 _flameScale;
        private SoundLoop _burning;

        /// <summary>今シーンにある暖炉の全部。</summary>
        public static IReadOnlyList<Fireplace> All => Active;

        public bool IsBurning => _fire.IsBurning;

        /// <summary>Guestが入ってこない範囲の半径（m）。弱まるほど狭くなる。</summary>
        public float SafeRadius => _fire.SafeRadius;

        private void Awake()
        {
            _fire = new HearthFire(_burnSeconds, _safeRadiusAtStart, _safeRadiusAtEnd);
            _heating = new Thaw(_heatSeconds);
            _flameScale = _flame.localScale;
            _burning = SoundPlayer.CreateLoop(SoundNames.FireBurn, transform);
            _burning.FadeIn = 1.2f;
            Show();
        }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        private void Update()
        {
            bool wasBurning = IsBurning;
            _fire.Tick(Time.deltaTime);
            if (wasBurning && !IsBurning) SoundPlayer.PlayAt(SoundNames.FireOut, transform.position);
            Show();
        }

        // 薪をくべるのは1回押すだけ、温めるのは押し続ける
        public bool IsHold => IsBurning;

        // 何に使うかを知るまでは、薪がなくても調べられる。知った後は、Eで手のライターを点けられるように譲る
        private static bool CanExamine => !Murmur.Knows(TextKeys.MurmurFireplace);

        public bool CanInteract(IHand hand) =>
            IsBurning ? hand.Held != null && hand.Held.Heated != null : hand.IsHolding(ItemKind.Firewood) || CanExamine;

        public string GetTextKey(IHand hand)
        {
            if (IsBurning) return CanInteract(hand) ? TextKeys.HeatItem : null;
            if (hand.IsHolding(ItemKind.Firewood)) return TextKeys.AddFirewood;
            return CanExamine ? TextKeys.Fireplace : TextKeys.NeedsFirewood;
        }

        public float GetProgress(IHand hand) => IsBurning && CanInteract(hand) ? _heating.Progress : 0f;

        public void Interact(IHand hand, float deltaTime)
        {
            if (IsBurning) Heat(hand, deltaTime);
            else if (hand.IsHolding(ItemKind.Firewood)) AddWood(hand);
            else Murmur.Say(TextKeys.MurmurFireplace);
        }

        private void AddWood(IHand hand)
        {
            hand.Consume();
            _fire.AddWood();
            Murmur.Learn(TextKeys.MurmurFireplace);
            SoundPlayer.PlayAt(SoundNames.Wood, transform.position);
            SoundPlayer.PlayAt(SoundNames.FireIgnite, transform.position);
        }

        // 途中で火が消えても、温めた分は残る
        private void Heat(IHand hand, float deltaTime)
        {
            _heating.Heat(deltaTime);
            if (!_heating.IsDone) return;

            _heating = new Thaw(_heatSeconds);
            hand.Replace(hand.Held.Heated);
        }

        /// <summary>足元の場所が、燃えている暖炉の安全な範囲の中か。</summary>
        public bool IsSafeAt(Vector3 feet) => IsBurning && DistanceTo(feet) <= SafeRadius;

        /// <summary>足元の場所までの距離（m）。違う階からは届かない。</summary>
        public float DistanceTo(Vector3 feet) => FloorDistance.Between(transform.position, feet);

        private void Show()
        {
            _light.enabled = IsBurning;
            _flame.gameObject.SetActive(IsBurning);
            _burning.Level = 0f;
            if (!IsBurning) return;

            float strength = Mathf.Lerp(_brightnessAtEnd, 1f, _fire.Ratio);
            _flicker.Strength = strength;
            _burning.Level = strength;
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
