using System.Linq;
using HeatSeeker.Audio;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 一覧に初めて入れる時の、音の種類と大きさ。入れた後は一覧の方で変えるので、ここは見ない。
    /// </summary>
    internal static class SoundDefaults
    {
        // Guestのセリフは、番号ではなく言葉がファイル名の最後に付いている
        private static readonly string[] Lines =
        {
            SoundNames.GuestWander, SoundNames.GuestSearch, SoundNames.GuestWarm, SoundNames.GuestSpot, SoundNames.GuestGrab
        };

        /// <summary>ファイル名から、どの音の素材かを決める。</summary>
        public static string GroupOf(string fileName) =>
            Lines.FirstOrDefault(line => fileName.StartsWith(line + "_")) ?? Sound.NameOf(fileName);

        public static Sound Create(string name)
        {
            switch (name)
            {
                case SoundNames.MansionWind: return New(name, SoundKind.Environment, 0.4f);
                case SoundNames.GarageBlizzard: return New(name, SoundKind.Environment, 0.75f);
                case SoundNames.GarageShutter: return New(name, SoundKind.Environment, 0.5f, 0.05f);
                case SoundNames.HouseCreak: return New(name, SoundKind.Environment, 0.6f, 0.08f, 14f);
                case SoundNames.DistantNoise: return New(name, SoundKind.Environment, 0.9f, 0.06f, 22f);

                // 素材が1つだけなので、高さを大きめに変えて、同じ音の繰り返しに聞こえないようにする
                case SoundNames.WalkOnWood: return New(name, SoundKind.Action, 0.35f, 0.1f);
                case SoundNames.RunOnWood: return New(name, SoundKind.Action, 0.45f, 0.1f);
                case SoundNames.StepOnConcrete: return New(name, SoundKind.Action, 0.5f, 0.06f);
                case SoundNames.Crouch:
                case SoundNames.HandMenu:
                case SoundNames.SwapItem: return New(name, SoundKind.Action, 0.45f, 0.06f);
                case SoundNames.LighterOn:
                case SoundNames.LighterOff: return New(name, SoundKind.Action, 0.6f, 0.03f);
                case SoundNames.FireBurn: return New(name, SoundKind.Action, 0.75f, 0f, 12f);
                case SoundNames.FireOut: return New(name, SoundKind.Action, 0.9f, 0f, 16f);
                case SoundNames.SnowcatIdle:
                case SoundNames.SnowcatStart: return New(name, SoundKind.Action, 0.8f, 0f, 30f);
                case SoundNames.SnowcatReady: return New(name, SoundKind.Action, 1f, 0f, 45f);
                case SoundNames.SnowcatDepart: return New(name, SoundKind.Action, 1f);
                case SoundNames.Drink:
                case SoundNames.DrinkBrandy: return New(name, SoundKind.Body, 0.7f);
                case SoundNames.NoteOpen:
                case SoundNames.NoteClose: return New(name, SoundKind.Action, 0.7f, 0.04f);

                case SoundNames.BreathAfterRun: return New(name, SoundKind.Body, 0.5f);
                case SoundNames.ColdBreath: return New(name, SoundKind.Body, 0.6f, 0.04f);
                case SoundNames.Gasp: return New(name, SoundKind.Body, 1f, 0.03f);
                case SoundNames.Moan: return New(name, SoundKind.Body, 1f, 0.04f);
                case SoundNames.Heartbeat: return New(name, SoundKind.Body, 0.9f);

                case SoundNames.GuestJaw: return New(name, SoundKind.Guest, 1f, 0.08f, 16f);

                case SoundNames.TensionRise:
                case SoundNames.GrabLunge:
                case SoundNames.GrabStick:
                case SoundNames.GrabRip:
                case SoundNames.GrabSwat: return New(name, SoundKind.Tension, 0.8f);
                case SoundNames.GrabGulp: return New(name, SoundKind.Tension, 0.9f, 0.07f);
                // 飲み込む音を目立たせるため、今は鳴らさない
                case SoundNames.GrabSuction: return New(name, SoundKind.Tension, 0f);

                // 何度も続けて鳴るので、セリフを読む邪魔にならない大きさにする
                case SoundNames.TalkBob:
                case SoundNames.TalkDaniel: return New(name, SoundKind.Screen, 0.6f, 0.03f);

                case SoundNames.TitleLoop: return New(name, SoundKind.Environment, 0.7f);
                case SoundNames.EndingMusic: return New(name, SoundKind.Environment, 0.8f);
                case SoundNames.EndingBang: return New(name, SoundKind.Environment, 1f, 0.07f);
                case SoundNames.CabDoorSlam:
                case SoundNames.EngineStall:
                case SoundNames.EngineCrank:
                case SoundNames.EngineStart:
                case SoundNames.Skid:
                case SoundNames.GuestFall:
                case SoundNames.ShutterCrash: return New(name, SoundKind.Environment, 1f);
                default: return CreateByPrefix(name);
            }
        }

        private static Sound CreateByPrefix(string name)
        {
            if (Lines.Contains(name)) return New(name, SoundKind.Guest, 0.8f, 0f, 16f);
            if (name.StartsWith("Guest_")) return New(name, SoundKind.Guest, 0.8f, 0.05f, 16f);
            if (name.StartsWith("Tension_")) return New(name, SoundKind.Tension, 1f);
            if (name.StartsWith("Grab_")) return New(name, SoundKind.Tension, 1f);
            if (name.StartsWith("UI_")) return New(name, SoundKind.Screen, 0.7f);
            if (name.StartsWith("Amb_") || name.StartsWith("Intro_")) return New(name, SoundKind.Environment, 0.7f);
            return New(name, SoundKind.Action, 0.7f, 0.05f, 12f);
        }

        private static Sound New(string name, SoundKind kind, float volume, float pitchRange = 0f, float farDistance = 0f) =>
            new Sound(name, kind, volume, pitchRange, farDistance);
    }
}
