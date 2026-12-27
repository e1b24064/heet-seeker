using HeatSeeker.Fire;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// Eでライターを点ける、消す。燃えていない暖炉を見ている時は、薪をくべる。
    /// 持ち物と「Eで使う」の仕組み（#14、#15）ができたら、そちらに置き換える。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerLighterControl : MonoBehaviour
    {
        [SerializeField, Tooltip("Main Cameraの子にしたLighterを入れる")]
        private Lighter _lighter;
        [SerializeField, Min(0f), Tooltip("暖炉に手が届く距離（m）")]
        private float _reach = 2f;

        private PlayerInputReader _input;

        private void Awake() => _input = GetComponent<PlayerInputReader>();

        private void Update()
        {
            if (!_input.WasUsePressed) return;

            if (TryFindUnlitFireplace(out Fireplace fireplace)) fireplace.AddWood();
            else _lighter.Toggle();
        }

        // 薪を持っているかどうかは、持ち物（#14）ができてから調べる
        private bool TryFindUnlitFireplace(out Fireplace fireplace)
        {
            fireplace = null;
            Transform eyes = _lighter.transform.parent;
            if (Physics.Raycast(eyes.position, eyes.forward, out RaycastHit hit, _reach))
                fireplace = hit.collider.GetComponentInParent<Fireplace>();
            return fireplace != null && !fireplace.IsBurning;
        }
    }
}
