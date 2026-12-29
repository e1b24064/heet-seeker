using System.Linq;
using HeatSeeker.Mansion;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Mansion
{
    /// <summary>100通りの館で、窓の外に描く館の図が、間取りと合っているか確かめる。</summary>
    public sealed class FootprintMapTests
    {
        private static bool All(System.Func<MansionPlan, WindowPlan, FootprintMap, bool> isRight) => Enumerable.Range(0, 100).All(seed =>
        {
            MansionPlan plan = MansionPlanner.Create(seed);
            WindowPlan windows = WindowPlanner.Create(plan);
            return isRight(plan, windows, new FootprintMap(plan, windows));
        });

        [Test]
        public void 館のあるマスだけに_高さがある()
        {
            Assert.That(All((plan, windows, map) => Enumerable.Range(0, map.Pixels.Length).All(i =>
            {
                var cell = new Vector2Int(map.Area.xMin + i % map.Area.width, map.Area.yMin + i / map.Area.width);
                Color32 pixel = map.Pixels[i];
                bool isUpper = plan.Upper.SpaceAt(cell) != RoomKind.None;
                bool isGround = plan.Ground.SpaceAt(cell) != RoomKind.None;
                return pixel.r == (isUpper ? 2 : isGround ? 1 : 0) && pixel.g == 0 == (isUpper || isGround);
            })), Is.True);
        }

        [Test]
        public void 窓の数は_図の中の窓の数と同じ()
        {
            Assert.That(All((plan, windows, map) =>
                map.Pixels.Sum(pixel => Count(pixel.b)) == windows.Ground.Windows.Count
                && map.Pixels.Sum(pixel => Count(pixel.a)) == windows.Upper.Windows.Count), Is.True);
        }

        private static int Count(byte sides) => Enumerable.Range(0, 4).Count(side => (sides >> side & 1) == 1);
    }
}
