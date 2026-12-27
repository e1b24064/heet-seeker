using UnityEngine;

namespace HeatSeeker.Fire
{
    /// <summary>ライターの見た目の炎。手に持っているライターが点いている間だけ出す。</summary>
    public sealed class LighterFlame : MonoBehaviour
    {
        [SerializeField] private GameObject _flame;

        private Lighter _lighter;

        /// <summary>このライターの火に合わせる。呼ばなければ、炎は出ない。</summary>
        public void Follow(Lighter lighter) => _lighter = lighter;

        private void Update()
        {
            bool isLit = _lighter != null && _lighter.IsLit;
            if (_flame.activeSelf != isLit) _flame.SetActive(isLit);
        }
    }
}
