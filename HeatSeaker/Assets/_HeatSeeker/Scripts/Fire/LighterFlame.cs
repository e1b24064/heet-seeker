using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>ライターの見た目の、ふたと炎。手に持っているライターを点けると、ふたが開いて炎が出る。</summary>
    public sealed class LighterFlame : MonoBehaviour
    {
        [SerializeField] private GameObject _flame;
        [SerializeField, Tooltip("ふた。原点が、ちょうつがいの所")] private Transform _lid;
        [SerializeField, Range(0f, 180f), Tooltip("ふたが開ききった時の角度（度）")] private float _openAngle = 105f;

        private Lighter _lighter;

        /// <summary>このライターに合わせる。呼ばなければ、ふたは閉じたままで、炎は出ない。</summary>
        public void Follow(Lighter lighter)
        {
            _lighter = lighter;
            Refresh();
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (_lighter == null) return;

            bool isVisible = _lighter.IsFlameVisible;
            if (_flame.activeSelf != isVisible) _flame.SetActive(isVisible);
            // 見た目を作り直す前のライターには、動くふたがない
            if (_lid != null) _lid.localRotation = Quaternion.Euler(0f, 0f, _openAngle * LidSwing.At(_lighter.LidOpening));
        }
    }
}
