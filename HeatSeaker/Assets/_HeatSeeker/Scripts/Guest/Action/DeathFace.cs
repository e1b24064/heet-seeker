using System.Linq;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 死ぬ瞬間に、目の前へ突き出す顔。Guestの行動を全部止めて、裂けた頭だけを使う。
    /// いつ出すかは決めない。
    /// </summary>
    [RequireComponent(typeof(GuestBrain), typeof(GuestHead))]
    public sealed class DeathFace : MonoBehaviour
    {
        // 頭の中心から見た、顎の動き始める高さと、一番大きく動く高さ（m）
        private static readonly Vector2 JawHeights = new Vector2(-0.08f, -0.17f);
        private const float JawDrop = 0.075f;
        private const float LightRange = 1.1f;

        private GuestHead _head;
        private JawShape[] _jaws = new JawShape[0];
        private Light _light;

        private void Awake() => _head = GetComponent<GuestHead>();

        /// <summary>Guestの行動と音を止める。</summary>
        /// <param name="keepsFace">目の前にある顔を、そのまま使うか。falseなら、体も顔も一度隠す</param>
        public void TakeOver(bool keepsFace)
        {
            GetComponent<GuestTension>().Silence();
            GetComponent<GuestGrabSound>().StopSuction();
            GetComponent<GuestVoice>().enabled = false;
            GetComponent<GuestBrain>().enabled = false;
            GetComponent<GuestDoorOpener>().enabled = false;

            if (keepsFace) return;

            // 体は壁の中に入ることがあるので、頭だけを見せる
            foreach (Renderer part in GetComponentsInChildren<Renderer>(true))
                part.forceRenderingOff = !_head.TornRenderers.Contains(part);
            _head.SetTorn(false);
            _head.Frenzy = 0.35f;
        }

        /// <summary>震えも、息をする体の動きも、ぴたりと止める。</summary>
        public void HoldStill()
        {
            _head.Stillness = 1f;
            GetComponent<Animator>().speed = 0f;
        }

        /// <summary>顔を出す準備をする。</summary>
        /// <param name="color">顔を照らす光の色</param>
        /// <param name="strength">光の強さ</param>
        public void Prepare(Color color, float strength)
        {
            _head.SetTorn(true);
            _head.LooksAtTarget = true;
            _jaws = _head.TornRenderers.Select(part => part.GetComponent<MeshFilter>())
                .Where(shape => shape != null && shape.sharedMesh.isReadable)
                .Select(shape => new JawShape(shape, _head.TornRoot, JawHeights)).ToArray();

            _light = new GameObject("DeathLight").AddComponent<Light>();
            _light.type = LightType.Point;
            _light.color = color;
            _light.range = LightRange;
            _light.intensity = strength;
            _light.shadows = LightShadows.None;
            _light.renderMode = LightRenderMode.ForcePixel;
        }

        /// <summary>今ある場所から、滑らかに動かす。毎フレーム呼ぶ。</summary>
        /// <param name="lightFrom">目から見た、光の場所（m）</param>
        public void Move(Vector3 viewpoint, Quaternion view, in FaceHold hold, Vector3 lightFrom)
        {
            _head.HoldBefore(viewpoint, view, hold);
            _light.transform.position = viewpoint + view * lightFrom;
        }

        /// <summary>その場所へ、すぐに置く。毎フレーム呼ぶ。</summary>
        /// <param name="opening">口の開き具合。0〜1</param>
        /// <param name="lightFrom">目から見た、光の場所（m）</param>
        public void Show(Vector3 viewpoint, Quaternion view, in FaceHold hold, float opening, Vector3 lightFrom)
        {
            _head.SnapBefore(viewpoint, view, hold);
            foreach (JawShape jaw in _jaws) jaw.Close(-JawDrop * opening);
            _light.transform.position = viewpoint + view * lightFrom;
        }

        private void OnDestroy()
        {
            foreach (JawShape jaw in _jaws) jaw.Clear();
            if (_light != null) Destroy(_light.gameObject);
        }
    }
}
