using HeatSeeker.Core;
using HeatSeeker.Mansion;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 進む先に閉まった扉があれば開ける。閉めはしないので、開いた扉がGuestの通った跡になる。
    /// </summary>
    [RequireComponent(typeof(GuestMover))]
    public sealed class GuestDoorOpener : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("扉に手が届く距離（m）")] private float _reach = 1.3f;
        [SerializeField, Range(0f, 90f), Tooltip("進む向きから、これより横にある扉は開けない（度）")]
        private float _maxAngle = 50f;
        [SerializeField, Min(0.05f), Tooltip("彷徨っている時に、開ける秒数")] private float _openSeconds = 1.2f;
        [SerializeField, Min(0.05f), Tooltip("追っている時に、開ける秒数")] private float _slamSeconds = 0.25f;
        [SerializeField, Min(0f), Tooltip("これより速く進んでいる時は、叩き開ける（m/秒）")] private float _slamSpeed = 2.5f;

        private GuestMover _mover;

        private void Awake() => _mover = GetComponent<GuestMover>();

        private void Update()
        {
            Vector3 heading = _mover.Heading;
            if (heading.sqrMagnitude < 0.01f) return;

            foreach (Door door in Door.All)
            {
                if (door.IsOpen || door.IsBlocked || !IsAhead(door, heading)) continue;
                door.Open(transform.position, heading.magnitude > _slamSpeed ? _slamSeconds : _openSeconds);
            }
        }

        private bool IsAhead(Door door, Vector3 heading)
        {
            Vector3 toDoor = door.Center - transform.position;
            float distance = FloorDistance.Between(transform.position, door.Center);
            toDoor.y = 0f;
            return distance <= _reach && Vector3.Angle(heading, toDoor) <= _maxAngle;
        }
    }
}
