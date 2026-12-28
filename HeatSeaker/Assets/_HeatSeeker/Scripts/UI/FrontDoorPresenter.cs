using HeatSeeker.Core;
using HeatSeeker.Intro;
using UnityEngine;

namespace HeatSeeker.UI
{
    /// <summary>玄関の扉に手が届く時に、照準の下へ操作を出す。</summary>
    public sealed class FrontDoorPresenter : MonoBehaviour
    {
        [SerializeField] private CrosshairView _view;
        [SerializeField, Tooltip("今の言語の文章")] private TextTable _texts;
        [SerializeField] private FrontDoor _door;

        private void OnEnable() => _view.SetText(string.Empty);

        private void LateUpdate()
        {
            if (_view.IsFocused == _door.IsInReach) return;

            _view.IsFocused = _door.IsInReach;
            _view.SetText(_door.IsInReach ? string.Format(_texts.Get(TextKeys.PressFormat), _texts.Get(TextKeys.OpenDoor)) : string.Empty);
        }
    }
}
