using HeatSeeker.Core;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// Guestが何に気づいているかを、画面の左上に出す。開発用で、F7で出したり隠したりする。完成版には出ない。
    /// </summary>
    [RequireComponent(typeof(GuestPerception))]
    public sealed class GuestDebugView : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private GuestPerception _perception;
        private GUIStyle _style;

        private void Awake() => _perception = GetComponent<GuestPerception>();

        private void OnGUI()
        {
            if (!DebugOverlay.IsVisible) return;

            if (_style == null) _style = new GUIStyle(GUI.skin.label) { fontSize = 24 };

            GuestMemory memory = _perception.Memory;
            string text = $"Guest：{Describe(memory)}\n距離：{memory.PlayerDistance:F1}m　高さ：{transform.position.y:F2}m";
            GUI.Label(new Rect(140f, 130f, 600f, 100f), text, _style);
        }

        private static string Describe(GuestMemory memory)
        {
            if (memory.CanSeePlayer && memory.FeelsHeat) return "見えている、熱も感じる";
            if (memory.CanSeePlayer) return "見えている";
            if (memory.FeelsHeat) return "熱を感じる";
            if (memory.HasLostPlayer) return $"見失った（{Time.time - memory.LastKnownTime:F1}秒）";
            return "気づいていない";
        }
#endif
    }
}
