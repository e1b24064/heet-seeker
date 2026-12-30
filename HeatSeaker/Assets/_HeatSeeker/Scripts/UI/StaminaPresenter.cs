using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>スタミナを読み取り、ゲージに伝える。走った時から満タンに戻るまでと、ブランデーが効いている間だけ出す。</summary>
    public sealed class StaminaPresenter : MonoBehaviour
    {
        [SerializeField] private StaminaView _view;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField, Tooltip("捕まることのない、導入の場面では空のままにする")] private PlayerCapture _capture;

        // 効き目が切れる前に、点滅で知らせる秒数
        private const float WarningSeconds = 3f;

        private bool IsHeld => _capture != null && (_capture.IsCaught || _capture.IsFrozen);

        // 走った後に読む
        private void LateUpdate()
        {
            float kept = _movement.StaminaKeptSeconds;
            _view.IsVisible = (_movement.StaminaRatio < 1f || kept > 0f) && !IsHeld;
            _view.Show(_movement.StaminaRatio, _movement.IsExhausted);
            _view.ShowBrandy(kept > 0f, isEnding: kept < WarningSeconds);
        }
    }
}
