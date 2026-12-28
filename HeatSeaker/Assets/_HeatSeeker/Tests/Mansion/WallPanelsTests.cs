using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    public sealed class WallPanelsTests
    {
        private static readonly Vector2 Door = new Vector2(1.2f, 2.1f);

        [Test]
        public void 扉がなければ_マスの数だけ並ぶ()
        {
            List<Rect> areas = WallPanels.FindAreas(5, -1, Door, 3f);
            Assert.That(areas.Count, Is.EqualTo(5));
            Assert.That(areas.Sum(area => area.width), Is.EqualTo(7.4f).Within(0.001f));
        }

        [Test]
        public void 扉の穴の広さだけ_空いている()
        {
            float all = WallPanels.FindAreas(5, -1, Door, 3f).Sum(area => area.width * area.height);
            float withDoor = WallPanels.FindAreas(5, 2, Door, 3f).Sum(area => area.width * area.height);
            Assert.That(all - withDoor, Is.EqualTo(Door.x * Door.y).Within(0.001f));
        }

        [Test]
        public void 部屋の中から見える向きに_壁の手前へ貼る()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            WallPanels.Add(vertices, new List<Vector2>(), triangles, WallPanels.FindAreas(5, -1, Door, 3f), Vector3.zero, new Vector3(0f, 0f, 1f), 7.5f, 3f);
            Assert.That(vertices.All(vertex => vertex.z > 0.05f), Is.True);

            Vector3 a = vertices[triangles[0]], b = vertices[triangles[1]], c = vertices[triangles[2]];
            Assert.That(Vector3.Cross(b - a, c - a).z, Is.GreaterThan(0f));
        }
    }
}
