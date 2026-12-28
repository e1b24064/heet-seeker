using HeatSeeker.Audio;
using HeatSeeker.Items;
using HeatSeeker.Temperature;
using NUnit.Framework;

namespace HeatSeeker.Tests.Audio
{
    public sealed class SoundRuleTests
    {
        [Test]
        public void 番号だけが違うファイルは同じ音になる()
        {
            Assert.That(Sound.NameOf("Door_Open_2"), Is.EqualTo(SoundNames.DoorOpen));
            Assert.That(Sound.NameOf("Fire_Burn"), Is.EqualTo(SoundNames.FireBurn));
            Assert.That(Sound.NameOf("Heartbeat"), Is.EqualTo(SoundNames.Heartbeat));
        }

        [Test]
        public void 冷えるほど周りの音がこもる()
        {
            Assert.That(ColdSymptoms.At(60f, isInColdAir: false).Muffling, Is.EqualTo(0f));
            Assert.That(ColdSymptoms.At(10f, isInColdAir: false).Muffling, Is.GreaterThan(0.7f));

            Assert.That(SoundMuffling.CutoffAt(0f), Is.EqualTo(SoundMuffling.Clear).Within(1f));
            Assert.That(SoundMuffling.CutoffAt(1f), Is.EqualTo(SoundMuffling.Muffled).Within(1f));
        }

        [Test]
        public void 自分の体と危険を伝える音はこもらない()
        {
            Assert.That(SoundMuffling.Affects(SoundKind.Guest), Is.True);
            Assert.That(SoundMuffling.Affects(SoundKind.Body), Is.False);
            Assert.That(SoundMuffling.Affects(SoundKind.Tension), Is.False);
        }

        [Test]
        public void 材質に合った音が鳴る()
        {
            Assert.That(ItemSounds.Of(ItemKind.Firewood), Is.EqualTo(SoundNames.Wood));
            Assert.That(ItemSounds.Of(ItemKind.Battery), Is.EqualTo(SoundNames.Metal));
        }
    }
}
