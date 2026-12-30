using System;
using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using UnityEngine;

namespace HeatSeeker.Escape
{
    /// <summary>
    /// 除雪車。部品を手に持って取り付け、揃うと暖機が始まり、終わると乗って脱出できる。
    /// エンジンが動いている間は、その熱がGuestを呼び寄せる（どう感じるかはGuestPerceptionが決める）。
    /// </summary>
    public sealed class Snowcat : MonoBehaviour, IInteractable, ITimedWork, IListed, INoticeable
    {
        // ランプの並びと同じ順番
        private static readonly ItemKind[] Parts =
        {
            ItemKind.Battery, ItemKind.GlowPlug, ItemKind.Antifreeze, ItemKind.DriveBelt
        };

        // 始動の音の中で、エンジンが回り始めるまでの秒数
        private const float IdleDelay = 3f;

        private static readonly List<Snowcat> Active = new List<Snowcat>();
        private static readonly int EmissiveTexture = Shader.PropertyToID("_EmissiveTex");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField, Min(0.1f), Tooltip("部品を1つ取り付けるのに、押し続ける秒数")] private float _installSeconds = 2.5f;
        [SerializeField, Min(1f), Tooltip("暖機にかかる秒数。この間、Guestから生き延びる")] private float _warmSeconds = 45f;

        [Header("見た目")]
        [SerializeField, Tooltip("揺らす部分。当たり判定は含めない")] private Transform _body;
        [SerializeField, Min(0f), Tooltip("揺れの幅（m）")] private float _shake = 0.006f;
        [SerializeField, Tooltip("部品のランプ。バッテリー、グロープラグ、不凍液、駆動ベルトの順")] private Renderer[] _lamps;
        [SerializeField] private Color _missingColor = new Color(0.9f, 0.08f, 0.04f);
        [SerializeField] private Color _installedColor = new Color(0.1f, 0.9f, 0.25f);
        [SerializeField, Tooltip("前を照らす光。暖まるほど明るくなる")] private Light _headlight;
        [SerializeField, Tooltip("前のライトのガラス。光と一緒に明るくなる")] private Renderer[] _lenses = Array.Empty<Renderer>();

        private Engine _engine;
        private Thaw _installing;
        private ItemKind _installingPart;
        private string[] _missingKeys;
        private Vector3 _bodyPosition;
        private float _headlightIntensity;
        private MaterialPropertyBlock _block;
        private MaterialPropertyBlock _lensBlock;
        private SoundLoop _installSound;
        private SoundLoop _engineSound;

        /// <summary>今シーンにある除雪車の全部。</summary>
        public static IReadOnlyList<Snowcat> All => Active;

        /// <summary>エンジンがかかっていて、熱を出しているか。</summary>
        public bool IsRunning => _engine.Phase == EnginePhase.Warming || _engine.Phase == EnginePhase.Ready;

        /// <summary>乗って出発した時に、1回だけ呼ばれる。</summary>
        public event Action Departed;

        // 部品の取り付けは押し続け、乗るのは1回押すだけ
        public bool IsHold => _engine.Phase == EnginePhase.Broken;

        private void Awake()
        {
            _engine = new Engine(Parts, _warmSeconds);
            _bodyPosition = _body.localPosition;
            _headlightIntensity = _headlight.intensity;
            _block = new MaterialPropertyBlock();
            _block.SetTexture(EmissiveTexture, Texture2D.whiteTexture);
            _lensBlock = new MaterialPropertyBlock();
            _lensBlock.SetTexture(EmissiveTexture, Texture2D.whiteTexture);
            ShowLamps();
            ListMissing();
            ShowLenses(0f);

            _installSound = SoundPlayer.CreateLoop(SoundNames.SnowcatInstall, transform, isLoop: false);
            _engineSound = SoundPlayer.CreateLoop(SoundNames.SnowcatIdle, transform);
            _engineSound.FadeIn = 2.5f;
        }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        private void Update()
        {
            bool wasWarming = _engine.Phase == EnginePhase.Warming;
            _engine.Tick(Time.deltaTime);
            // 館のどこを逃げていても、乗れるようになったと分からせる
            if (wasWarming && _engine.Phase == EnginePhase.Ready) SoundPlayer.PlayAt(SoundNames.SnowcatReady, transform.position);
            ShowEngine();
        }

