using System.Collections;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Interaction;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>
    /// 入ってきた玄関の扉の内側。始まってすぐに、後ろで閉まる音がして、もう開かない。
    /// 開けようとすると、ガタガタと揺れるだけ。
    /// </summary>
    public sealed class EntranceDoor : MonoBehaviour, IInteractable, IRefusable
    {
        [SerializeField, Tooltip("左右の扉の板")] private Transform[] _leaves;
        [SerializeField, Min(0f), Tooltip("始まってから、閉まる音が鳴るまでの秒数。画面が明るくなるのを待つ")] private float _closeDelay = 0.7f;
        [SerializeField, Min(0.01f), Tooltip("揺れる秒数")] private float _rattleSeconds = 0.45f;
        [SerializeField, Min(0f), Tooltip("揺れる幅（m）")] private float _rattleDistance = 0.012f;
        [SerializeField, Min(0f), Tooltip("揺れる速さ")] private float _rattleSpeed = 55f;

        private Vector3[] _rest;
        private Coroutine _rattle;

        public bool IsHold => false;

        private IEnumerator Start()
        {
            _rest = new Vector3[_leaves.Length];
            for (int i = 0; i < _leaves.Length; i++) _rest[i] = _leaves[i].localPosition;

            yield return new WaitForSeconds(_closeDelay);
            SoundPlayer.PlayAt(SoundNames.DoorClose, transform.position + Vector3.up);
            yield return Rattle();
        }

        public bool CanInteract(IHand hand) => false;

        public string GetTextKey(IHand hand) => TextKeys.WontOpen;

        public void Interact(IHand hand, float deltaTime)
        {
        }

        public void Refuse()
        {
            SoundPlayer.PlayAt(SoundNames.DoorLocked, transform.position + Vector3.up);
            if (_rattle != null) StopCoroutine(_rattle);
            _rattle = StartCoroutine(Rattle());
        }

        private IEnumerator Rattle()
        {
            for (float time = 0f; time < _rattleSeconds; time += Time.deltaTime)
            {
                Shift(_rattleDistance * (1f - time / _rattleSeconds), time);
                yield return null;
            }
            Shift(0f, 0f);
        }

        // 左右をずらして揺らし、1枚の板に見えないようにする
        private void Shift(float distance, float time)
        {
            for (int i = 0; i < _leaves.Length; i++)
                _leaves[i].localPosition = _rest[i] + Vector3.forward * (Mathf.Sin(time * _rattleSpeed + i * 1.9f) * distance);
        }
    }
}
