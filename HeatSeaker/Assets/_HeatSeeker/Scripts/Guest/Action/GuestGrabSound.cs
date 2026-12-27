using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 捕まえた時の音。頭の中で鳴っているように聞かせるため、場所に関係なく同じ大きさで鳴らす。
    /// </summary>
    public sealed class GuestGrabSound : MonoBehaviour
    {
        [SerializeField, Tooltip("息を吸い込みながら飛びつく音")] private AudioClip _lunge;
        [SerializeField, Tooltip("顔が目の前で止まった瞬間の衝撃。急に切れて静かになる")] private AudioClip _scare;
        [SerializeField, Tooltip("肌が張り付く音")] private AudioClip _stick;
        [SerializeField, Tooltip("吸い続ける音（くり返す）")] private AudioClip _suction;
        [SerializeField, Tooltip("手で払う音")] private AudioClip _swat;
        [SerializeField, Tooltip("ベリッと剥がれる音")] private AudioClip _rip;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float _scareVolume = 1f;

        private AudioSource _once;
        private AudioSource _loop;

        private void Awake()
        {
            _once = CreateSource();
            _loop = CreateSource();
            _loop.clip = _suction;
            _loop.loop = true;
        }

        public void PlayLunge()
        {
            if (_lunge != null) _once.PlayOneShot(_lunge, _volume);
        }

        /// <summary>顔が目の前で止まった。</summary>
        public void PlayScare()
        {
            if (_scare != null) _once.PlayOneShot(_scare, _scareVolume);
        }

        /// <summary>吸い始める。</summary>
        public void StartSuction()
        {
            if (_suction != null) _loop.Play();
        }

        /// <summary>吸う強さを変える。強いほど大きく、低く鳴る。</summary>
        /// <param name="strength">0〜1</param>
        public void SetSuction(float strength)
        {
            _loop.volume = Mathf.Lerp(0.45f, 1f, strength) * _volume;
            _loop.pitch = Mathf.Lerp(1.1f, 0.75f, strength);
        }

        public void StopSuction()
        {
            if (_loop != null) _loop.Stop();
        }

        /// <summary>手で払う。続けて鳴っても同じ音に聞こえないように、毎回大きさを変える。</summary>
        public void PlaySwat()
        {
            if (_swat != null) _once.PlayOneShot(_swat, _volume * Random.Range(0.6f, 1f));
        }

        /// <summary>肌が張り付く。</summary>
        public void PlayStick()
        {
            if (_stick != null) _once.PlayOneShot(_stick, _volume);
        }

        public void PlayRip()
        {
            if (_rip != null) _once.PlayOneShot(_rip, _volume);
        }

        private AudioSource CreateSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }
    }
}
