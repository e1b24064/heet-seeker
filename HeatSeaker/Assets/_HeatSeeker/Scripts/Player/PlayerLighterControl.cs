using HeatSeeker.Fire;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// Eでライターを点ける、消す。
    /// 持ち物と「Eで使う」の仕組み（#14、#15）ができたら、そちらに置き換える。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerLighterControl : MonoBehaviour
    {
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる")]
        private Lighter _lighter;

        private PlayerInputReader _input;

        private void Awake() => _input = GetComponent<PlayerInputReader>();

        private void Update()
        {
            if (_input.WasUsePressed) _lighter.Toggle();
        }
    }
}
