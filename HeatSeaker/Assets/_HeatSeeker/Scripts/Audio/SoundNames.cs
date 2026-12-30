namespace HeatSeeker.Audio
{
    /// <summary>
    /// 音の名前。Audioフォルダのファイル名から、最後の番号を除いたものと同じ。
    /// 例：Door_Open_1.wav と Door_Open_2.wav は、どちらも Door_Open。
    /// </summary>
    public static class SoundNames
    {
        public const string MansionWind = "Amb_Mansion_Wind";
        public const string GarageBlizzard = "Amb_Garage_Blizzard";
        public const string WindowWind = "Amb_Window";
        public const string GarageShutter = "Amb_Garage_Shutter";
        public const string HouseCreak = "Amb_Creak";
        public const string DistantNoise = "Amb_Distant";

        public const string WalkOnWood = "Step_Wood_Walk";
        public const string RunOnWood = "Step_Wood_Run";
        public const string WalkOnSnow = "Step_Snow_Walk";
        public const string RunOnSnow = "Step_Snow_Run";
        public const string StepOnConcrete = "Step_Concrete";
        public const string Crouch = "Player_Crouch";
        public const string BreathAfterRun = "Player_Breath_Run";
        public const string ColdBreath = "Player_Breath_Cold";
        public const string Gasp = "Player_Gasp";
        public const string Moan = "Player_Moan";
        public const string Heartbeat = "Heartbeat";

        public const string LighterOn = "Lighter_On";
        public const string LighterOff = "Lighter_Off";
        public const string FireIgnite = "Fire_Ignite";
        public const string FireBurn = "Fire_Burn";
        public const string FireOut = "Fire_Out";

        public const string DoorOpen = "Door_Open";
        public const string DoorClose = "Door_Close";
        public const string DoorLocked = "Door_Locked";
        public const string DoorUnlock = "Door_Unlock";
        public const string IceMelt = "Ice_Melt";

        public const string Metal = "Item_Metal";
        /// <summary>薪を拾う、置く、暖炉にくべる。</summary>
        public const string Wood = "Item_Wood";
        public const string Can = "Item_Can";
        public const string Bottle = "Item_Bottle";
        public const string Rubber = "Item_Rubber";
        public const string SwapItem = "Item_Swap";
        public const string Drink = "Item_Drink";
        /// <summary>栓を抜いて、ブランデーを一気に飲む。</summary>
        public const string DrinkBrandy = "Item_Brandy";
        public const string NoteOpen = "Note_Open";
        public const string NoteClose = "Note_Close";

        public const string SnowcatInstall = "Snowcat_Install";
        public const string SnowcatStart = "Snowcat_Start";
        public const string SnowcatIdle = "Snowcat_Idle";
        /// <summary>暖機が終わり、乗れるようになった合図。</summary>
        public const string SnowcatReady = "Snowcat_Ready";
        public const string SnowcatDepart = "Snowcat_Depart";

        public const string GuestJaw = "Guest_Jaw";
        public const string GuestWander = "Guest_Wander";
        public const string GuestSearch = "Guest_Search";
        public const string GuestWarm = "Guest_Warm";
        public const string GuestSpot = "Guest_Spot";
        public const string GuestGrab = "Guest_Grab";

        public const string TensionRise = "Tension_Rise";
        public const string TensionHit = "Tension_Hit";
        public const string TensionLow = "Tension_Low";
        public const string TensionJaw = "Tension_Jaw";
        public const string TensionHigh = "Tension_High";
        public const string TensionDissonance = "Tension_Dissonance";

        public const string GrabLunge = "Grab_Lunge";
        public const string GrabScare = "Grab_Scare";
        public const string GrabStick = "Grab_Stick";
        public const string GrabSuction = "Grab_Suction";
        public const string GrabSwat = "Grab_Swat";
        public const string GrabRip = "Grab_Rip";
        public const string GrabGulp = "Grab_Gulp";
        /// <summary>視界が、端から凍っていく。</summary>
        public const string GrabFreeze = "Grab_Freeze";
        /// <summary>噛みつかれて、視界の氷が割れる。</summary>
        public const string GrabShatter = "Grab_Shatter";

        public const string CarInterior = "Intro_Car";
        /// <summary>車のドアを閉める音から始まり、そのまま走り去る。</summary>
        public const string CarLeave = "Intro_CarLeave";
        public const string OutsideBlizzard = "Amb_Outside_Blizzard";
        public const string FrontDoor = "Intro_FrontDoor";
        /// <summary>懐中電灯と、電気のスイッチ。</summary>
        public const string Switch = "Intro_Switch";
        public const string SmokeLight = "Intro_Smoke_Light";
        public const string SmokeExhale = "Intro_Smoke_Exhale";

        /// <summary>会話の文字が出ている間の音。話す人で高さが違う。</summary>
        public const string TalkBob = "Talk_Bob";
        public const string TalkDaniel = "Talk_Daniel";

        public const string MenuMove = "UI_Move";
        /// <summary>何かを決定した時の音。メニュー、会話を次へ進める時、GAME OVERの後で使う。</summary>
        public const string Submit = "UI_Submit";
        public const string HandMenu = "UI_Hand";
        public const string GameOver = "UI_GameOver";
        public const string TitleLoop = "Title_Loop";
        public const string EndingMusic = "Ending_Music";
        /// <summary>除雪車が、ガレージのシャッターを突き破る。</summary>
        public const string ShutterCrash = "Ending_Crash";
        /// <summary>除雪車の扉を、力まかせに閉める。</summary>
        public const string CabDoorSlam = "Ending_DoorSlam";
        /// <summary>Guestが、外から窓を叩く。</summary>
        public const string EndingBang = "Ending_Bang";
        public const string EngineStall = "Ending_Stall";
        /// <summary>エンジンをかけようとして、失敗する。</summary>
        public const string EngineCrank = "Ending_Crank";
        /// <summary>もう一度かけて、かかる。かかるのは、鳴り始めてから約1.4秒後。</summary>
        public const string EngineStart = "Ending_Start";
        public const string Skid = "Ending_Skid";
        /// <summary>Guestが、雪の上に落ちる。</summary>
        public const string GuestFall = "Ending_Fall";
    }
}
