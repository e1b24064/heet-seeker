using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>スタミナを読み取り、左端の線に伝える。走った時から、満タンに戻るまでだけ出す。</summary>
    public sealed class StaminaPresenter : MonoBehaviour
    {
        [SerializeField] private StaminaView _view;
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerCapture _capture;

        // 走った後に読む
        private void LateUpdate()
        {
            _view.IsVisible = _movement.StaminaRatio < 1f && !_capture.IsCaught && !_capture.IsFrozen;
            _view.Show(_movement.StaminaRatio, _movement.IsExhausted);
        }
    }
}
