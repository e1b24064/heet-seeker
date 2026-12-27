using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 「使う」キーの行き先を決める。見ている物に何かできればそれを使い、なければ手に持っている物を使う。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerItems))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField, Tooltip("Playerの子にしたMain Cameraを入れる")] private Transform _eyes;
        [SerializeField, Min(0f), Tooltip("手が届く距離（m）")] private float _reach = 2f;

        private PlayerInputReader _input;
        private PlayerItems _items;

        /// <summary>今見ている物。画面の表示で使う。</summary>
        public InteractionFocus Focus { get; private set; }

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _items = GetComponent<PlayerItems>();
        }

        private void Update()
        {
            IInteractable target = FindTarget();
            bool canInteract = target != null && target.CanInteract(_items);
            Focus = target == null
                ? default
                : new InteractionFocus(target.GetTextKey(_items), canInteract, target.IsHold);

            _items.IsReaching = false;
            if (!_input.IsUseHeld) return;

            if (canInteract && target.IsHold)
            {
                target.Interact(_items, Time.deltaTime);
                _items.IsReaching = true;
            }
            else if (_input.WasUsePressed)
            {
                if (canInteract) target.Interact(_items, Time.deltaTime);
                else _items.UseInHand();
            }
        }

        private IInteractable FindTarget()
        {
            return Physics.Raycast(_eyes.position, _eyes.forward, out RaycastHit hit, _reach)
                ? hit.collider.GetComponentInParent<IInteractable>()
                : null;
        }

        // コンポーネントを付けた時に、カメラを探して入れる（エディタだけで呼ばれる）
        private void Reset()
        {
            var view = GetComponentInChildren<Camera>();
            if (view != null) _eyes = view.transform;
        }
    }
}
