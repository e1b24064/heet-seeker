using UnityEngine;

namespace HeatSeeker.Audio
{
    /// <summary>
    /// 鳴らし続ける音。大きさを決めると、そこまで滑らかに変わり、0になると止まる。
    /// </summary>
    public sealed class SoundLoop : MonoBehaviour
    {
        private SoundSource _source;
        private Sound _sound;
        private bool _isLoop;
        private bool _hasStarted;
        private float _current;
        private int _heldFrame = -10;

        /// <summary>目指す大きさ。0〜1で、一覧の大きさに掛ける。</summary>
        public float Level { get; set; }

        /// <summary>高さの倍率。1でそのまま。</summary>
        public float Pitch { get; set; } = 1f;

        /// <summary>0から1まで大きくなる秒数。</summary>
        public float FadeIn { get; set; } = 0.1f;

        /// <summary>1から0まで小さくなる秒数。</summary>
        public float FadeOut { get; set; } = 0.25f;

        internal void SetUp(SoundSource source, Sound sound, bool isLoop)
        {
            _source = source;
            _sound = sound;
            _isLoop = isLoop;
            if (sound != null) source.SetUp(sound, isPlaced: true);
        }

        /// <summary>このフレームの間だけ鳴らす。キーを押し続けている間、毎フレーム呼ぶ。</summary>
        public void Hold() => _heldFrame = Time.frameCount;

        private void LateUpdate()
        {
            if (_sound == null) return;

            // 呼ぶ側とどちらが先に動いても途切れないよう、1フレーム余裕を持つ
            float target = Time.frameCount - _heldFrame <= 1 ? 1f : Level;
            float seconds = target > _current ? FadeIn : FadeOut;
            _current = Mathf.MoveTowards(_current, target, Time.deltaTime / Mathf.Max(seconds, 0.001f));

            if (_current <= 0f)
            {
                if (_hasStarted) _source.Audio.Stop();
                _hasStarted = false;
                return;
            }
            if (!_hasStarted) Begin();
            _source.Audio.volume = SoundPlayer.VolumeOf(_sound) * _current;
            _source.Audio.pitch = Pitch;
        }

        // くり返さない音は、鳴り終わった後に、もう一度小さくしてから始める
        private void Begin()
        {
            _hasStarted = true;
            AudioSource audioSource = _source.Audio;
            audioSource.clip = _sound.Pick();
            audioSource.loop = _isLoop;
            if (audioSource.clip == null) return;

            audioSource.volume = 0f;
            audioSource.Play();
        }
    }
}
