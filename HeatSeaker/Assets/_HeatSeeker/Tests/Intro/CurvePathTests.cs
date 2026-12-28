using HeatSeeker.Intro;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Intro
{
    public sealed class CurvePathTests
    {
        private static readonly Vector3[] Points =
        {
            new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 4f), new Vector3(6f, 0f, 10f), new Vector3(10f, 0f, 10f),
        };

        [Test]
        public void 道は_始まりの点から出て_終わりの点に着く()
        {
            Assert.That(Vector3.Distance(CurvePath.PointAt(Points, 0f), Points[0]), Is.EqualTo(0f).Within(0.001f));
            Assert.That(Vector3.Distance(CurvePath.PointAt(Points, 1f), Points[3]), Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void 向きは_始まりと終わりで_決めた方を向く()
        {
            Vector3 start = CurvePath.DirectionAt(Points, 0f);
            Vector3 end = CurvePath.DirectionAt(Points, 1f);
            Assert.That(start.x, Is.EqualTo(0f).Within(0.001f));
            Assert.That(start.z, Is.GreaterThan(0f));
            Assert.That(end.x, Is.GreaterThan(0f));
            Assert.That(end.z, Is.EqualTo(0f).Within(0.001f));
        }
    }
}
