using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Audio
{
    /// <summary>
    /// ゲームで使う音の一覧。素材も大きさも、ここだけで差し替えられる。
    /// 素材を増やした時は、メニューの「音を付ける」で入れ直す。変えた大きさは残る。
    /// </summary>
    public sealed class SoundCatalog : ScriptableObject
    {
        [Header("種類ごとの音量")]
        [SerializeField, Range(0f, 1f), Tooltip("風、館のきしみ")] private float _environment = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("足音、扉、火、アイテム")] private float _action = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("Guestの声、足音")] private float _guest = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("自分の息、心臓")] private float _body = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("見つかった時、追われる間、捕まった時")] private float _tension = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("メニュー")] private float _screen = 1f;

        [Space]
        [SerializeField] private List<Sound> _sounds = new List<Sound>();

        [NonSerialized] private Dictionary<string, Sound> _byName;

        public List<Sound> Sounds => _sounds;

        /// <summary>名前で探す。なければnull。</summary>
        public Sound Find(string soundName)
        {
            if (_byName == null)
            {
                _byName = new Dictionary<string, Sound>();
                foreach (Sound sound in _sounds) _byName[sound.Name] = sound;
            }
            return _byName.TryGetValue(soundName, out Sound found) ? found : null;
        }

        /// <summary>種類の音量を掛けた、鳴らす時の大きさ。</summary>
        public float VolumeOf(Sound sound) => sound.Volume * VolumeOf(sound.Kind);

        private float VolumeOf(SoundKind kind)
        {
            switch (kind)
            {
                case SoundKind.Environment: return _environment;
                case SoundKind.Action: return _action;
                case SoundKind.Guest: return _guest;
                case SoundKind.Body: return _body;
                case SoundKind.Tension: return _tension;
                default: return _screen;
            }
        }
    }
}
