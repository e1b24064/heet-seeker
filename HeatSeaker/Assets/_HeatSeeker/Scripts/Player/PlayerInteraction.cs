using HeatSeeker.Core;
using HeatSeeker.Interaction;
using HeatSeeker.Items;
using UnityEngine;

namespace HeatSeeker.Player
{
    /// <summary>
    /// 「使う」キーの行き先を決める。見ている物に何かできればそれを使い、なければ手に持っている物を使う。
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerItems), typeof(PlayerDrinking))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField, Tooltip("Playerの子にしたMain Cameraを入れる")] private Transform _eyes;
        [SerializeField, Min(0f), Tooltip("手が届く距離（m）")] private float _reach = 2f;

        private PlayerInputReader _input;
        private PlayerItems _items;
        private PlayerDrinking _drinking;
        private bool _isUsingHand;

        /// <summary>今、使うキーでできること。画面の表示で使う。</summary>
        public InteractionFocus Focus { get; private set; }

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _items = GetComponent<PlayerItems>();
            _drinking = GetComponent<PlayerDrinking>();
        }

        private void Update()
        {
            IInteractable target = FindTarget();
            bool canInteract = target != null && target.CanInteract(_items);
            // メモや手のメニューを見ている間は何も使えないので、操作の表示も消す
            Focus = _input.IsLookingAtHands ? default : FindFocus(target, canInteract);

            if (!_input.IsLookingAtHands && target is INoticeable noticeable) noticeable.Notice();

            // 缶を温め終わった時に、押したままのキーで続けて飲み始めないようにする
            if (!_input.IsUseHeld || canInteract) _isUsingHand = false;
            else if (_input.WasUsePressed) _isUsingHand = true;

            if (!canInteract && _input.WasUsePressed && target is IRefusable refusable) refusable.Refuse();

            HandMotion motion = HandMotion.Hold;
            if (_input.IsUseHeld)
            {
                if (canInteract) motion = UseTarget(target);
                else if (_isUsingHand) motion = UseHand();
            }
            if (motion != HandMotion.Drink) _drinking.Stop();
            _items.SetMotion(motion);
        }

        private InteractionFocus FindFocus(IInteractable target, bool canInteract)
        {
            if (!canInteract && _drinking.CanDrink)
                return new InteractionFocus(TextKeys.Drink, canInteract: true, isHold: true, isInHand: true, progress: _drinking.Progress);
            if (!canInteract && _items.CanUseWarmer)
                return new InteractionFocus(TextKeys.UseWarmer, canInteract: true, isHold: false, isInHand: true);
            if (!canInteract && _items.CanDrinkBrandy)
                return new InteractionFocus(TextKeys.Drink, canInteract: true, isHold: false, isInHand: true);
            if (target == null) return default;

            float progress = target is ITimedWork work ? work.GetProgress(_items) : 0f;
            return new InteractionFocus(target.GetTextKey(_items), canInteract, target.IsHold, progress: progress,
                listedKeys: (target as IListed)?.GetListedKeys(_items));
        }

        private HandMotion UseTarget(IInteractable target)
        {
            bool isHold = target.IsHold;
            if (isHold || _input.WasUsePressed) target.Interact(_items, Time.deltaTime);
            return isHold ? HandMotion.Reach : HandMotion.Hold;
        }

        private HandMotion UseHand()
        {
            if (_drinking.CanDrink)
            {
                _drinking.Drink(Time.deltaTime);
                return HandMotion.Drink;
            }
            if (_input.WasUsePressed) _items.UseInHand();
            return HandMotion.Hold;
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
