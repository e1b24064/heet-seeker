using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Ending
{
    /// <summary>
    /// 出ている間、音を鳴らす。Timelineの帯で出し入れするので、帯をずらせば、音の時刻も変わる。
    /// </summary>
    public sealed class SoundCue : MonoBehaviour
    {
        [SerializeField, Tooltip("音の名前。SoundNamesと同じ")] private string _sound;
        [SerializeField, Range(0f, 1f)] private float _level = 1f;
        [SerializeField, Tooltip("出ている間、くり返すか。切ると、出た時に1回だけ鳴る")] private bool _isLoop;
        [SerializeField, Range(0.5f, 2f), Tooltip("くり返す音の高さ")] private float _pitch = 1f;

        private SoundLoop _loop;

        private void OnEnable()
        {
            if (!_isLoop)
            {
                SoundPlayer.Play(_sound, _level);
                return;
            }

            if (_loop == null) _loop = SoundPlayer.CreateLoop(_sound, transform);
            _loop.Pitch = _pitch;
            _loop.Level = _level;
        }
    }
}
