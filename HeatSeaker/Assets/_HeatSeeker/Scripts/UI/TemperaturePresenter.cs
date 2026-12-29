using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>体温を読み取り、体温計に伝える。プレイ中の左上と、手のメニューの両方で使う。Player側は、画面のことを知らない。</summary>
    public sealed class TemperaturePresenter : MonoBehaviour
    {
        [SerializeField] private TemperatureView _view;
        [SerializeField] private PlayerTemperature _temperature;
        [SerializeField] private PlayerCapture _capture;
        [SerializeField] private PlayerBrowsing _browsing;
        [SerializeField, Tooltip("手のメニューの中の体温計か。メニューと一緒に出たり消えたりするので、自分では隠れない")] private bool _isInMenu;
        [SerializeField, Range(0, 100), Tooltip("これより低いと、危ないことを伝える（%）")] private int _dangerPercent = 25;

        private int _shown = -1;
        private float _before = BodyTemperature.MaxPercent;

        // 体温が変わった後に読む
        private void LateUpdate()
        {
            // 捕まっている間はGuestの顔だけを見せ、手のメニューを開いている間は、そちらの体温計に任せる
            _view.IsVisible = _isInMenu || !_capture.IsCaught && !_browsing.IsOpen && !_temperature.IsFrozen;

            // ポーズ中は変わらないので、直前の見た目を残す
            if (Time.deltaTime > 0f)
            {
                _view.IsRising = _temperature.Percent > _before;
                _before = _temperature.Percent;
            }

            int percent = _temperature.WholePercent;
            if (percent == _shown) return;

            _shown = percent;
            _view.SetPercent(percent);
            _view.IsInDanger = percent < _dangerPercent;
        }
    }
}
