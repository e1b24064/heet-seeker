using System;
using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>300通りの館で、壁紙と絨毯が途切れないか確かめる。</summary>
    public sealed class InteriorTests
    {
        private static IEnumerable<FloorPlan> Floors => Enumerable.Range(0, 300).Select(MansionPlanner.Create)
            .SelectMany(plan => new[] { plan.Ground, plan.Upper });

        [Test]
        public void 部屋どうしの境目には_両側に壁の面がある()
        {
            Assert.That(Floors.All(floor =>
            {
                ILookup<GridEdge, WallFace> faces = WallFace.Find(floor).ToLookup(face => GridEdge.Between(face.Cell, face.Cell + face.Toward));
                return WallPlanner.FindBorders(floor).All(border =>
                    faces[border].Count() == faces[border].Select(face => face.Space).Distinct().Count()
                    && faces[border].Count() == (faces[border].Any(face => floor.SpaceAt(face.Cell + face.Toward) == RoomKind.None) ? 1 : 2));
            }), Is.True);
        }

        [Test]
        public void 扉の穴は_両側の面に同じ種類で開く()
        {
            Assert.That(Floors.All(floor =>
            {
                List<WallFace> open = WallFace.Find(floor).Where(face => face.Opening != null).ToList();
                return open.Count == floor.Doors.Count(door => door.Kind != DoorKind.Boarded) * 2;
            }), Is.True);
        }

        [Test]
        public void 絨毯は_端の2つを除いて_前と後ろにつながる()
        {
            Assert.That(Floors.All(floor =>
            {
                var carpet = new CarpetLayout(floor);
                List<int> ways = carpet.Cells.Select(cell => carpet.DirectionsFrom(cell).Count).ToList();
                return ways.Count(count => count == 1) == 2 && ways.All(count => count == 1 || count == 2);
            }), Is.True);
        }

        [Test]
        public void 絨毯は_玄関の扉の前から始まる()
        {
            Assert.That(Enumerable.Range(0, 300).Select(seed => MansionPlanner.Create(seed).Ground)
                .All(ground => new CarpetLayout(ground).DirectionsFrom(ground.StartCell).Count == 1), Is.True);
        }

        [Test]
        public void 全部の素材を_どの館でも使う()
        {
            int kinds = Enum.GetValues(typeof(InteriorSurface)).Length;
            Assert.That(Enumerable.Range(0, 300).Select(MansionPlanner.Create).All(plan =>
                InteriorModel.Build(plan.Ground, true).Surfaces.Count == kinds && InteriorModel.Build(plan.Upper, false).Surfaces.Count == kinds), Is.True);
        }
    }
}
