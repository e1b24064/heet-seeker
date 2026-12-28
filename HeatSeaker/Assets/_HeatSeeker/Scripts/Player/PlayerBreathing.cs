using HeatSeeker.Audio;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 自分の体の音。走った後の息切れ、寒さで震える息、捕まった時の声。
    /// 火を消していても、体が危ないことを耳だけで伝える。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerChill), typeof(PlayerCapture))]
    public sealed class PlayerBreathing : MonoBehaviour
    {
        [Header("息切れ")]
        [SerializeField, Range(0f, 1f), Tooltip("スタミナの残りがこれを切ると、聞こえ始める")] private float _tiredRatio = 0.7f;

        [Header("震える息")]
        [SerializeField, Tooltip("冷え始めの間隔（秒）")] private Vector2 _chillyGap = new Vector2(7f, 12f);
        [SerializeField, Tooltip("凍え死にそうな時の間隔（秒）")] private Vector2 _freezingGap = new Vector2(2.2f, 3.5f);
        [SerializeField, Range(0f, 1f), Tooltip("冷え始めの大きさ")] private float _chillyLevel = 0.25f;

        [Header("捕まっている間")]
        [SerializeField, Tooltip("力む声を出してから、次に出せるまでの間隔（秒）")] private Vector2 _strainGap = new Vector2(1f, 1.7f);

        private PlayerMovement _movement;
        private PlayerChill _chill;
        private PlayerCapture _capture;
        private SoundLoop _tired;
        private RandomInterval _shiver;
        private bool _wasCaught;
        private float _nextStrain;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            _chill = GetComponent<PlayerChill>();
            _capture = GetComponent<PlayerCapture>();
            _shiver = new RandomInterval(new Vector2(0.5f, 1.5f));
            _tired = SoundPlayer.CreateLoop(SoundNames.BreathAfterRun, transform);
            _tired.FadeIn = 0.8f;
            _tired.FadeOut = 1.5f;
        }

        private void OnEnable() => _capture.Swatted += Strain;

        private void OnDisable() => _capture.Swatted -= Strain;

        private void Update()
        {
            bool isCaught = _capture.IsCaught;
            if (isCaught && !_wasCaught) SoundPlayer.PlayInFront(SoundNames.Gasp);
            _wasCaught = isCaught;

            bool canBreathe = !isCaught && !_capture.IsFrozen;
            float tired = canBreathe ? Mathf.InverseLerp(_tiredRatio, 0f, _movement.StaminaRatio) : 0f;
            _tired.Level = tired;
            // 息切れと震える息が重なると、2人いるように聞こえる
            if (canBreathe && tired <= 0f) Shiver();
        }

        // 払うたびに声を出すと、連打した時に間が抜けて聞こえる。払った時に、間を空けて力む
        private void Strain()
        {
            if (Time.time < _nextStrain) return;

            _nextStrain = Time.time + Random.Range(_strainGap.x, _strainGap.y);
            SoundPlayer.Play(SoundNames.Moan, Random.Range(0.8f, 1f));
        }

        private void Shiver()
        {
            float cold = _chill.Current.Tremble;
            if (cold <= 0f) return;

            Vector2 gap = Vector2.Lerp(_chillyGap, _freezingGap, cold);
            if (_shiver.Tick(Time.deltaTime, gap)) SoundPlayer.Play(SoundNames.ColdBreath, Mathf.Lerp(_chillyLevel, 1f, cold));
        }
    }
}
