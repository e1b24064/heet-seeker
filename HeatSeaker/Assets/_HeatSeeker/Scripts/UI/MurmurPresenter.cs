using HeatSeeker.Core;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>主人公の独り言を受け取り、今の言語の文章にして画面へ伝える。</summary>
    public sealed class MurmurPresenter : MonoBehaviour
    {
        [SerializeField] private MurmurView _view;
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerCapture _capture;

        private void OnEnable() => Murmur.Said += OnSaid;

        private void OnDisable() => Murmur.Said -= OnSaid;

        private void OnSaid(string key) => _view.Show(_texts.Get(key));

        private void Update()
        {
            // 襲われたら、独り言どころではなくなる
            if (_capture.IsCaught || _capture.IsFrozen) _view.Hide();
            _view.IsVisible = !_input.IsLookingAtHands;
        }
    }
}
