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

        /// <summary>ふたを動かす。演出で、自分で動かす時に使う。</summary>
        /// <param name="opening">0で閉じていて、1で開ききっている</param>
        public void SetLid(float opening)
        {
            // 見た目を作り直す前のライターには、動くふたがない
            if (_lid != null) _lid.localRotation = Quaternion.Euler(0f, 0f, _openAngle * LidSwing.At(opening));
        }

        /// <summary>炎を出すか消す。演出で、自分で動かす時に使う。</summary>
        public void ShowFlame(bool isVisible)
        {
            if (_flame.activeSelf != isVisible) _flame.SetActive(isVisible);
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (_lighter == null) return;

            ShowFlame(_lighter.IsFlameVisible);
            SetLid(_lighter.LidOpening);
        }
    }
}
