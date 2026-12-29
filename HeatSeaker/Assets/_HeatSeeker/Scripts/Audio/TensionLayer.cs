using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Audio
{
    /// <summary>追われている間に重ねる音の1つ。頭の中で鳴るように聞かせる。</summary>
    [Serializable]
    public sealed class TensionLayer
    {
        // すべての層を同じ瞬間に始めるために、少しだけ先を予約する
        private const double StartDelay = 0.05;

        [Tooltip("xが遠い時、yが近い時の大きさ")] public Vector2 Volume;

        private Sound _sound;
        private SoundSource _source;

        public TensionLayer(float far, float near) => Volume = new Vector2(far, near);

        public void SetUp(string soundName, Transform parent)
        {
            _source = SoundPlayer.CreateSource(parent);
            _sound = SoundPlayer.Find(soundName);
            if (_sound == null) return;

            _source.SetUp(_sound, isPlaced: false);
            _source.Audio.clip = _sound.Pick();
            _source.Audio.loop = true;
        }

        /// <summary>歯の刻みが鼓動に合うように、全部の層を同時に始める。</summary>
        public static void StartTogether(IEnumerable<TensionLayer> layers)
        {
            double start = AudioSettings.dspTime + StartDelay;
            foreach (TensionLayer layer in layers)
            {
                AudioSource audioSource = layer._source.Audio;
                audioSource.volume = 0f;
                if (audioSource.clip != null) audioSource.PlayScheduled(start);
            }
        }

        /// <summary>目指す大きさへ近づける。距離が急に変わっても、音が段にならないようにする。</summary>
        public void MoveTo(float volume, float deltaTime)
        {
            if (_sound == null) return;
            AudioSource audioSource = _source.Audio;
            audioSource.volume = Mathf.MoveTowards(audioSource.volume, volume * SoundPlayer.VolumeOf(_sound), deltaTime * 2f);
        }

        public void Stop() => _source.Audio.Stop();
    }
}
