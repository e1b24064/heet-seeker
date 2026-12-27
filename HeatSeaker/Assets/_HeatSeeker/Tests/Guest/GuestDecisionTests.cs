using HeatSeeker.Core.BehaviourTrees;
using HeatSeeker.Guest;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Guest
{
    public sealed class GuestDecisionTests
    {
        private GuestMemory _memory;
        private GuestDecision _decision;
        private Recorder _chase;

        [SetUp]
        public void SetUp()
        {
            _memory = new GuestMemory();
            _chase = new Recorder();
            _decision = new GuestDecision(_memory, new GuestBehaviours
            {
                Stunned = new Recorder(),
                Grab = new Recorder(),
                WarmHands = new Recorder(),
                Chase = _chase,
                Search = new Recorder(),
                Wander = new Recorder()
            });
        }

        private void PlayerIs(bool visible)
        {
            var observation = new PlayerObservation(Vector3.zero, 3f, 3f, 0f, !visible, false, false, 0f);
            _memory.Write(visible, false, false, observation);
        }

        private string Decide()
        {
            _decision.Tick(0.1f);
            return _decision.Current;
        }

        [Test]
        public void 何もなければ彷徨う()
        {
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Wander));
        }

        [Test]
        public void エンジンに取り憑かれている間は見えなくても追い続ける()
        {
            _memory.Obsess(Vector3.zero);
            PlayerIs(visible: false);
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Chase));

            _memory.CalmDown();
            PlayerIs(visible: false);
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Search));
        }

        [Test]
        public void 見つけたら追い見失ったら探し忘れたら彷徨う()
        {
            PlayerIs(visible: true);
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Chase));

            PlayerIs(visible: false);
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Search));

            _memory.ForgetLastKnownPosition();
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Wander));
        }

        [Test]
        public void 見えていても燃えている暖炉を優先する()
        {
            PlayerIs(visible: true);
            _memory.IsFireplaceBurning = true;
            Assert.That(Decide(), Is.EqualTo(GuestDecision.WarmHands));
        }

        [Test]
        public void 気を取られたら暖炉よりPlayerを追う()
        {
            PlayerIs(visible: true);
            _memory.IsFireplaceBurning = true;
            _memory.IsDistractedByPlayer = true;
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Chase));
        }

        [Test]
        public void 暖炉が消えたら見えているPlayerを追う()
        {
            PlayerIs(visible: true);
            _memory.IsFireplaceBurning = true;
            Decide();

            _memory.IsFireplaceBurning = false;
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Chase));
        }

        [Test]
        public void 怯みは捕まえることより優先し捕まえることは追うことより優先する()
        {
            PlayerIs(visible: true);
            _memory.IsGrabbingPlayer = true;
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Grab));

            _memory.IsStunned = true;
            Assert.That(Decide(), Is.EqualTo(GuestDecision.Stunned));
        }

        [Test]
        public void 行動は始めと終わりが1回ずつ呼ばれる()
        {
            PlayerIs(visible: true);
            Decide();
            Decide();
            Assert.That(_chase.Enters, Is.EqualTo(1));
            Assert.That(_chase.Exits, Is.EqualTo(0));

            PlayerIs(visible: false);
            Decide();
            Assert.That(_chase.Exits, Is.EqualTo(1));
        }

        private sealed class Recorder : IBehaviour
        {
            public int Enters { get; private set; }
            public int Exits { get; private set; }

            public void Enter() => Enters++;
            public NodeStatus Tick(float deltaTime) => NodeStatus.Running;
            public void Exit() => Exits++;
        }
    }
}
