using System;
using HeatSeeker.Ending;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// エンディングの場面を並べた、Timelineを作る。動きは1本の帯に場面の順に並べ、
    /// 場面、音、仕掛けの出し入れは、1つずつ別の帯にする。
    /// </summary>
    internal sealed class EndingTimeline
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Ending/";
        private const string TimelinePath = ArtFolder + "Ending.playable";
        private const float KeyStep = 0.05f;

        private readonly PlayableDirector _director;
        private readonly TimelineAsset _timeline;
        private readonly AnimationTrack _motion;
        private readonly GroupTrack _sounds;

        /// <param name="stage">場面の全部の親。動きの帯は、ここから名前をたどって動かす</param>
        public EndingTimeline(GameObject stage)
        {
            AssetDatabase.DeleteAsset(TimelinePath);
            _timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(_timeline, TimelinePath);

            var animator = stage.AddComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            _director = stage.AddComponent<PlayableDirector>();
            _director.playableAsset = _timeline;
            _director.playOnAwake = false;
            _director.extrapolationMode = DirectorWrapMode.Hold;
            _motion = _timeline.CreateTrack<AnimationTrack>(null, "Motion");
            _director.SetGenericBinding(_motion, animator);
            _sounds = _timeline.CreateTrack<GroupTrack>(null, "Sounds");
        }

        public PlayableDirector Director => _director;

        /// <summary>その場面が始まる時刻。</summary>
        public static float StartOf(EndingShot shot)
        {
            float start = 0f;
            for (EndingShot before = 0; before < shot; before++) start += EndingShots.LengthOf(before);
            return start;
        }

        /// <summary>場面1つ分の、除雪車、カメラ、破片、Guestの動きを並べる。</summary>
        public void AddMotion(EndingShot shot, string shotPath, string cameraPath)
        {
            float length = EndingShots.LengthOf(shot);
            AnimationClip clip = LoadOrCreateClip($"Shot{(int)shot + 1}");
            Move(clip, shotPath + "/Snowcat", length, time => EndingShots.Snowcat(shot, time));
            Move(clip, cameraPath, length, time => EndingShots.Camera(shot, time));
            if (shot == EndingShot.Burst)
            {
                for (int i = 0; i < EndingShots.PieceCount; i++)
                {
                    int index = i;
                    Move(clip, $"{shotPath}/Pieces/Piece{index}", length, time => EndingShots.Piece(index, Mathf.Max(0f, time - EndingShots.Break)));
                }
            }
            if (shot == EndingShot.Slide || shot == EndingShot.LookBack) Move(clip, shotPath + "/Guest", length, time => EndingShots.Guest(shot, time));
            string snowcat = shotPath + "/Snowcat";
            Move(clip, snowcat + "/Body/SteeringWheel", length, time =>
                new EndingShots.Pose(SnowcatModel.SteeringPoint, new Vector3(SnowcatMenu.SteeringTilt, 0f, EndingShots.Steering(shot, time))));
            Change(clip, snowcat, "_light", LightOf(shot));
            Change(clip, snowcat, "_shake", ShakeOf(shot));
            Change(clip, snowcat, "_slip", SlipOf(shot));
            EditorUtility.SetDirty(clip);

            TimelineClip placed = _motion.CreateClip(clip);
            placed.displayName = clip.name;
            placed.start = StartOf(shot);
            placed.duration = length;
        }

        /// <summary>決まった時間だけ、物を出す。</summary>
        public void Show(GameObject target, string name, float start, float length) => Show(target, name, start, length, null);

        /// <summary>音を鳴らす物を、カメラに付ける。</summary>
        /// <param name="time">場面が始まってからの秒数</param>
        /// <param name="length">鳴らす長さ。くり返さない音は、短くても最後まで鳴る</param>
        /// <param name="pitch">0なら、くり返さずに1回だけ鳴らす</param>
        public void AddSound(Transform camera, EndingShot shot, string sound, float time, float length, float level, float pitch = 0f)
        {
            GameObject target = IntroSceneMenu.AddChild(camera, sound, Vector3.zero).gameObject;
            var values = new SerializedObject(target.AddComponent<SoundCue>());
            values.FindProperty("_sound").stringValue = sound;
            values.FindProperty("_level").floatValue = level;
            values.FindProperty("_isLoop").boolValue = pitch > 0f;
            values.FindProperty("_pitch").floatValue = pitch > 0f ? pitch : 1f;
            values.ApplyModifiedPropertiesWithoutUndo();
            Show(target, $"{(int)shot + 1} {sound} {time:0.0}", StartOf(shot) + time, length, _sounds);
        }

        public void Save()
        {
            EditorUtility.SetDirty(_timeline);
            AssetDatabase.SaveAssets();
        }

        private void Show(GameObject target, string name, float start, float length, TrackAsset group)
        {
            var track = _timeline.CreateTrack<ActivationTrack>(group, name);
            track.postPlaybackState = ActivationTrack.PostPlaybackState.Inactive;
            TimelineClip clip = track.CreateDefaultClip();
            clip.displayName = name;
            clip.start = start;
            clip.duration = length;
            _director.SetGenericBinding(track, target);
            target.SetActive(false);
        }

        // Doorでは、エンジンと一緒に消え、かけ直そうとするたびに弱くまたたいてから点く
        private static Vector2[] LightOf(EndingShot shot)
        {
            const float Stall = EndingShots.Stall, Crank = EndingShots.Crank, Restart = EndingShots.Restart, On = EndingShots.Ignition;
            if (shot != EndingShot.Door) return new[] { new Vector2(0f, 1f) };
            return new[]
            {
                new Vector2(0f, 1f), new Vector2(Stall, 1f), new Vector2(Stall + 0.1f, 0.3f), new Vector2(Stall + 0.18f, 0.7f), new Vector2(Stall + 0.4f, 0f),
                new Vector2(Crank, 0f), new Vector2(Crank + 0.15f, 0.22f), new Vector2(Crank + 0.4f, 0.05f), new Vector2(Crank + 0.6f, 0.2f), new Vector2(Crank + 1.1f, 0f),
                new Vector2(Restart, 0f), new Vector2(Restart + 0.15f, 0.22f), new Vector2(Restart + 0.5f, 0.05f), new Vector2(Restart + 0.9f, 0.25f), new Vector2(On, 0.1f),
                new Vector2(On + 0.05f, 1f), new Vector2(On + 0.14f, 0.3f), new Vector2(On + 0.3f, 1f),
            };
        }

        private static Vector2[] ShakeOf(EndingShot shot)
        {
            const float Stall = EndingShots.Stall, Crank = EndingShots.Crank, Restart = EndingShots.Restart, On = EndingShots.Ignition;
            const float Go = EndingShots.Go, Break = EndingShots.Break;
            switch (shot)
            {
                case EndingShot.Door:
                    return new[]
                    {
                        new Vector2(0f, 5f), new Vector2(0.15f, 0.6f), new Vector2(Stall, 2.5f), new Vector2(Stall + 0.4f, 0.1f),
                        new Vector2(Crank, 0.1f), new Vector2(Crank + 0.05f, 1.6f), new Vector2(Crank + 1.1f, 1.6f), new Vector2(Crank + 1.2f, 0.1f),
                        new Vector2(Restart, 0.1f), new Vector2(Restart + 0.05f, 1.6f), new Vector2(On, 2.8f), new Vector2(On + 0.5f, 1.3f), new Vector2(EndingShots.LengthOf(shot), 2.2f),
                    };
                case EndingShot.Launch: return new[] { new Vector2(0f, 1.8f), new Vector2(Go, 2.6f), new Vector2(EndingShots.LengthOf(shot), 1.8f) };
                case EndingShot.Burst: return new[] { new Vector2(0f, 1.2f), new Vector2(Break, 1.2f), new Vector2(Break + 0.04f, 7f), new Vector2(Break + 0.5f, 1.6f) };
                case EndingShot.LookBack: return new[] { new Vector2(0f, 1.9f) };
                default: return new[] { new Vector2(0f, 3.2f) };
            }
        }

        // 走り出す前は床の上で、山道では横滑りしながら、キャタピラが空回りする
        private static Vector2[] SlipOf(EndingShot shot)
        {
            const float Go = EndingShots.Go;
            switch (shot)
            {
                case EndingShot.Launch: return new[] { new Vector2(0f, 3f), new Vector2(0.3f, 8f), new Vector2(Go, 9f), new Vector2(Go + 0.7f, 1f) };
                case EndingShot.Cling:
                case EndingShot.Slide: return new[] { new Vector2(0f, 3f) };
                default: return new[] { new Vector2(0f, 0f) };
            }
        }

        private static void Change(AnimationClip clip, string path, string field, Vector2[] points)
        {
            var keys = new Keyframe[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                // 点と点を、まっすぐにつなぐ
                float before = i > 0 ? SlopeOf(points[i - 1], points[i]) : 0f;
                float after = i + 1 < points.Length ? SlopeOf(points[i], points[i + 1]) : 0f;
                keys[i] = new Keyframe(points[i].x, points[i].y, before, after);
            }
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(EndingSnowcat), field), new AnimationCurve(keys));
        }

        private static float SlopeOf(Vector2 from, Vector2 to) => (to.y - from.y) / (to.x - from.x);

        private static void Move(AnimationClip clip, string path, float length, Func<float, EndingShots.Pose> motion)
        {
            int count = Mathf.CeilToInt(length / KeyStep) + 1;
            var times = new float[count];
            var values = new float[6][];
            for (int axis = 0; axis < values.Length; axis++) values[axis] = new float[count];
            for (int i = 0; i < count; i++)
            {
                times[i] = Mathf.Min(i * KeyStep, length);
                EndingShots.Pose pose = motion(times[i]);
                values[0][i] = pose.Position.x;
                values[1][i] = pose.Position.y;
                values[2][i] = pose.Position.z;
                values[3][i] = Continue(values[3], i, pose.Angles.x);
                values[4][i] = Continue(values[4], i, pose.Angles.y);
                values[5][i] = Continue(values[5], i, pose.Angles.z);
            }

            string[] names = { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z", "localEulerAnglesRaw.x", "localEulerAnglesRaw.y", "localEulerAnglesRaw.z" };
            for (int axis = 0; axis < names.Length; axis++)
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), names[axis]), SmoothCurve(times, values[axis]));
        }

        // 359度から0度へ変わる所で、1回転しないようにする
        private static float Continue(float[] angles, int index, float angle)
        {
            if (index == 0) return angle;
            float before = angles[index - 1];
            return before + Mathf.Repeat(angle - before + 180f, 360f) - 180f;
        }

        private static AnimationCurve SmoothCurve(float[] times, float[] values)
        {
            var keys = new Keyframe[times.Length];
            for (int i = 0; i < times.Length; i++)
            {
                int back = Mathf.Max(i - 1, 0), next = Mathf.Min(i + 1, times.Length - 1);
                float slope = (values[next] - values[back]) / (times[next] - times[back]);
                keys[i] = new Keyframe(times[i], values[i], slope, slope);
            }
            return new AnimationCurve(keys);
        }

        private static AnimationClip LoadOrCreateClip(string name)
        {
            string path = $"{ArtFolder}{name}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }
            clip.ClearCurves();
            return clip;
        }
    }
}
