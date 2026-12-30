namespace HeatSeeker.Core
{
    /// <summary>
    /// 画面に出す文章の名前。文章そのものはTextTableに書き、言語ごとに差し替える。
    /// </summary>
    public static class TextKeys
    {
        public const string PressFormat = "prompt.press";
        public const string HoldFormat = "prompt.hold";

        public const string ItemPrefix = "item.";
        /// <summary>アイテムの説明。名前の後ろに付く。</summary>
        public const string AboutSuffix = ".about";
        /// <summary>Guestに一度見つかった後の、ライターの説明。</summary>
        public const string LighterAboutHunted = "item.Lighter.about.hunted";

        public const string AddFirewood = "fireplace.addFirewood";
        public const string Fireplace = "fireplace.name";
        public const string NeedsFirewood = "fireplace.needsFirewood";
        public const string HeatItem = "fireplace.heat";
        public const string Drink = "can.drink";
        public const string UseWarmer = "warmer.use";
        public const string OpenDoor = "door.open";
        public const string CloseDoor = "door.close";
        public const string Locked = "door.locked";
        public const string Unlock = "door.unlock";
        public const string Unlocking = "door.unlocking";
        public const string BoardedUp = "door.boardedUp";
        public const string WontOpen = "door.wontOpen";
        public const string InstallPart = "snowcat.install";
        public const string NeedsParts = "snowcat.needsParts";
        public const string WarmingUp = "snowcat.warmingUp";
        public const string Board = "snowcat.board";
        /// <summary>足りない部品の名前を並べる時の、間の文字。</summary>
        public const string ListSeparator = "list.separator";
        public const string Escaped = "snowcat.escaped";
        public const string ClearTime = "ending.clearTime";
        public const string GameTitle = "flow.title";
        public const string IntroPlaceholder = "flow.intro";
        public const string SpeakerBob = "speaker.bob";
        public const string SpeakerDaniel = "speaker.daniel";
        public const string SkipHint = "flow.skip";
        /// <summary>導入のセリフ。後ろに、2桁の番号が付く。</summary>
        public const string IntroLinePrefix = "intro.line.";
        public const string GameOver = "flow.gameOver";
        public const string PressAnyKey = "flow.pressAnyKey";
        public const string PauseTitle = "pause.title";
        public const string Continue = "pause.continue";
        public const string Settings = "pause.settings";
        public const string ReturnToTitle = "pause.returnToTitle";
        public const string LoseProgress = "pause.loseProgress";
        public const string Cancel = "pause.cancel";
        public const string Volume = "settings.volume";
        public const string Sensitivity = "settings.sensitivity";
        public const string Brightness = "settings.brightness";
        public const string Language = "settings.language";
        /// <summary>今の言語の、その言語での呼び名。</summary>
        public const string LanguageName = "settings.languageName";
        public const string Back = "settings.back";
        public const string StartGame = "menu.start";
        public const string Notes = "menu.notes";
        public const string QuitGame = "menu.quit";
        public const string ReadNote = "note.read";
        public const string NoteHint = "note.hint";
        public const string EmptySlot = "inventory.empty";
        public const string SwitchItem = "inventory.switch";
        public const string CloseInventory = "inventory.close";
        public const string FeelsFine = "cold.fine";
        public const string FeelsCold = "cold.cold";
        public const string FeelsNumb = "cold.numb";
        public const string FeelsSleepy = "cold.sleepy";
        public const string FeelsNothing = "cold.nothing";
        public const string Flashlight = "entrance.flashlight";
        public const string LightSwitch = "entrance.lightSwitch";
        public const string MurmurFireplace = "murmur.fireplace";
        public const string MurmurFlashlight = "murmur.flashlight";
        public const string MurmurLightSwitch = "murmur.lightSwitch";
        public const string MurmurSnowcat = "murmur.snowcat";
        public const string Frozen = "ice.frozen";
        public const string Melt = "ice.melt";
    }
}
