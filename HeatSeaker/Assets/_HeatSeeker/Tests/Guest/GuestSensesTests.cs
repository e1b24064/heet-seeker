using HeatSeeker.Guest;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Guest
{
    public sealed class GuestSensesTests
    {
        private GuestSenses _senses;
        private GuestMemory _memory;

        [SetUp]
        public void SetUp()
        {
            _senses = new GuestSenses(
                sightDistanceInDark: 4f, sightDistanceOfCrouching: 2.5f, sightDistanceOfFlame: 12f, sightAngle: 110f,
                heatDistance: 4f, bodyHeatDistance: 2f, touchDistance: 0.7f);
            _memory = new GuestMemory();
        }

        private void Observe(float distance, float angle = 0f, bool blocked = false, bool lit = false,
            float x = 0f, float time = 0f, bool crouching = false)
        {
            var position = new Vector3(x, 0f, 0f);
            _senses.Update(new PlayerObservation(position, distance, distance, angle, blocked, lit, crouching, time),
                _memory);
        }

        [Test]
        public void 火がなくても正面の近くなら見える()
        {
            Observe(distance: 3f);
            Assert.That(_memory.CanSeePlayer, Is.True);
        }

        [Test]
        public void 遠くは火が点いている時だけ見える()
        {
            Observe(distance: 10f, lit: false);
            Assert.That(_memory.CanSeePlayer, Is.False);

            Observe(distance: 10f, lit: true);
            Assert.That(_memory.CanSeePlayer, Is.True);
            Assert.That(_memory.CanSeeFlame, Is.True);
        }

        [Test]
        public void 火を消してしゃがむと見つかりにくくなる()
        {
            Observe(distance: 3f);
            Assert.That(_memory.CanSeePlayer, Is.True);

            Observe(distance: 3f, crouching: true);
            Assert.That(_memory.CanSeePlayer, Is.False);
        }

        [Test]
        public void 火を点けているとしゃがんでも見つかる()
        {
            Observe(distance: 10f, lit: true, crouching: true);
            Assert.That(_memory.CanSeePlayer, Is.True);
        }

        [Test]
        public void 火を消せば背後を通っても気づかれない()
        {
            Observe(distance: 2.5f, angle: 180f, lit: false);
            Assert.That(_memory.KnowsWherePlayerIs, Is.False);
        }

        [Test]
        public void すぐ後ろを通ると火がなくても気づかれる()
        {
            Observe(distance: 1.5f, angle: 180f, lit: false);
            Assert.That(_memory.FeelsHeat, Is.True);
        }

        [Test]
        public void すぐ近くでも壁の裏なら体の熱では気づかれない()
        {
            Observe(distance: 1.5f, blocked: true, lit: false);
            Assert.That(_memory.KnowsWherePlayerIs, Is.False);
        }

        [Test]
        public void 離れていればライターを点けていても気を取られない()
        {
            Observe(distance: 3f, lit: true);
            Assert.That(_memory.CanSeeFlame, Is.True);
            Assert.That(_memory.IsDistractedByPlayer, Is.False);
        }

        [Test]
        public void 近くを通っても触れなければ気を取られない()
        {
            Observe(distance: 1.3f);
            Assert.That(_memory.KnowsWherePlayerIs, Is.True);
            Assert.That(_memory.IsDistractedByPlayer, Is.False);
        }

        [Test]
        public void 体に触れそうになって気を取られると見失うまで続く()
        {
            Observe(distance: 0.6f);
            Assert.That(_memory.IsDistractedByPlayer, Is.True);

            Observe(distance: 3f, lit: false);
            Assert.That(_memory.IsDistractedByPlayer, Is.True);

            Observe(distance: 3f, blocked: true, lit: false);
            Assert.That(_memory.IsDistractedByPlayer, Is.False);
        }

        [Test]
        public void 安全圏にいる相手には気を取られない()
        {
            _memory.IsPlayerInSafeZone = true;
            Observe(distance: 0.6f, lit: true);
            Assert.That(_memory.IsDistractedByPlayer, Is.False);
        }

        [Test]
        public void 近くの火は壁越しでも熱で気づく()
        {
            Observe(distance: 3.5f, blocked: true, lit: true);
            Assert.That(_memory.CanSeePlayer, Is.False);
            Assert.That(_memory.FeelsHeat, Is.True);
        }

        [Test]
        public void 離れた火は壁があれば気づかれない()
        {
            Observe(distance: 5f, blocked: true, lit: true);
            Assert.That(_memory.KnowsWherePlayerIs, Is.False);
        }

        [Test]
        public void 壁の裏で火を消すと見失い最後の場所を覚えている()
        {
            Observe(distance: 3f, lit: true, x: 7f, time: 10f);
            Observe(distance: 3f, blocked: true, lit: false, x: 9f, time: 11f);

            Assert.That(_memory.HasLostPlayer, Is.True);
            Assert.That(_memory.LastKnownPosition.x, Is.EqualTo(7f));
            Assert.That(_memory.LastKnownTime, Is.EqualTo(10f));
        }

        [Test]
        public void 一度も気づいていなければ見失ったことにならない()
        {
            Observe(distance: 3f, blocked: true);
            Assert.That(_memory.HasLostPlayer, Is.False);
        }

        [Test]
        public void 探し終えて忘れると見失った状態も終わる()
        {
            Observe(distance: 3f);
            Observe(distance: 3f, blocked: true);
            _memory.ForgetLastKnownPosition();

            Assert.That(_memory.HasLostPlayer, Is.False);
        }
    }
}
