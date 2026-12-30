using HeatSeeker.Guest;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Guest
{
    // 出入り口は原点にあり、x方向の壁に付いている
    public sealed class DoorRouteTests
    {
        [Test]
        public void 出入り口を通る道なら_そこまでの長さが分かる()
        {
            Assert.That(Distance(new Vector3(0f, 0f, -2f), new Vector3(0f, 0f, 3f)).Value, Is.EqualTo(2f).Within(0.001f));
        }

        [Test]
        public void 曲がった道でも_歩く長さで測る()
        {
            float? distance = Distance(new Vector3(3f, 0f, -1f), new Vector3(0f, 0f, -1f), new Vector3(0f, 0f, 1f));
            Assert.That(distance.Value, Is.EqualTo(4f).Within(0.001f));
        }

        [Test]
        public void 扉の横を通り過ぎるだけなら_通らない()
        {
            Assert.That(Distance(new Vector3(-3f, 0f, -0.7f), new Vector3(3f, 0f, -0.7f)) == null, Is.True);
        }

        [Test]
        public void 離れた所で壁を越えるなら_通らない()
        {
            Assert.That(Distance(new Vector3(2f, 0f, -1f), new Vector3(2f, 0f, 1f)) == null, Is.True);
        }

        [Test]
        public void 違う階の扉は_通らない()
        {
            Assert.That(Distance(new Vector3(0f, 3.2f, -1f), new Vector3(0f, 3.2f, 1f)) == null, Is.True);
        }

        private static float? Distance(params Vector3[] corners) =>
            DoorRoute.DistanceTo(corners, corners.Length, Vector3.zero, Vector3.right, 1.2f);
    }
}
