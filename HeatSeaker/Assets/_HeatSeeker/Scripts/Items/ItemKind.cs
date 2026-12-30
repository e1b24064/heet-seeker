namespace HeatSeeker.Items
{
    /// <summary>アイテムの種類。使った時に何が起きるかは、これで見分ける。</summary>
    // データには番号で保存されるので、並べ替えず、増やす時は最後に足す
    public enum ItemKind
    {
        Lighter,
        Firewood,
        Key,
        Battery,
        FrozenCan,
        WarmCan,
        GlowPlug,
        Antifreeze,
        DriveBelt,
        HandWarmer,
        Brandy,
    }
}
