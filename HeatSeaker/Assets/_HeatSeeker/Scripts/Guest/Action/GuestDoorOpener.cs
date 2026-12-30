using HeatSeeker.Core;
using HeatSeeker.Mansion;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// 進む道に閉まった扉があれば開け、開くまで手前で待つ。追っている時は、着くまでに開ききるように、離れた所から叩き開ける。
    /// 閉めはしないので、開いた扉がGuestの通った跡になる。
    /// </summary>
    [RequireComponent(typeof(GuestMover))]
    public sealed class GuestDoorOpener : MonoBehaviour
    {
        private const int MaxCorners = 32;

        [SerializeField, Min(0f), Tooltip("向こうへ開く扉の、手前で待つ距離（m）")] private float _pushDistance = 0.9f;
        [SerializeField, Min(0f), Tooltip("こちらへ開く扉の、手前で待つ距離（m）。開く板に当たらない所")] private float _pullDistance = 1.55f;
        [SerializeField, Range(0f, 1f), Tooltip("扉がどれだけ開いたら通るか")] private float _passOpenness = 0.85f;
        [SerializeField, Min(0.05f), Tooltip("彷徨っている時に、開ける秒数")] private float _openSeconds = 1.2f;
        [SerializeField, Min(0.05f), Tooltip("追っている時に、開ける秒数")] private float _slamSeconds = 0.25f;
        [SerializeField, Min(0f), Tooltip("これより速く進んでいる時は、叩き開ける（m/秒）")] private float _slamSpeed = 2.5f;

        private readonly Vector3[] _corners = new Vector3[MaxCorners];
        private GuestMover _mover;

        private void Awake() => _mover = GetComponent<GuestMover>();

        private void OnDisable() => _mover.IsHeld = false;

        private void Update()
        {
            bool isSlamming = _mover.Speed > _slamSpeed;
            float seconds = isSlamming ? _slamSeconds : _openSeconds;
            // 叩き開ける時は、開くまでに進む分だけ、早く開け始める
            float lead = isSlamming ? _mover.Speed * _slamSeconds : 0f;

            bool mustWait = false;
            int count = -1;
            foreach (Door door in Door.All)
            {
                if (door.IsBlocked || door.Openness >= 1f) continue;

                float waitDistance = door.OpensToward(transform.position) ? _pullDistance : _pushDistance;
                if (FloorDistance.Between(transform.position, door.Center) > waitDistance + lead) continue;

                // 道を調べるのは重いので、近くに閉まった扉がある時だけにする
                if (count < 0) count = _mover.GetRoute(_corners);
                float? distance = DoorRoute.DistanceTo(_corners, count, door.Center, door.transform.right, Door.Width);
                if (distance == null || distance > waitDistance + lead) continue;

                door.Open(seconds);
                mustWait |= distance <= waitDistance && door.Openness < _passOpenness;
            }
            _mover.IsHeld = mustWait;
        }
    }
}
