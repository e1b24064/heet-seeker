using UnityEngine;

namespace HeatSeeker.Audio
{
    /// <summary>
    /// 音源1つ。音の種類に合わせて、冷えた時のこもりと、ポーズ中に止まるかどうかを決める。
    /// </summary>
    [RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
    public sealed class SoundSource : MonoBehaviour
    {
        private AudioSource _source;
        private AudioLowPassFilter _filter;
        private bool _isMuffled;
        private float _muffling = -1f;
        private float _playedVolume;
        private bool _isScreen;

        /// <summary>もとの音源。大きさや始める時刻を、自分で動かしたい時に使う。</summary>
        public AudioSource Audio => _source;

        /// <summary>鳴り終わる時刻。ポーズ中は時刻も止まるので、続きから鳴る音とずれない。</summary>
        public float EndTime { get; private set; } = float.NegativeInfinity;

        // こもりは音源のあるオブジェクトの全部に効くので、1つずつ分ける
        public static SoundSource Create(Transform parent)
        {
            // 出したまま付けると、鳴らす物がないうちに自動で鳴り始めて、警告が出る
            var target = new GameObject("Sound");
            target.SetActive(false);
            target.transform.SetParent(parent, false);
            target.AddComponent<AudioSource>().playOnAwake = false;
            var source = target.AddComponent<SoundSource>();
            target.SetActive(true);
            return source;
        }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.dopplerLevel = 0f;
            _source.rolloffMode = AudioRolloffMode.Linear;
            _source.minDistance = SoundPlayer.Near;
            _filter = GetComponent<AudioLowPassFilter>();
            Muffle();
        }

        /// <summary>音に合わせて、音源を整える。</summary>
        /// <param name="isPlaced">その場所から鳴らすか。falseなら、頭の中で鳴る</param>
        public void SetUp(Sound sound, bool isPlaced)
        {
            bool isScreen = sound.Kind == SoundKind.Screen;
            _source.ignoreListenerPause = isScreen;
            _source.ignoreListenerVolume = isScreen;
            _source.spatialBlend = isPlaced && sound.FarDistance > 0f ? 1f : 0f;
            _source.maxDistance = Mathf.Max(sound.FarDistance, SoundPlayer.Near + 0.1f);
            _isMuffled = SoundMuffling.Affects(sound.Kind);
            Muffle();
        }

        /// <summary>1回鳴らす。鳴っている途中なら、新しい音に変わる。</summary>
        public void Play(Sound sound, float level, bool isPlaced)
        {
            AudioClip clip = sound.Pick();
            if (clip == null) return;

            SetUp(sound, isPlaced);
            float pitch = sound.PickPitch();
            _source.clip = clip;
            _source.loop = false;
            _source.pitch = pitch;
            _isScreen = sound.Kind == SoundKind.Screen;
            _playedVolume = SoundPlayer.VolumeOf(sound) * level * (_isScreen ? SoundPlayer.ScreenVolume : 1f);
            EndTime = Time.time + clip.length / pitch;
            StepBack();
            _source.Play();
        }

        public void Stop()
        {
            _source.Stop();
            EndTime = float.NegativeInfinity;
        }

        private void LateUpdate()
        {
            Muffle();
            if (Time.time < EndTime) StepBack();
        }

        // 前に出したい音がある間は、後ろに下がる。画面の音はポーズ中も鳴るので、下げない
        private void StepBack() => _source.volume = _playedVolume * (_isScreen ? 1f : SoundPlayer.VolumeBehind(this));

        private void Muffle()
        {
            float amount = _isMuffled ? SoundPlayer.Muffling : 0f;
            if (Mathf.Approximately(amount, _muffling)) return;

            _muffling = amount;
            _filter.cutoffFrequency = SoundMuffling.CutoffAt(amount);
        }
    }
}
