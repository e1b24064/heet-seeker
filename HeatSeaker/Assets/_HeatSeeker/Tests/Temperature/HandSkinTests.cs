using System.Linq;
using HeatSeeker.Core;
using HeatSeeker.Temperature;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Temperature
{
    public sealed class HandSkinTests
    {
        private const float Tip = 1f;
        private const float Wrist = 0f;

        [Test]
        public void 温かければ指先も手首も同じ色()
        {
            Assert.That(Difference(At(90f, Tip), At(90f, Wrist)), Is.LessThan(0.001f));
        }

        [Test]
        public void 冷え始めは指先だけが赤くなる()
        {
            Color tip = At(63f, Tip);
            Assert.That(tip.r, Is.GreaterThan(tip.g * 2f));
            Assert.That(Difference(At(63f, Wrist), At(75f, Wrist)), Is.LessThan(0.2f));
        }

        [Test]
        public void 半分を切ると指先が紫になる()
        {
            Color tip = At(37f, Tip);
            Assert.That(tip.b, Is.GreaterThan(tip.g * 2f));
        }

        [Test]
        public void 凍死する前には指先が黒ずむ()
        {
            Color tip = At(15f, Tip);
            Assert.That(Mathf.Max(tip.r, Mathf.Max(tip.g, tip.b)), Is.LessThan(0.15f));
        }

        [Test]
        public void 冷えるほど傷みが手首の方へ広がる()
        {
            Assert.That(CountDamaged(20f), Is.GreaterThan(CountDamaged(40f)));
            Assert.That(CountDamaged(40f), Is.GreaterThan(CountDamaged(65f)));
        }

        [Test]
        public void ひとことは表の境目で変わる()
        {
            Assert.That(ColdFeeling.KeyOf(75), Is.EqualTo(TextKeys.FeelsFine));
            Assert.That(ColdFeeling.KeyOf(74), Is.EqualTo(TextKeys.FeelsCold));
            Assert.That(ColdFeeling.KeyOf(49), Is.EqualTo(TextKeys.FeelsNumb));
            Assert.That(ColdFeeling.KeyOf(24), Is.EqualTo(TextKeys.FeelsSleepy));
            Assert.That(ColdFeeling.KeyOf(9), Is.EqualTo(TextKeys.FeelsNothing));
        }

        private static Color At(float percent, float tipness) => HandSkin.At(percent, tipness, 0.5f);

        private static int CountDamaged(float percent) => Enumerable.Range(0, 101)
            .Count(i => Difference(At(percent, i / 100f), At(percent, Wrist)) > 0.3f);

        private static float Difference(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
    }
}
