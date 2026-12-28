using System.Collections.Generic;
using HeatSeeker.Escape;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Escape
{
    public sealed class TrackLoopTests
    {
        [Test]
        public void 一周すると_元の場所に戻る()
        {
            Vector2 start = PointAt(0.4f);
            Vector2 end = PointAt(0.4f + TrackLoop.Length);
            Assert.That(end.x, Is.EqualTo(start.x).Within(0.001f));
            Assert.That(end.y, Is.EqualTo(start.y).Within(0.001f));
        }

        [Test]
        public void 通り道は_途切れずにつながっている()
        {
            const float Step = 0.01f;
            Vector2 before = PointAt(0f);
            for (float distance = Step; distance <= TrackLoop.Length; distance += Step)
            {
                Vector2 point = PointAt(distance);
                var moved = new Vector2(point.x - before.x, point.y - before.y);
                Assert.That(moved.magnitude, Is.EqualTo(Step).Within(0.001f));
                before = point;
            }
        }

        [Test]
        public void 底は後ろへ_上は前へ進む()
        {
            float bottom = PointAt(1.1f).x - PointAt(1f).x;
            float half = TrackLoop.Length / 2f;
            float top = PointAt(half + 1.1f).x - PointAt(half + 1f).x;
            Assert.That(bottom, Is.LessThan(0f));
            Assert.That(top, Is.GreaterThan(0f));
        }

        [Test]
        public void 鉄の歯の頂点の数は_進んでも変わらない()
        {
            var corners = new List<Vector3>();
            TrackLoop.WriteCleats(0f, 0.2f, corners);
            int count = corners.Count;
            TrackLoop.WriteCleats(3.7f, 0.2f, corners);
            Assert.That(corners.Count, Is.EqualTo(count));
            Assert.That(count, Is.EqualTo(TrackLoop.CleatCount * 20));
        }

        private static Vector2 PointAt(float distance) => TrackLoop.PointAt(distance, out Vector2 _);
    }
}
