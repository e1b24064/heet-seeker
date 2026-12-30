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
                return (pixel.r & 3) == (isUpper ? 2 : isGround ? 1 : 0) && pixel.g == 0 == (isUpper || isGround);
            })), Is.True);
        }

        [Test]
        public void 窓の数は_図の中の窓の数と同じ()
        {
            Assert.That(All((plan, windows, map) =>
                map.Pixels.Sum(pixel => Count(pixel.b)) == windows.Ground.Windows.Count
                && map.Pixels.Sum(pixel => Count(pixel.a)) == windows.Upper.Windows.Count), Is.True);
        }

        [Test]
        public void 屋根は_軒で一番低く_奥へ1マスごとに高くなる()
        {
            Assert.That(All((plan, windows, map) => plan.Ground.Cells.Union(plan.Upper.Cells).All(cell =>
            {
                int here = RoofAt(map, cell);
                bool isEave = FloorsAt(map, cell + new Vector2Int(-1, 0)) != FloorsAt(map, cell)
                    || FloorsAt(map, cell + new Vector2Int(0, -1)) != FloorsAt(map, cell)
                    || FloorsAt(map, cell + new Vector2Int(-1, -1)) != FloorsAt(map, cell);
                bool isSmooth = Mathf.Abs(here - RoofAt(map, cell + Vector2Int.right)) <= 1
                    && Mathf.Abs(here - RoofAt(map, cell + Vector2Int.up)) <= 1;
                return isEave == (here == 0) && isSmooth;
            })), Is.True);
        }

        private static int FloorsAt(FootprintMap map, Vector2Int cell) => map.Pixels[map.IndexOf(cell)].r & 3;

        private static int RoofAt(FootprintMap map, Vector2Int cell) => map.Pixels[map.IndexOf(cell)].r >> 2;

        private static int Count(byte sides) => Enumerable.Range(0, 4).Count(side => (sides >> side & 1) == 1);
    }
}
