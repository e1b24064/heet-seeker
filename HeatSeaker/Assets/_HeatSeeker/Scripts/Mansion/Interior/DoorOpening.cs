namespace HeatSeeker.Mansion
{
    /// <summary>壁に開ける、出入り口の穴の大きさ（m）。</summary>
    internal static class DoorOpening
    {
        public const float Width = 1.2f;
        /// <summary>扉の付く穴の高さ。</summary>
        public const float DoorHeight = 2.1f;
        private const float OpenHeight = 2.4f;

        public static float HeightOf(DoorKind kind) => kind == DoorKind.Open ? OpenHeight : DoorHeight;
    }
}
