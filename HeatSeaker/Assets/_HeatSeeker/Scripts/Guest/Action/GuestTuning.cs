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
        [Min(0f), Tooltip("捕まえられる距離（m）")] public float ReachDistance = 1f;

        [Header("暖炉")]
        [Min(0f), Tooltip("暖炉へ向かう速さ（m/秒）")] public float FireplaceWalkSpeed = 1.6f;
        [Min(0f), Tooltip("安全な範囲から、どれだけ外で屈むか（m）")] public float FireplaceMargin = 0.7f;
        [Min(0.1f), Tooltip("これだけ近づけるようになったら、立って近づき直す（m）")] public float FireplaceStep = 0.45f;
        [Min(0f), Tooltip("屈むのにかける秒数")] public float CrouchBlendSeconds = 0.9f;
        [Min(0f), Tooltip("屈んだ姿勢から立ち上がり、振り向いて走り出すまでの秒数")] public float RiseSeconds = 2f;
        [Min(1f), Tooltip("立ち上がりながら振り向く速さ（度/秒）")] public float RiseTurnSpeed = 80f;

        [Header("探す")]
        [Min(0.1f), Tooltip("最後の場所で見回す秒数")] public float SearchSeconds = 5f;
        [Range(0f, 180f), Tooltip("左右に見回す角度")] public float SearchAngle = 80f;
    }
}
