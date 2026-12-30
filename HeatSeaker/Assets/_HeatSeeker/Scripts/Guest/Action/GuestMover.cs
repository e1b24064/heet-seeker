using HeatSeeker.Mansion;
using UnityEngine;
using UnityEngine.AI;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// Guestを目的地まで歩かせる。どこへ行くかは決めない（それは行動の仕事）。
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class GuestMover : MonoBehaviour
    {
        // 目的地の近くに歩ける場所があるかを、この範囲で探す
        private const float SampleDistance = 1f;
        private const float SamePlaceDistance = 0.2f;

        [SerializeField, Min(0f), Tooltip("向きを変える速さ（度/秒）")]
        private float _turnSpeed = 360f;
        [SerializeField, Range(0f, 1f), Tooltip("行き先をランダムに探す時に、違う階を調べる割合")]
        private float _otherFloorRatio = 0.3f;

        private NavMeshAgent _agent;
        private NavMeshPath _path;
        private bool _isHeld;

        /// <summary>目的地に着いたか。歩ける場所にいない時も、着いたことにする。</summary>
        public bool HasArrived =>
            !_agent.isOnNavMesh || !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance + 0.05f;

        /// <summary>目的地へ向かう速さ（m/秒）。</summary>
        public float Speed => _agent.speed;

        /// <summary>道の途中で待たせるか。扉が開くまで待つ時に使う。行き先は忘れない。</summary>
        public bool IsHeld
        {
            get => _isHeld;
            set
            {
                if (_isHeld == value) return;

                _isHeld = value;
                if (!_agent.enabled || !_agent.isOnNavMesh) return;

                _agent.isStopped = value;
                if (value) _agent.velocity = Vector3.zero;
            }
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _path = new NavMeshPath();
            _agent.angularSpeed = _turnSpeed;
            _agent.acceleration = 20f;
        }

        /// <summary>目的地へ歩き始める。</summary>
        /// <param name="stopDistance">目的地のどれだけ手前で止まるか（m）</param>
        public void MoveTo(Vector3 destination, float speed, float stopDistance = 0f)
        {
            if (!TryGetReady()) return;

            _agent.speed = speed;
            _agent.stoppingDistance = stopDistance;
            _agent.isStopped = _isHeld;

            // 追う間は毎フレーム呼ばれるので、行き先がほとんど同じなら道順を探し直さない
            bool hasRoute = _agent.hasPath || _agent.pathPending;
            bool isSamePlace = (_agent.destination - destination).sqrMagnitude < SamePlaceDistance * SamePlaceDistance;
            if (!hasRoute || !isSamePlace) _agent.SetDestination(destination);
        }

        /// <summary>その場で止まる。</summary>
        public void Stop()
        {
            if (!TryGetReady()) return;

            _agent.isStopped = true;
            _agent.ResetPath();
            _agent.velocity = Vector3.zero;
        }

        /// <summary>これから歩く道の曲がり角を、今いる場所から順に書き込む。</summary>
        /// <returns>曲がり角の数。行き先がなければ0</returns>
        public int GetRoute(Vector3[] corners) =>
            _agent.enabled && _agent.isOnNavMesh && _agent.hasPath ? _agent.path.GetCornersNonAlloc(corners) : 0;

        /// <summary>歩かずに、その場で向きだけを変える。毎フレーム呼ぶ。</summary>
        public void TurnTowards(Vector3 direction, float deltaTime) => TurnTowards(direction, deltaTime, _turnSpeed);

        /// <param name="degreesPerSecond">向きを変える速さ（度/秒）</param>
        public void TurnTowards(Vector3 direction, float deltaTime, float degreesPerSecond)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(direction), degreesPerSecond * deltaTime);
        }

        /// <summary>向きを変えずに、その分だけずらす。歩ける範囲からは出ない。</summary>
        public void Slide(Vector3 offset)
        {
            if (TryGetReady()) _agent.Move(offset);
        }

        /// <summary>今いる場所から歩いて行ける所を、ランダムに1つ探す。</summary>
        public bool TryFindRandomPoint(float minDistance, float maxDistance, out Vector3 point)
        {
            const int Attempts = 20;
            point = transform.position;
            if (!TryGetReady()) return false;

            for (int i = 0; i < Attempts; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                Vector3 candidate = transform.position + direction * Random.Range(minDistance, maxDistance);
                if (Random.value < _otherFloorRatio)
                    candidate.y += Random.value < 0.5f ? RoomCatalog.FloorHeight : -RoomCatalog.FloorHeight;

                if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas)) continue;
                // 壁の向こうなど、道がつながっていない場所は選ばない
                if (!_agent.CalculatePath(hit.position, _path) || _path.status != NavMeshPathStatus.PathComplete) continue;

                point = hit.position;
                return true;
            }
            return false;
        }

        // 歩ける範囲は始まってから作るので、それができた後に使い始める
        private bool TryGetReady()
        {
            if (!_agent.enabled) _agent.enabled = true;
            return _agent.isOnNavMesh;
        }

        // コンポーネントを付けた時の初期値（エディタだけで呼ばれる）
        private void Reset()
        {
            var agent = GetComponent<NavMeshAgent>();
            agent.radius = 0.3f;
            agent.height = 2f;
            // 歩ける範囲ができる前に動き出すと警告が出るので、最初は切っておく
            agent.enabled = false;
        }
    }
}
