using System;
using UnityEngine;

namespace HeatSeeker.Guest
{
    /// <summary>Guestの動きの強さを決める値。Play中に変えても反映される。</summary>
    [Serializable]
    public sealed class GuestTuning
    {
        [Header("彷徨う")]
        [Min(0f), Tooltip("歩く速さ（m/秒）")] public float WanderSpeed = 1.1f;
        [Min(0f), Tooltip("次の行き先までの、一番短い距離（m）")] public float WanderMinDistance = 4f;
        [Min(0f), Tooltip("次の行き先までの、一番長い距離（m）")] public float WanderMaxDistance = 14f;
        [Min(0f), Tooltip("着いた後に立ち止まる、一番短い秒数")] public float WanderMinWait = 2f;
        [Min(0f), Tooltip("着いた後に立ち止まる、一番長い秒数")] public float WanderMaxWait = 6f;

        [Header("追う（Playerは歩き2、走り4）")]
        [Min(0f), Tooltip("追う速さ（m/秒）。歩きより速く、走りより少し遅くする")] public float ChaseSpeed = 3.6f;
        [Min(0f), Tooltip("見つけてから走り出すまでの秒数。0にすると、すぐ走り出す")] public float RevealSeconds = 0.8f;
        [Min(0f), Tooltip("見つけてから、衝撃の音が鳴るまでの秒数。走り出すより前に鳴る")] public float ShockDelay = 0.15f;
        [Min(0f), Tooltip("捕まえられる距離（m）")] public float ReachDistance = 1f;

        [Header("除雪車の周りで追う（Playerは歩き2、走り4）")]
        [Min(0f), Tooltip("ゆっくり詰める速さ（m/秒）")] public float CircleSpeed = 2.4f;
        [Min(0f), Tooltip("急に速くなった時の速さ（m/秒）")] public float CircleRushSpeed = 4.6f;
        [Min(0f), Tooltip("速くなっている秒数")] public float CircleRushSeconds = 1f;
        [Min(0f), Tooltip("ゆっくり詰める、一番短い秒数")] public float CircleStalkMin = 2.5f;
        [Min(0f), Tooltip("ゆっくり詰める、一番長い秒数")] public float CircleStalkMax = 5f;
        [Range(0f, 1f), Tooltip("逆回りして待ち伏せる割合")] public float CircleFeintChance = 0.35f;

        [Header("捕まえる")]
        [Min(0.05f), Tooltip("顔が飛んでくる秒数")] public float LungeSeconds = 0.4f;
        [Min(0.1f), Tooltip("顔のドアップで、目を合わせている秒数")] public float StareSeconds = 1.5f;
        [Min(0.1f), Tooltip("体温がなくなった時に、飲み込まれるまでの秒数")] public float SwallowSeconds = 1.6f;
        [Min(0f), Tooltip("口を遠ざけている時に、吸われる速さ（%/秒）")] public float DrainPerSecondFar = 5f;
        [Min(0f), Tooltip("口がすぐ前にある時に、吸われる速さ（%/秒）")] public float DrainPerSecondNear = 11f;
        [Min(0.1f), Tooltip("手を止めてから、口がすぐ前に来るまでの秒数")] public float ApproachSeconds = 1.2f;
        [Min(0.1f), Tooltip("剥がれるまでに押し返し続ける、一番短い秒数")] public float StruggleSecondsMin = 2.5f;
        [Min(0.1f), Tooltip("剥がれるまでに押し返し続ける、一番長い秒数")] public float StruggleSecondsMax = 4.5f;
        [Min(0.05f), Tooltip("左クリックで1回払うと、押し返せる秒数。0.25なら、1秒に4回より速く押しても変わらない")] public float PushSeconds = 0.25f;
        [Min(0f), Tooltip("手を止めている間に、1秒で何秒ぶん押し戻されるか")] public float SlipRate = 0.4f;
        [Min(1f), Tooltip("捕まった時に、視点が顔の方へ向けられる速さ（度/秒）")] public float CaptiveTurnSpeed = 540f;

        [Header("怯む")]
        [Min(0f), Tooltip("剥がされてから動けない秒数")] public float StunSeconds = 5f;
        [Min(0f), Tooltip("剥がされた勢いで下がる距離（m）")] public float StaggerDistance = 1.2f;
        [Min(0.05f), Tooltip("下がるのにかける秒数")] public float StaggerSeconds = 0.35f;

        [Header("暖炉")]
        [Min(0f), Tooltip("暖炉へ向かう速さ（m/秒）")] public float FireplaceWalkSpeed = 1.6f;
        [Min(0f), Tooltip("安全な範囲から、どれだけ外で這いつくばるか（m）")] public float FireplaceMargin = 0.5f;
        [Min(0.05f), Tooltip("これだけ近づけるようになったら、這って近づく（m）")] public float CrawlStep = 0.2f;
        [Min(0.05f), Tooltip("這う速さ（m/秒）")] public float CrawlSpeed = 0.35f;
        [Min(0f), Tooltip("這いつくばった姿勢から立ち上がり、振り向いて走り出すまでの秒数")] public float RiseSeconds = 2f;
        [Min(1f), Tooltip("立ち上がりながら振り向く速さ（度/秒）")] public float RiseTurnSpeed = 80f;
        [Range(0.01f, 1f), Tooltip("立ち上がる時に顔が振り向く速さ。1で普段と同じ")] public float RiseLookScale = 0.15f;

        [Header("探す")]
        [Min(0.1f), Tooltip("最後の場所で見回す秒数")] public float SearchSeconds = 5f;
        [Range(0f, 180f), Tooltip("左右に見回す角度")] public float SearchAngle = 80f;
    }
}
