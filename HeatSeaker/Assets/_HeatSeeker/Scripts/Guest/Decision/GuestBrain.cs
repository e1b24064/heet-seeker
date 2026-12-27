using HeatSeeker.Core.BehaviourTrees;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 知覚と判断と行動をつなぎ、毎フレーム動かす。
    /// </summary>
    [RequireComponent(typeof(GuestPerception), typeof(GuestMover))]
    [RequireComponent(typeof(GuestAnimation), typeof(GuestHead))]
    public sealed class GuestBrain : MonoBehaviour
    {
        [SerializeField] private GuestTuning _tuning = new GuestTuning();

        private GuestDecision _decision;

        private void Awake()
        {
            GuestMemory memory = GetComponent<GuestPerception>().Memory;

            var body = new GuestBody(
                GetComponent<GuestMover>(), GetComponent<GuestAnimation>(), GetComponent<GuestHead>());

            // 捕獲（#12）はこれから作る。それまでは、選ばれるだけで何もしない
            var nothing = new DoNothing();
            _decision = new GuestDecision(memory, new GuestBehaviours
            {
                Stunned = nothing,
                Grab = nothing,
                WarmHands = new WarmHandsBehaviour(body, memory, _tuning),
                Chase = new ChaseBehaviour(body, memory, _tuning),
                Search = new SearchBehaviour(body, memory, _tuning),
                Wander = new WanderBehaviour(body, _tuning)
            });
        }

        private void Update() => _decision.Tick(Time.deltaTime);

        private void OnDisable() => _decision?.Stop();

        private sealed class DoNothing : IBehaviour
        {
            public void Enter() { }
            public NodeStatus Tick(float deltaTime) => NodeStatus.Running;
            public void Exit() { }
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private GUIStyle _style;

        // 今どの枝にいるかを画面に出す。開発用で、完成版には出ない
        private void OnGUI()
        {
            if (_style == null) _style = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            GUI.Label(new Rect(16f, 84f, 600f, 50f), $"行動：{_decision.Current}", _style);
        }
#endif
    }
}
