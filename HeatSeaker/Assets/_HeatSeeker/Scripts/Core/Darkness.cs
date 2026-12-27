using UnityEngine;

namespace HeatSeeker.Core
{
    /// <summary>
    /// シーンにDarknessProfileの暗さを反映し続ける。シーンに1つ置く。
    /// </summary>
    [ExecuteAlways]
    public sealed class Darkness : MonoBehaviour
    {
        [SerializeField] private DarknessProfile _profile;

        private void OnEnable() => Apply();

        // Play中に値を動かしながら、見た目を確かめられるようにする
        private void Update() => Apply();

        private void Apply()
        {
            if (_profile != null) _profile.Apply();
        }
    }
}
