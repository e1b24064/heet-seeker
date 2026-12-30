using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 玄関ホールの床に落ちている、割れた懐中電灯。調べると、拾い上げてスイッチを押すが、点かずに落とす。
    /// 1回調べると、もう調べられなくなる。直して使う物だと思わせないため。
    /// </summary>
    public sealed class BrokenFlashlight : MonoBehaviour, IInteractable
    {
        [SerializeField, Tooltip("動かす本体。破片と電池は動かさない")] private Transform _body;
        [SerializeField, Min(0f), Tooltip("持ち上げる高さ（m）")] private float _liftHeight = 0.16f;
        [SerializeField, Min(0.01f), Tooltip("持ち上げるのにかかる秒数")] private float _liftSeconds = 0.3f;
        [SerializeField, Min(0.01f), Tooltip("落ちるのにかかる秒数")] private float _dropSeconds = 0.16f;
        [SerializeField, Min(0f), Tooltip("スイッチを押す間隔（秒）")] private float _clickGap = 0.34f;
        [SerializeField, Min(1), Tooltip("スイッチを押す回数")] private int _clicks = 3;
        [SerializeField, Tooltip("持ち上げた時の傾き（度）")] private Vector3 _liftedAngles = new Vector3(0f, 18f, 14f);

        private Vector3 _position;
        private Quaternion _rotation;
        private bool _isBusy;
        private bool _isDone;

        public bool IsHold => false;

        private void Awake()
        {
            _position = _body.localPosition;
            _rotation = _body.localRotation;
        }

        // 動いている間に押しても、手のライターが点いたり消えたりしないように、いつでも受ける
        public bool CanInteract(IHand hand) => !_isDone;

        public string GetTextKey(IHand hand) => _isBusy || _isDone ? null : TextKeys.Flashlight;

        public void Interact(IHand hand, float deltaTime)
        {
            if (!_isBusy) StartCoroutine(Try());
        }

        private IEnumerator Try()
        {
            _isBusy = true;
            SoundPlayer.PlayAt(SoundNames.Metal, transform.position, 0.35f);
            yield return Move(0f, 1f, _liftSeconds);
            for (int i = 0; i < _clicks; i++)
            {
                yield return new WaitForSeconds(_clickGap);
                SoundPlayer.Play(SoundNames.Switch);
                yield return Shake();
            }
            yield return new WaitForSeconds(_clickGap);
            yield return Move(1f, 0f, _dropSeconds);
            SoundPlayer.PlayAt(SoundNames.Metal, transform.position, 0.8f);
            SoundPlayer.PlayAt(SoundNames.Bottle, transform.position, 0.35f);
            _isBusy = false;
            _isDone = true;
            Murmur.Say(TextKeys.MurmurFlashlight);
        }

        private IEnumerator Move(float from, float to, float seconds)
        {
            for (float time = 0f; time < seconds; time += Time.deltaTime)
            {
                Pose(Mathf.SmoothStep(from, to, time / seconds), 0f);
                yield return null;
            }
            Pose(to, 0f);
        }

        // 押した手ごたえで、少しだけ揺れる
        private IEnumerator Shake()
        {
            const float Seconds = 0.12f;
            for (float time = 0f; time < Seconds; time += Time.deltaTime)
            {
                Pose(1f, Mathf.Sin(time / Seconds * Mathf.PI) * 5f);
                yield return null;
            }
            Pose(1f, 0f);
        }

        private void Pose(float lifted, float shake)
        {
            _body.localPosition = _position + Vector3.up * (_liftHeight * lifted);
            _body.localRotation = Quaternion.Euler(_liftedAngles * lifted + Vector3.forward * shake) * _rotation;
        }
    }
}
