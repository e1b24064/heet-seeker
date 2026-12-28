using System;
using System.Collections.Generic;
using HeatSeeker.Intro;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>エンディングの場面。並び順に流れる。</summary>
    internal enum EndingShot
    {
        /// <summary>運転席の中。窓を叩くGuestに追い立てられながら、エンジンをかけ直す。</summary>
        Door,
        /// <summary>空回りするキャタピラ。</summary>
        Launch,
        /// <summary>シャッターを突き破る。</summary>
        Burst,
        /// <summary>山道。後ろにGuestがつかまったまま、蛇行する。</summary>
        Cling,
        /// <summary>運転席の中。振り返ると、すぐ後ろの窓にGuestがいる。</summary>
        Cab,
        /// <summary>横滑りして、Guestを振り落とす。</summary>
        Slide,
        /// <summary>後ろの窓から、立ったままこちらを見つめるGuestを見る。</summary>
        LookBack
    }

    /// <summary>
    /// エンディングの、除雪車とカメラとGuestの動き。時刻を渡すと、その時の場所と向きを返す。
    /// ガレージの3つの場面は館の玄関の前、山道の4つは道の始まりを原点にする。運転席の中のカメラだけは、除雪車から測る。
    /// </summary>
    internal static class EndingShots
    {
        /// <summary>場所と、向き（オイラー角）。</summary>
        public readonly struct Pose
        {
            public readonly Vector3 Position;
            public readonly Vector3 Angles;

            public Pose(Vector3 position, Vector3 angles)
            {
                Position = position;
                Angles = angles;
            }
        }

        public const int Count = (int)EndingShot.LookBack + 1;

        // 場面ごとの秒数と画角
        private static readonly float[] Lengths = { 8f, 2.4f, 2.55f, 3.2f, 3.9f, 4f, 9f };
        private static readonly float[] Views = { 64f, 50f, 60f, 52f, 64f, 56f, 40f };

        /// <summary>ガレージの入口。館の玄関の真ん中から測る。</summary>
        public static readonly Vector3 Garage = new Vector3(-12.5f, 0f, EndingGarageModel.Depth);

        /// <summary>Doorで、エンジンが止まる時刻。</summary>
        public const float Stall = 0.55f;
        /// <summary>Doorで、1回目にかけようとする時刻。</summary>
        public const float Crank = 2.4f;
        /// <summary>Doorで、2回目にかけ始める時刻。</summary>
        public const float Restart = 4.6f;
        /// <summary>Doorで、エンジンがかかる時刻。</summary>
        public const float Ignition = Restart + 1.4f;
        /// <summary>Launchで、走り出す時刻。</summary>
        public const float Go = 1.1f;
        /// <summary>Burstで、シャッターを破る時刻。</summary>
        public const float Break = 0.9f;
        /// <summary>Slideで、Guestが振り落とされる時刻。</summary>
        public const float Fall = 1.15f;
        /// <summary>Slideで、Guestが雪に落ちる時刻。</summary>
        public const float Landing = Fall + 0.72f;

        /// <summary>Guestが窓を叩く時刻。場面が始まってからの秒数。初めはまばらで、だんだん激しくなる。</summary>
        public static readonly float[] DoorBangs =
        {
            0.95f, 1.3f, 1.55f, 2.1f, 2.3f, 2.75f, 3.05f, 3.3f, 3.65f, 3.8f, 4.05f, 4.25f, 4.6f, 4.8f, 5.1f, 5.25f, 5.5f, 5.7f, 5.95f, 6.15f, 6.35f, 6.65f, 6.85f, 7.1f, 7.3f, 7.6f,
        };
        public static readonly float[] ClingBangs = { 0.4f, 0.85f, 1.5f, 1.8f, 2.4f, 2.75f };
        public static readonly float[] CabBangs = { 0.35f, 0.8f, 1.1f, 1.75f, 1.95f, 2.2f, 2.45f, 2.65f, 3.2f, 3.5f };

        /// <summary>破片の数。上の2段は、入口に残る。</summary>
        public const int PieceCount = 7 * PieceColumns;
        private const int PieceColumns = 3;

        private const float ParkedZ = -4f;
        // 排土板の先が、シャッターに触れる場所
        private const float TouchZ = -2.4f;
        private const float RamSpeed = 3.8f;
        private const float RoadSpeed = 9f;
        private const float ClingStart = 12f;
        private const float CabStart = 46f;
        private const float SlideStart = 73f;
        private const float SlideCamera = 90.5f;
        // Guestが前へ投げ出される速さ
        private const float ThrowSpeed = 4.4f;
        // 振り落としたGuestの、少し先から走り去る
        private const float LookBackStart = 94.5f;
        private const float LookBackSpeed = 2.3f;
        private const float SwerveSpeed = 2.7f;

        private static readonly Walk Road = new Walk(EndingRoadModel.PointAt, 1.99f);

        // 横滑りの場面。時刻、道の真ん中からのずれ（右が+）、車体の向き、車体の傾き
        private static readonly float[,] SlideKeys =
        {
            { 0f, -0.9f, 6f, -1f }, { 0.35f, -0.2f, 24f, -3f }, { 0.75f, 1f, -14f, 3f }, { 1.15f, 0.9f, -52f, 6f },
            { 1.6f, -0.5f, -30f, 2f }, { 2f, -1.6f, 24f, -5f }, { 2.4f, -1.5f, 9f, -1f }, { 2.9f, -1.2f, -4f, 1f }, { 3.5f, -1f, 0f, 0f },
        };

        // 扉の場面の目線。時刻、横を向く角度、下を向く角度、体が窓から離れる長さ
        private static readonly float[,] DoorKeys =
        {
            { 0f, -58f, 12f, 0f }, { 0.55f, -56f, 9f, 0f }, { 0.75f, -10f, 22f, 0f }, { 0.93f, -30f, 10f, 0f }, { 1.08f, -72f, -1f, 0.17f }, { 2f, -66f, 1f, 0.2f },
            { 2.22f, 2f, 23f, 0.08f }, { 3.35f, 4f, 21f, 0.06f }, { 3.55f, 0f, 13f, 0.05f }, { 3.78f, -64f, 1f, 0.14f }, { 4.3f, -67f, 0f, 0.2f },
            { 4.52f, 2f, 23f, 0.08f }, { 5.9f, 3f, 20f, 0.05f }, { 6.15f, 0f, 12f, 0.04f }, { 6.75f, -34f, 7f, 0.1f }, { 7f, 0f, 14f, 0.05f }, { 8f, 0f, 12f, 0.03f },
        };

        // 山道の運転席の目線。後ろの窓を振り返り、慌てて前へ戻る
        private static readonly float[,] CabKeys =
        {
            { 0f, 0f, 11f, 0f }, { 1.05f, -5f, 11f, 0f }, { 1.2f, 20f, 9f, 0f }, { 1.6f, 178f, 1f, 0f }, { 2.55f, 183f, 0f, 0f }, { 2.95f, 8f, 9f, 0f }, { 3.15f, 0f, 13f, 0f }, { 3.9f, 0f, 10f, 0f },
        };

        public static float LengthOf(EndingShot shot) => Lengths[(int)shot];

        public static float ViewOf(EndingShot shot) => Views[(int)shot];

        /// <summary>運転席の中から見る場面か。</summary>
        public static bool IsInCab(EndingShot shot) => shot == EndingShot.Door || shot == EndingShot.Cab || shot == EndingShot.LookBack;

        /// <summary>山道の場面か。falseなら、館の前。</summary>
        public static bool IsOnRoad(EndingShot shot) => shot >= EndingShot.Cling;

        public static Pose Snowcat(EndingShot shot, float time)
        {
            switch (shot)
            {
                case EndingShot.Door: return new Pose(Garage + new Vector3(0f, 0f, ParkedZ), Vector3.zero);
                case EndingShot.Launch:
                    float push = Mathf.Max(0f, time - Go);
                    return new Pose(Garage + new Vector3(0f, 0f, ParkedZ + 0.6f * push * push), Vector3.zero);
                case EndingShot.Burst:
                    return new Pose(Garage + new Vector3(0f, 0f, TouchZ + RamSpeed * (time - Break)), new Vector3(time < Break ? 0f : -2f * Hump((time - Break) / 0.7f), 0f, 0f));
                case EndingShot.Cling: return Swerve(ClingStart, RoadSpeed, time, time, 1f);
                case EndingShot.Cab: return Swerve(CabStart, RoadSpeed, time, time + Lengths[(int)EndingShot.Cling], 1f);
                case EndingShot.Slide: return Slide(time);
                default: return Swerve(LookBackStart, LookBackSpeed, time, time, 0.15f);
            }
        }

        public static Pose Camera(EndingShot shot, float time)
        {
            switch (shot)
            {
                case EndingShot.Door: return InCab(DoorKeys, time, 0.5f + 0.5f * Mathf.Clamp(time - 0.9f, 0f, 1f));
                case EndingShot.Launch:
                    return Shaken(Look(Garage + new Vector3(1.6f, 0.3f, -3.75f + 0.04f * time), Garage + new Vector3(1.14f, 0.52f, -1.6f)), time, 0.5f);
                case EndingShot.Burst: return Look(Garage + new Vector3(0.4f, 0.4f, 6.4f), Garage + new Vector3(0f, 1.36f, 0f));
                case EndingShot.Cling: return Follow(time);
                case EndingShot.Cab: return InCab(CabKeys, time, 1.2f);
                case EndingShot.Slide: return WatchSlide(time);
                // 振り返って、遠ざかるGuestを見る
                default: return Shaken(LookBack(time), time, 0.4f);
            }
        }

        /// <summary>地面にいる時のGuest。</summary>
        public static Pose Guest(EndingShot shot, float time)
        {
            // 最後の場面では、振り落とされて起き上がった所から動かない
            return Thrown(shot == EndingShot.Slide ? time : Lengths[(int)EndingShot.Slide]);
        }

        /// <summary>ハンドルを切る角度。</summary>
        public static float Steering(EndingShot shot, float time)
        {
            switch (shot)
            {
                case EndingShot.Door: return time > Crank ? 4f * Mathf.Sin(time * 23f) : 0f;
                case EndingShot.LookBack: return 0f;
                default:
                    float phase = time + (shot == EndingShot.Cab ? Lengths[(int)EndingShot.Cling] : 0f);
                    return -58f * Mathf.Sin(phase * SwerveSpeed + 0.9f) - 18f * Mathf.Sin(phase * 5.7f);
            }
        }

        // 蛇行する。車体は、進む向きよりも余分に振られて、横滑りして見える
        /// <param name="phase">蛇行の進み具合。続きの場面では、前の場面の秒数を足しておく</param>
        private static Pose Swerve(float start, float speed, float time, float phase, float strength)
        {
            Pose road = Road.PoseAt(start + speed * time);
            float aside = SwerveAt(phase) * strength;
            float drift = Mathf.Atan2((SwerveAt(phase + 0.05f) - SwerveAt(phase - 0.05f)) * 10f * strength, speed) * Mathf.Rad2Deg;
            float yaw = road.Angles.y + drift + 13f * strength * Mathf.Sin(phase * SwerveSpeed + 0.9f);
            return new Pose(road.Position + RightOf(road.Angles.y) * aside, new Vector3(road.Angles.x, yaw, 3f * strength * Mathf.Sin(phase * SwerveSpeed + 0.4f)));
        }

        private static float SwerveAt(float phase) => 1.25f * Mathf.Sin(phase * SwerveSpeed) + 0.35f * Mathf.Sin(phase * 5.7f + 1f);

        private static Pose Slide(float time)
        {
            Pose road = Road.PoseAt(SlideDistance(time));
            return new Pose(road.Position + RightOf(road.Angles.y) * Keyed(SlideKeys, time, 1), new Vector3(road.Angles.x, road.Angles.y + Keyed(SlideKeys, time, 2), Keyed(SlideKeys, time, 3)));
        }

        // 横滑りしている間だけ遅くなり、立て直すと一気に走り去る
        private static float SlideDistance(float time) => SlideStart + 9.2f * time - 1.6f * Mathf.SmoothStep(0f, 1f, (time - 0.6f) / 0.9f) + 2.2f * Mathf.Max(0f, time - 1.7f) * Mathf.Max(0f, time - 1.7f);

        // 投げ出されて雪に落ち、カメラの前で起き上がると、そのまま立ち尽くす
        private static Pose Thrown(float time)
        {
            Pose cab = Slide(Mathf.Min(time, Fall));
            Vector3 along = Road.PoseAt(SlideDistance(Fall)).Position, next = Road.PoseAt(SlideDistance(Fall) + 1f).Position;
            Vector3 forward = (next - along).normalized;
            float yaw = Road.PoseAt(SlideDistance(Fall)).Angles.y;
            float nose = cab.Angles.y * Mathf.Deg2Rad;
            Vector3 start = cab.Position - new Vector3(Mathf.Sin(nose), 0f, Mathf.Cos(nose)) * 1.7f;
            // まだ、つかまっている
            if (time < Fall) return new Pose(start, new Vector3(0f, cab.Angles.y, 0f));

            float air = Mathf.Clamp(time - Fall, 0f, Landing - Fall);
            float slip = Mathf.Clamp(time - Landing, 0f, 0.5f);
            Vector3 flat = forward * ThrowSpeed + RightOf(yaw) * 0.9f;
            Vector3 place = start + flat * (air + slip * (1f - slip));
            float height = Mathf.Max(0f, 0.25f + 3.2f * air - 4.9f * air * air);
            float rise = Mathf.SmoothStep(0f, 1f, (time - Landing - 0.55f) / 0.55f);
            Vector3 ground = Road.PoseAt(SlideDistance(Fall) + ThrowSpeed * (air + slip * (1f - slip))).Position;
            place = new Vector3(place.x, ground.y + height + 0.12f * (1f - rise), place.z);
            // 前へ倒れて、頭をカメラの方へ向ける
            float flight = air / (Landing - Fall);
            float fallen = Mathf.SmoothStep(0f, 1f, flight) * (1f - rise);
            return new Pose(place, new Vector3(86f * fallen, Mathf.Lerp(cab.Angles.y, yaw, flight) + 160f * (1f - flight) * Hump(flight), 0f));
        }

        // 真後ろの低い所から、必死に追いかけて撮っているように揺らす
        private static Pose Follow(float time)
        {
            Pose cat = Snowcat(EndingShot.Cling, time), behind = Road.PoseAt(ClingStart + RoadSpeed * time - 5.1f + 0.3f * Mathf.Sin(time * 2.1f));
            Vector3 from = behind.Position + RightOf(behind.Angles.y) * (0.7f + 0.5f * Mathf.Sin(time * 1.9f + 2f)) + Vector3.up * (1.75f + 0.2f * Mathf.Sin(time * 3.1f));
            return Shaken(Look(from, cat.Position + Vector3.up * 1.25f), time, 1.5f);
        }

        // 道ばたの低い所で待ち受けて、滑ってくる除雪車を見送り、残されたGuestを見る
        private static Pose WatchSlide(float time)
        {
            Pose place = Road.PoseAt(SlideCamera);
            Vector3 from = place.Position + RightOf(place.Angles.y) * 1.5f + Vector3.up * 0.6f;
            Vector3 cat = Slide(Mathf.Min(time, 1.75f)).Position + Vector3.up * 1.1f, guest = Thrown(time).Position + Vector3.up * 0.55f;
            float toGuest = Mathf.SmoothStep(0f, 1f, (time - Fall - 0.25f) / 0.6f);
            float near = Mathf.Clamp(1f - Mathf.Abs(time - 2.1f) / 0.9f, 0f, 1f);
            return Shaken(Look(from, Vector3.Lerp(cat, guest, toGuest)), time, 0.5f + 2.2f * near);
        }

        // 後ろの窓の真ん中に、いつもGuestが見えるようにする
        private static Pose LookBack(float time)
        {
            const float ToWindow = 0.7f, Room = 0.42f;
            Pose cab = Snowcat(EndingShot.LookBack, time);
            Vector3 away = Guest(EndingShot.LookBack, time).Position - cab.Position;
            float toGuest = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            float turn = Mathf.Repeat(toGuest - cab.Angles.y, 360f) - 180f;
            // 斜めに見る時は、その分だけ顔を横へずらす
            float aside = Mathf.Clamp(ToWindow * Mathf.Sin(turn * Mathf.Deg2Rad) / Mathf.Cos(turn * Mathf.Deg2Rad), -Room, Room);
            float down = Mathf.Atan2(1.63f - 1.2f - away.y, away.magnitude) * Mathf.Rad2Deg;
            // 除雪車の坂の傾きを打ち消す。後ろを向くので、逆になる
            return new Pose(new Vector3(aside, 1.63f, -0.42f), new Vector3(down + cab.Angles.x, 180f + turn, 0f));
        }

        private static Pose InCab(float[,] keys, float time, float shake) =>
            Shaken(new Pose(new Vector3(Keyed(keys, time, 3), 1.63f, -0.54f), new Vector3(Keyed(keys, time, 2), Keyed(keys, time, 1), 0f)), time, shake);

        // 手で持ったカメラのように揺らす
        /// <param name="strength">揺れの大きさ（度）の目安</param>
        private static Pose Shaken(Pose pose, float time, float strength)
        {
            float pitch = Mathf.Sin(time * 13.1f) * 0.5f + Mathf.Sin(time * 21.7f + 1f) * 0.35f + Mathf.Sin(time * 5.3f) * 0.6f;
            float yaw = Mathf.Sin(time * 11.3f + 2f) * 0.5f + Mathf.Sin(time * 18.9f) * 0.3f + Mathf.Sin(time * 4.1f + 1f) * 0.6f;
            float roll = Mathf.Sin(time * 7.7f + 4f) * 0.7f;
            return new Pose(pose.Position, pose.Angles + new Vector3(pitch, yaw, roll) * strength);
        }

        // 表の値を、なめらかにつなぐ。0列目が時刻
        private static float Keyed(float[,] keys, float time, int column)
        {
            int last = keys.GetLength(0) - 1;
            for (int i = 0; i < last; i++)
            {
                if (time > keys[i + 1, 0]) continue;
                return Mathf.SmoothStep(keys[i, column], keys[i + 1, column], (time - keys[i, 0]) / (keys[i + 1, 0] - keys[i, 0]));
            }
            return keys[last, column];
        }

        private static Vector3 RightOf(float yaw) => new Vector3(Mathf.Cos(yaw * Mathf.Deg2Rad), 0f, -Mathf.Sin(yaw * Mathf.Deg2Rad));

        /// <summary>飛び散る破片の動き。原点はガレージの入口。</summary>
        /// <param name="index">破片の番号。同じ番号なら、いつも同じように飛ぶ</param>
        /// <param name="time">破れてからの秒数</param>
        public static Pose Piece(int index, float time)
        {
            var random = new System.Random(500 + index);
            int row = index / PieceColumns;
            float x = index % PieceColumns - 1f;
            var speed = new Vector3(x * 1.6f + Next(random, -1.2f, 1.2f), Next(random, 0.6f, 3.4f) + row * 0.25f, Next(random, 4f, 7.5f));
            var spin = new Vector3(Next(random, -420f, 420f), Next(random, -420f, 420f), Next(random, -420f, 420f));
            var place = new Vector3(x, (row + 0.5f) * EndingGarageModel.DoorHeight / 9f, 0f);
            place += speed * time + Vector3.up * (-4.6f * time * time);
            return new Pose(new Vector3(place.x, Mathf.Max(place.y, 0.06f), place.z), spin * time);
        }

        private static float Next(System.Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

        // 0から1の間で、盛り上がって戻る
        private static float Hump(float ratio) => ratio <= 0f || ratio >= 1f ? 0f : Mathf.Sin(ratio * Mathf.PI);

        private static Pose Look(Vector3 from, Vector3 to) => new Pose(from, AnglesOf(to - from));

        private static Vector3 AnglesOf(Vector3 direction)
        {
            float flat = new Vector3(direction.x, 0f, direction.z).magnitude;
            return new Vector3(-Mathf.Atan2(direction.y, flat) * Mathf.Rad2Deg, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg, 0f);
        }

        /// <summary>曲がった道を、同じ速さで進むための物差し。</summary>
        private sealed class Walk
        {
            private const int Steps = 400;
            private readonly List<Vector3> _points = new List<Vector3>();
            private readonly List<float> _distances = new List<float>();

            public Walk(Func<float, Vector3> path, float end)
            {
                float distance = 0f;
                for (int i = 0; i <= Steps; i++)
                {
                    Vector3 point = path(end * i / Steps);
                    if (i > 0) distance += (point - _points[i - 1]).magnitude;
                    _points.Add(point);
                    _distances.Add(distance);
                }
            }

            /// <param name="distance">道の始まりからの距離（m）</param>
            public Pose PoseAt(float distance)
            {
                // 前と後ろの、キャタピラの端の高さから傾きを決める
                const float Reach = 1.3f;
                Vector3 back = PointAt(distance - Reach), front = PointAt(distance + Reach);
                return new Pose(PointAt(distance), AnglesOf(front - back));
            }

            private Vector3 PointAt(float distance)
            {
                int i = 1;
                while (i < Steps && _distances[i] < distance) i++;
                float ratio = (distance - _distances[i - 1]) / (_distances[i] - _distances[i - 1]);
                return Vector3.Lerp(_points[i - 1], _points[i], Mathf.Clamp(ratio, 0f, 1f));
            }
        }
    }
}
