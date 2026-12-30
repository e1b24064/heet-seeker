using HeatSeeker.Player;
using NUnit.Framework;

namespace HeatSeeker.Tests.Player
{
    public sealed class StaminaTests
    {
        private const float Frame = 0.01f;

        private static Stamina Create() => new Stamina(secondsToEmpty: 5f, secondsToFull: 8f, resumeRatio: 0.3f);

        private static void Advance(Stamina stamina, bool wantsToRun, float seconds)
        {
            int frames = (int)System.Math.Round(seconds / Frame);
            for (int i = 0; i < frames; i++) stamina.Tick(wantsToRun, Frame);
        }

        [Test]
        public void 走り続けると約5秒で切れて走れなくなる()
        {
            Stamina stamina = Create();

            Advance(stamina, true, 4.9f);
            Assert.That(stamina.IsExhausted, Is.False);

            Advance(stamina, true, 0.2f);
            Assert.That(stamina.IsExhausted, Is.True);
            Assert.That(stamina.Tick(true, Frame), Is.False);
        }

        [Test]
        public void 切れた後は一定まで戻るとまた走れる()
        {
            Stamina stamina = Create();
            while (!stamina.IsExhausted) stamina.Tick(true, Frame);

            // 0.3まで戻るのは 8秒 × 0.3 = 2.4秒後
            Advance(stamina, false, 2.3f);
            Assert.That(stamina.Tick(true, Frame), Is.False);

            Advance(stamina, false, 0.2f);
            Assert.That(stamina.Tick(true, Frame), Is.True);
        }

        [Test]
        public void 切れてから約8秒で満タンに戻る()
        {
            Stamina stamina = Create();
            while (!stamina.IsExhausted) stamina.Tick(true, Frame);

            Advance(stamina, false, 7.9f);
            Assert.That(stamina.Ratio, Is.LessThan(1f));

            Advance(stamina, false, 0.2f);
            Assert.That(stamina.Ratio, Is.EqualTo(1f));
        }

        [Test]
        public void 切れる前にやめればすぐまた走れる()
        {
            Stamina stamina = Create();

            Advance(stamina, true, 4f);
            stamina.Tick(false, Frame);

            Assert.That(stamina.Tick(true, Frame), Is.True);
        }

        [Test]
        public void ブランデーを飲むと満タンに戻りしばらく減らない()
        {
            Stamina stamina = Create();
            while (!stamina.IsExhausted) stamina.Tick(true, Frame);

            stamina.Keep(15f);
            Assert.That(stamina.IsExhausted, Is.False);
            Advance(stamina, true, 14.9f);
            Assert.That(stamina.Ratio, Is.EqualTo(1f));

            // 切れた後は、いつも通り約5秒で走れなくなる
            Advance(stamina, true, 4.9f);
            Assert.That(stamina.IsExhausted, Is.False);
            Advance(stamina, true, 0.4f);
            Assert.That(stamina.IsExhausted, Is.True);
        }
    }
}
