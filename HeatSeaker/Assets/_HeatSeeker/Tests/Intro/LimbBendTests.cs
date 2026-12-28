using HeatSeeker.Intro;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Intro
{
    public sealed class LimbBendTests
    {
        [Test]
        public void 届く時は_どちらの骨の長さも変えずに_決めた向きへ曲がる()
        {
            var root = new Vector3(0f, 1f, 0f);
            var target = new Vector3(0f, 1f, 0.5f);
            Vector3 joint = LimbBend.FindJoint(root, target, Vector3.up, 0.3f, 0.35f);

            Assert.That(Vector3.Distance(root, joint), Is.EqualTo(0.3f).Within(0.001f));
            Assert.That(Vector3.Distance(joint, target), Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(joint.y, Is.GreaterThan(1f));
        }

        [Test]
        public void 届かない時は_目標の方へ伸ばす()
        {
            Vector3 joint = LimbBend.FindJoint(Vector3.zero, new Vector3(0f, 0f, 5f), Vector3.up, 0.3f, 0.3f);
            Assert.That(joint.z, Is.EqualTo(0.3f).Within(0.02f));
        }
    }
}
