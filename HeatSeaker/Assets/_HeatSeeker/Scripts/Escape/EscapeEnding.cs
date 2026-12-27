using HeatSeeker.Player;
using HeatSeeker.Temperature;
using UnityEngine;

namespace HeatSeeker.Escape
{
    /// <summary>
    /// 脱出した瞬間に、Guestと体温と操作を止める。画面が白くなる間に、捕まったり凍死したりしないようにする。
    /// </summary>
    [RequireComponent(typeof(Snowcat))]
    public sealed class EscapeEnding : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerTemperature _temperature;
        [SerializeField] private GameObject _guest;

        private void OnEnable() => GetComponent<Snowcat>().Departed += Finish;

        private void OnDisable() => GetComponent<Snowcat>().Departed -= Finish;

        private void Finish()
        {
            _guest.SetActive(false);
            _temperature.enabled = false;
            _input.IsLocked = true;
            Debug.Log("脱出した", this);
        }
    }
}
