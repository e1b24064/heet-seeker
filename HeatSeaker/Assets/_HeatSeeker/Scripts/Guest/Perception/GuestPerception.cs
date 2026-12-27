using HeatSeeker.Core;
using HeatSeeker.Escape;
using HeatSeeker.Fire;
using HeatSeeker.Player;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>
    /// シーンの中のPlayerを観察して、Guestの記憶を更新する。
    /// </summary>
    // 判断が読むより先に、記憶を新しくしておく
    [DefaultExecutionOrder(-10)]
    public sealed class GuestPerception : MonoBehaviour
    {
        // 頭だけを机の上から出していても、胴体だけが見えていても気づくように、2か所を調べる
        private const float ChestBelowEyes = 0.5f;
        // 這いつくばっている時の、頭から足の先までの長さ
        private const float LyingBodyLength = 1.6f;

        [Header("観察する相手")]
        [SerializeField, Tooltip("Main Cameraを入れる。Playerの目の位置として使う")]
        private Transform _playerEyes;
        [SerializeField] private Lighter _lighter;

        [Header("視覚")]
        [SerializeField, Min(0f), Tooltip("火が消えている時に見える距離（m）")]
        private float _sightDistanceInDark = 4f;
        [SerializeField, Min(0f), Tooltip("火を消してしゃがんでいる時に見える距離（m）")]
        private float _sightDistanceOfCrouching = 2.5f;
        [SerializeField, Min(0f), Tooltip("火が点いている時に見える距離（m）")]
        private float _sightDistanceOfFlame = 12f;
        [SerializeField, Range(0f, 360f), Tooltip("見える範囲の角度。左右の合計")]
        private float _sightAngle = 110f;
        [SerializeField, Min(0f), Tooltip("Guestの目の高さ（m）")]
        private float _eyeHeight = 1.85f;
        [SerializeField, Tooltip("視線を遮る物のレイヤー")]
        private LayerMask _obstacles = 1;

        [Header("熱")]
        [SerializeField, Min(0f), Tooltip("壁越しでもライターの熱を感じる距離（m）")]
        private float _heatDistance = 4f;
        [SerializeField, Min(0f), Tooltip("火がなくても、体の熱で気づく距離（m）。壁越しには感じない")]
        private float _bodyHeatDistance = 2f;
        [SerializeField, Min(0f), Tooltip("暖炉に夢中でも気づく距離（m）。体の一番近い所から測る")]
        private float _touchDistance = 0.7f;

        [SerializeField, Min(0f), Tooltip("壁越しでも暖炉の熱を感じる距離（m）。囮に使えるよう、ライターより遠くする")]
        private float _fireplaceHeatDistance = 12f;

        private GuestSenses _senses;
        private GuestAnimation _animation;
        private PlayerMovement _player;

        /// <summary>Guestが今知っていること。</summary>
        public GuestMemory Memory { get; } = new GuestMemory();

        // Playerの真下の、床の上の場所
        private Vector3 PlayerFeet
        {
            get
            {
                Vector3 feet = _playerEyes.position;
                feet.y = _player.transform.position.y;
                return feet;
            }
        }

        private Vector3 Eyes => transform.position + Vector3.up * _eyeHeight;

        private void Awake()
        {
            _animation = GetComponent<GuestAnimation>();
            _player = _playerEyes.GetComponentInParent<PlayerMovement>();
            _senses = new GuestSenses(_sightDistanceInDark, _sightDistanceOfCrouching, _sightDistanceOfFlame, _sightAngle,
                _heatDistance, _bodyHeatDistance, _touchDistance);
        }

        private void Update()
        {
            // 安全圏にいるかで気の取られ方が変わるので、暖炉を先に調べる
            SenseFireplace();
            SenseEngine();
            _senses.Update(Observe(), Memory);
        }

        private void SenseFireplace()
        {
            Fireplace nearest = null;
            Memory.IsPlayerInSafeZone = false;

            foreach (Fireplace fireplace in Fireplace.All)
            {
                if (!fireplace.IsBurning) continue;
                if (fireplace.IsSafeAt(PlayerFeet)) Memory.IsPlayerInSafeZone = true;

                float distance = fireplace.DistanceTo(transform.position);
                if (distance > _fireplaceHeatDistance) continue;
                if (nearest == null || distance < nearest.DistanceTo(transform.position)) nearest = fireplace;
            }

            if (nearest == null) Memory.IsFireplaceBurning = false;
            else Memory.WriteFireplace(nearest.transform.position, nearest.transform.forward, nearest.SafeRadius);
        }

        // 動いているエンジンは、館のどこにいても分かるほど熱い。
        // 逃げる最後の機会なので、乗って出発するまで、暖炉にも気をそらされず追い続ける
        private void SenseEngine()
        {
            Memory.CalmDown();
            foreach (Snowcat snowcat in Snowcat.All)
            {
                if (!snowcat.IsRunning) continue;

                Memory.Obsess(snowcat.transform.position);
                Memory.IsFireplaceBurning = false;
            }
        }

        private PlayerObservation Observe()
        {
            Vector3 position = PlayerFeet;
            Vector3 toPlayer = position - transform.position;
            float height = toPlayer.y;
            toPlayer.y = 0f;

            Vector3 chest = _playerEyes.position + Vector3.down * ChestBelowEyes;
            bool isBlocked = IsBlocked(_playerEyes.position) && IsBlocked(chest);

            // 位置は、追う時に歩いて行く先になる。違う階の熱は、床と天井に遮られて伝わらない
            return new PlayerObservation(position, FloorDistance.Measure(toPlayer.magnitude, height),
                FloorDistance.Measure(DistanceFromBody(toPlayer), height), Vector3.Angle(transform.forward, toPlayer),
                isBlocked, _lighter.IsLit, _player.IsCrouching, Time.time);
        }

        // 這いつくばっている時は、体が後ろに長く伸びているので、足のそばを通っても近いとみなす
        private float DistanceFromBody(Vector3 toPlayer)
        {
            if (_animation.Current != GuestPose.WarmHands) return toPlayer.magnitude;

            float behind = Mathf.Clamp(-Vector3.Dot(toPlayer, transform.forward), 0f, LyingBodyLength);
            return (toPlayer + transform.forward * behind).magnitude;
        }

        private bool IsBlocked(Vector3 point)
        {
            if (!Physics.Linecast(Eyes, point, out RaycastHit hit, _obstacles, QueryTriggerInteraction.Ignore))
                return false;

            // Player自身に当たったなら、遮られていない
            return !_playerEyes.IsChildOf(hit.transform);
        }

        // コンポーネントを付けた時に、シーンから相手を探して入れる（エディタだけで呼ばれる）
        private void Reset()
        {
            if (Camera.main != null) _playerEyes = Camera.main.transform;
            _lighter = FindObjectOfType<Lighter>();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.4f, 0.1f);
            Gizmos.DrawWireSphere(transform.position, _heatDistance);
            Gizmos.DrawWireSphere(transform.position, _bodyHeatDistance);

            DrawSight(_sightDistanceInDark, Color.cyan);
            DrawSight(_sightDistanceOfFlame, Color.yellow);

            if (!Memory.HasLastKnownPosition) return;
            Gizmos.color = Memory.KnowsWherePlayerIs ? Color.red : Color.gray;
            Gizmos.DrawLine(Eyes, Memory.LastKnownPosition);
            Gizmos.DrawWireSphere(Memory.LastKnownPosition, 0.3f);
        }

        private void DrawSight(float distance, Color color)
        {
            const int Segments = 24;
            Gizmos.color = color;

            Vector3 previous = Eyes;
            for (int i = 0; i <= Segments; i++)
            {
                float angle = Mathf.Lerp(-_sightAngle / 2f, _sightAngle / 2f, i / (float)Segments);
                Vector3 point = Eyes + Quaternion.Euler(0f, angle, 0f) * transform.forward * distance;
                Gizmos.DrawLine(previous, point);
                previous = point;
            }
            Gizmos.DrawLine(previous, Eyes);
        }
    }
}
