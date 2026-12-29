using HeatSeeker.Core;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 知覚と判断と行動をつなぎ、毎フレーム動かす。
    /// </summary>
    [RequireComponent(typeof(GuestPerception), typeof(GuestMover))]
    [RequireComponent(typeof(GuestAnimation), typeof(GuestHead), typeof(GuestGrabSound))]
    [RequireComponent(typeof(GuestTension), typeof(GuestFeeding))]
    public sealed class GuestBrain : MonoBehaviour
    {
        [SerializeField, Tooltip("捕まえる相手。Playerを入れる")]
        private PlayerCapture _captive;
        [SerializeField] private GuestTuning _tuning = new GuestTuning();

        private GuestDecision _decision;
        private GuestMemory _memory;

        /// <summary>今している行動の名前。GuestDecisionの定数のどれか。</summary>
        public string CurrentAction => _decision.Current;

        /// <summary>Playerとの距離（m）。</summary>
        public float PlayerDistance => _memory.PlayerDistance;

        private void Awake()
        {
            GuestMemory memory = GetComponent<GuestPerception>().Memory;
            _memory = memory;

            var body = new GuestBody(
                GetComponent<GuestMover>(), GetComponent<GuestAnimation>(), GetComponent<GuestHead>(),
                GetComponent<GuestGrabSound>(), GetComponent<GuestTension>(),
                GetComponent<GuestFeeding>());

            _decision = new GuestDecision(memory, new GuestBehaviours
            {
                Stunned = new StunnedBehaviour(body, memory, _tuning),
                Grab = new GrabBehaviour(body, memory, _tuning, _captive),
                WarmHands = new WarmHandsBehaviour(body, memory, _tuning),
                Chase = new ChaseBehaviour(body, memory, _tuning),
                Search = new SearchBehaviour(body, memory, _tuning),
                Wander = new WanderBehaviour(body, _tuning)
            });
        }

        private void Update() => _decision.Tick(Time.deltaTime);

        private void OnDisable() => _decision?.Stop();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private GUIStyle _style;

        // 今どの枝にいるかを画面に出す。開発用で、完成版には出ない
        private void OnGUI()
        {
            if (!DebugOverlay.IsVisible) return;

            if (_style == null) _style = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            GUI.Label(new Rect(140f, 198f, 600f, 50f), $"行動：{_decision.Current}", _style);
        }
#endif
    }
}
