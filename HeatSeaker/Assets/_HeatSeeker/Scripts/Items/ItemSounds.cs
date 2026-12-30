using HeatSeeker.Audio;

namespace HeatSeeker.Items
{
    /// <summary>拾ったり置いたりした時の音を、アイテムの材質で決める。</summary>
    public static class ItemSounds
    {
        public static string Of(ItemKind kind)
        {
            switch (kind)
            {
                case ItemKind.Firewood: return SoundNames.Wood;
                case ItemKind.FrozenCan:
                case ItemKind.WarmCan: return SoundNames.Can;
                case ItemKind.Antifreeze:
                case ItemKind.Brandy: return SoundNames.Bottle;
                case ItemKind.DriveBelt: return SoundNames.Rubber;
                case ItemKind.HandWarmer: return SoundNames.NoteClose;
                default: return SoundNames.Metal;
            }
        }
    }
}
