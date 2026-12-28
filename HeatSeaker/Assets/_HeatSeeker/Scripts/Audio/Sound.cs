using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace HeatSeeker.Audio
{
    /// <summary>音1つぶんの設定。素材が複数あれば、鳴らすたびに違う物を選ぶ。</summary>
    [Serializable]
    public sealed class Sound
    {
        [SerializeField] private string _name;
        [SerializeField] private SoundKind _kind;
        [SerializeField, Tooltip("この中から、続けて同じ物にならないように選ぶ")] private AudioClip[] _clips = Array.Empty<AudioClip>();
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField, Range(0f, 0.3f), Tooltip("鳴らすたびに、高さを変える幅。0.05なら上下に5%")] private float _pitchRange;
        [SerializeField, Min(0f), Tooltip("これより遠いと聞こえない（m）。0なら、場所に関係なく同じ大きさで鳴る")] private float _farDistance;

        [NonSerialized] private int _last = -1;

        public string Name => _name;

        public SoundKind Kind => _kind;

        public float Volume => _volume;

        public float FarDistance => _farDistance;

        public Sound(string name, SoundKind kind, float volume, float pitchRange, float farDistance)
        {
            _name = name;
            _kind = kind;
            _volume = volume;
            _pitchRange = pitchRange;
            _farDistance = farDistance;
        }

        /// <summary>素材を1つ選ぶ。素材がなければnull。</summary>
        public AudioClip Pick()
        {
            if (_clips.Length == 0) return null;

            int index = Random.Range(0, _clips.Length);
            // 同じ音が続くと、録音だと気づかれてしまう
            if (index == _last) index = (index + 1) % _clips.Length;
            _last = index;
            return _clips[index];
        }

        public float PickPitch() => 1f + Random.Range(-_pitchRange, _pitchRange);

        /// <summary>素材を入れ替える。大きさなどの設定は変えない。</summary>
        public void SetClips(AudioClip[] clips) => _clips = clips;

        /// <summary>ファイル名から、音の名前を取り出す。最後の番号は、同じ音の別の素材を表す。</summary>
        public static string NameOf(string fileName)
        {
            int separator = fileName.LastIndexOf('_');
            bool hasNumber = separator > 0 && int.TryParse(fileName.Substring(separator + 1), out _);
            return hasNumber ? fileName.Substring(0, separator) : fileName;
        }
    }
}