        public bool CanInteract(IHand hand)
        {
            if (_engine.Phase == EnginePhase.Broken) return hand.Held != null && _engine.Needs(hand.Held.Kind);
            return _engine.Phase == EnginePhase.Ready;
        }

        public string GetTextKey(IHand hand)
        {
            switch (_engine.Phase)
            {
                case EnginePhase.Broken: return CanInteract(hand) ? TextKeys.InstallPart : TextKeys.NeedsParts;
                case EnginePhase.Warming: return TextKeys.WarmingUp;
                case EnginePhase.Ready: return TextKeys.Board;
                default: return TextKeys.Escaped;
            }
        }

        // 取り付けられる部品を持っている時は、取り付けることだけを伝える
        public IReadOnlyList<string> GetListedKeys(IHand hand) =>
            _engine.Phase == EnginePhase.Broken && !CanInteract(hand) ? _missingKeys : null;

        // 導入を飛ばした人にも、何を目指すかが分かるようにする
        public void Notice()
        {
            if (_engine.Phase == EnginePhase.Broken) Murmur.SayOnce(TextKeys.MurmurSnowcat);
        }

        public float GetProgress(IHand hand)
        {
            if (_engine.Phase == EnginePhase.Warming) return _engine.WarmProgress;
            // 途中でやめた部品をもう一度持てば、続きから見せる
            return CanInteract(hand) && _installing != null && _installingPart == hand.Held.Kind ? _installing.Progress : 0f;
        }

        public void Interact(IHand hand, float deltaTime)
        {
            if (_engine.Phase == EnginePhase.Broken)
            {
                Install(hand, deltaTime);
                return;
            }
            _engine.Depart();
            // 乗り込んだ後の音は、エンディングの場面で鳴らす
            Departed?.Invoke();
        }

        private void Install(IHand hand, float deltaTime)
        {
            ItemKind part = hand.Held.Kind;
            if (_installing == null || _installingPart != part)
            {
                _installing = new Thaw(_installSeconds);
                _installingPart = part;
            }

            _installing.Heat(deltaTime);
            _installSound.Hold();
            if (!_installing.IsDone) return;

            _installing = null;
            hand.Consume();
            _engine.Install(part);
            if (IsRunning) SoundPlayer.PlayAt(SoundNames.SnowcatStart, transform.position);
            ShowLamps();
            ListMissing();
        }

        private void ListMissing() =>
            _missingKeys = Parts.Where(_engine.Needs).Select(part => TextKeys.ItemPrefix + part).ToArray();

        private void ShowLamps()
        {
            for (int i = 0; i < _lamps.Length; i++)
            {
                _block.SetColor(EmissionColor, _engine.Needs(Parts[i]) ? _missingColor : _installedColor);
                _lamps[i].SetPropertyBlock(_block);
            }
        }

        private void ShowLenses(float brightness)
        {
            Color color = _headlight.color * brightness;
            color.a = 1f;
            _lensBlock.SetColor(EmissionColor, color);
            foreach (Renderer lens in _lenses) lens.SetPropertyBlock(_lensBlock);
        }

        private void ShowEngine()
        {
            _headlight.enabled = IsRunning;
            _body.localPosition = _bodyPosition;
            _engineSound.Level = 0f;
            if (!IsRunning)
            {
                ShowLenses(0f);
                return;
            }

            // かかり始めは大きく揺れて明かりも不安定で、暖まるほど落ち着く。待つ間の目安になる
            float warm = _engine.WarmProgress;
            float flicker = Mathf.PerlinNoise(3.7f, Time.time * 9f);
            if (warm * _warmSeconds > IdleDelay) _engineSound.Level = 1f;
            // 初めは今にも止まりそうに揺らぎ、暖まるほど安定する
            _engineSound.Pitch = 0.92f + 0.1f * warm + (flicker - 0.5f) * 0.18f * (1f - warm);
            float brightness = Mathf.Lerp(flicker * 0.6f, 1f, warm);
            _headlight.intensity = _headlightIntensity * brightness;
            ShowLenses(brightness);
            float shake = _shake * Mathf.Lerp(1.6f, 0.7f, warm);
            _body.localPosition += new Vector3(Shake(1.1f), Shake(5.3f), 0f) * shake;
        }

        private static float Shake(float seed) => Mathf.PerlinNoise(seed, Time.time * 22f) * 2f - 1f;
    }
}
