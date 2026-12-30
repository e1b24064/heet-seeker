using System.Linq;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>
    /// Playerが見ている物を読み取り、照準の表示に伝える。Player側は、画面のことを知らない。
    /// </summary>
    public sealed class CrosshairPresenter : MonoBehaviour
    {
        [SerializeField] private CrosshairView _view;
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField] private PlayerInteraction _interaction;
        [SerializeField] private PlayerCapture _capture;

        private InteractionFocus _shown;

        private void Start() => Show(default);

        private void OnEnable() => GameSettings.LanguageChanged += Refresh;

        private void OnDisable() => GameSettings.LanguageChanged -= Refresh;

        private void Refresh() => Show(_shown);

        // Playerが見ている物を調べた後に読む
        private void LateUpdate()
        {
            // 捕まっている間と、死ぬ場面では、Guestの顔だけを見せる
            _view.IsVisible = !_capture.IsCaught && !_capture.IsFrozen;

            InteractionFocus focus = _interaction.Focus;
            _view.Progress = focus.Progress;
            if (!focus.LooksSame(_shown)) Show(focus);
        }

        private void Show(InteractionFocus focus)
        {
            _shown = focus;
            // 点は「見ている物に使えるか」だけを表す
            _view.IsFocused = focus.CanInteract && !focus.IsInHand;
            _view.SetText(ToText(focus));
        }

        private string ToText(InteractionFocus focus)
        {
            if (focus.TextKey == null) return string.Empty;

            string text = _texts.Get(focus.TextKey);
            if (focus.ListedKeys != null)
                text += "\n" + string.Join(_texts.Get(TextKeys.ListSeparator), focus.ListedKeys.Select(_texts.Get));
            if (!focus.CanInteract) return text;
            return string.Format(_texts.Get(focus.IsHold ? TextKeys.HoldFormat : TextKeys.PressFormat), text);
        }
    }
}
