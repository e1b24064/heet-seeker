using HeatSeeker.Audio;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>エンディングの場面1つ分の音を、Timelineに並べる。</summary>
    internal sealed class EndingSounds
    {
        // 1回だけ鳴らす音の、帯の長さ。音は最後まで鳴る
        private const float OnceSeconds = 0.4f;

        private readonly EndingTimeline _timeline;
        private readonly Transform _camera;
        private readonly EndingShot _shot;

        public EndingSounds(EndingTimeline timeline, Transform camera, EndingShot shot)
        {
            _timeline = timeline;
            _camera = camera;
            _shot = shot;
        }

        public void Add()
        {
            float length = EndingShots.LengthOf(_shot);
            Loop(_shot < EndingShot.Burst ? SoundNames.GarageBlizzard : SoundNames.OutsideBlizzard, 0f, length, EndingShots.IsInCab(_shot) ? 0.55f : 0.8f, 1f);
            switch (_shot)
            {
                case EndingShot.Door:
                    Play(SoundNames.CabDoorSlam, 0.02f);
                    Loop(SoundNames.SnowcatIdle, 0f, EndingShots.Stall, 0.8f, 1f);
                    Play(SoundNames.EngineStall, EndingShots.Stall);
                    Loop(SoundNames.TensionJaw, 0.85f, length, 1f, 1f);
                    Play(SoundNames.Gasp, 1.02f);
                    Play(SoundNames.EngineCrank, EndingShots.Crank);
                    Play(SoundNames.Moan, 3.7f, 0.8f);
                    Play(SoundNames.EngineStart, EndingShots.Restart);
                    Loop(SoundNames.SnowcatIdle, EndingShots.Ignition + 0.4f, length, 0.9f, 1.15f);
                    Play(SoundNames.SnowcatReady, EndingShots.Ignition + 0.75f);
                    break;
                case EndingShot.Launch:
                    Loop(SoundNames.SnowcatIdle, 0f, length, 0.9f, 1.4f);
                    Loop(SoundNames.TensionJaw, 0f, length, 0.5f, 1f);
                    Play(SoundNames.SnowcatDepart, 0.05f);
                    Play(SoundNames.Skid, 0.1f, 0.6f);
                    break;
                case EndingShot.Burst:
                    Loop(SoundNames.SnowcatIdle, 0f, length, 0.9f, 1.4f);
                    Play(SoundNames.ShutterCrash, EndingShots.Break);
                    break;
                case EndingShot.Cling:
                    Loop(SoundNames.SnowcatIdle, 0f, length, 0.9f, 1.4f);
                    Loop(SoundNames.TensionJaw, 0f, length, 0.8f, 1f);
                    Play(SoundNames.Skid, 0.15f, 0.9f);
                    Play(SoundNames.Skid, 1.4f, 0.9f);
                    Play(SoundNames.Skid, 2.55f, 0.9f);
                    break;
                case EndingShot.Cab:
                    Loop(SoundNames.SnowcatIdle, 0f, length, 0.8f, 1.35f);
                    Loop(SoundNames.TensionJaw, 0f, length, 1f, 1f);
                    Play(SoundNames.Skid, 0.45f, 0.6f);
                    Play(SoundNames.Gasp, 1.62f);
                    Play(SoundNames.Skid, 2.8f, 0.8f);
                    break;
                case EndingShot.Slide:
                    Loop(SoundNames.SnowcatIdle, 0f, length, 0.9f, 1.3f);
                    Loop(SoundNames.TensionJaw, 0f, length, 0.7f, 1f);
                    Play(SoundNames.Skid, 0.3f);
                    Play(SoundNames.Skid, 1.45f);
                    Play(SoundNames.GuestFall, EndingShots.Landing);
                    break;
                case EndingShot.LookBack:
                    Loop(SoundNames.SnowcatIdle, 0f, length, 0.5f, 1.2f);
                    // 遠ざかっても、歯の鳴る音だけは耳に残る
                    Loop(SoundNames.TensionJaw, 0f, length, 0.6f, 1f);
                    Play(SoundNames.BreathAfterRun, 0.3f, 0.8f);
                    break;
            }
        }

        /// <param name="time">場面が始まってからの秒数</param>
        private void Play(string sound, float time, float level = 1f) => _timeline.AddSound(_camera, _shot, sound, time, OnceSeconds, level);

        /// <param name="pitch">高さの倍率</param>
        private void Loop(string sound, float from, float to, float level, float pitch) => _timeline.AddSound(_camera, _shot, sound, from, to - from, level, pitch);
    }
}
