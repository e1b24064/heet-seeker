using UnityEngine;

namespace HeatSeeker.Audio
{
    /// <summary>全部の音が混ざった後に、割れないように抑える。SoundPlayerが、耳（AudioListener）と同じ物に付ける。</summary>
    [RequireComponent(typeof(AudioListener))]
    public sealed class SoundLimiter : MonoBehaviour
    {
        private readonly Limiter _limiter = new Limiter(ceiling: 0.9f, releaseSeconds: 0.25f, lookAheadSeconds: 0.008f);
        private int _sampleRate;

        // 音の計算は別の流れで動き、そこからはUnityの設定を読めないので、先に読んでおく
        private void Awake() => _sampleRate = AudioSettings.outputSampleRate;

        private void OnAudioFilterRead(float[] data, int channels)
        {
            if (_sampleRate > 0) _limiter.Process(data, channels, _sampleRate);
        }
    }
}
