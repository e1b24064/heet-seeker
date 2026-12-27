namespace HeatSeeker.Mansion
{
    /// <summary>館全体の間取り。1階と2階は、同じ位置にある2つの階段でつながる。</summary>
    public sealed class MansionPlan
    {
        public int Seed { get; }
        public FloorPlan Ground { get; }
        public FloorPlan Upper { get; }

        public MansionPlan(int seed, FloorPlan ground, FloorPlan upper)
        {
            Seed = seed;
            Ground = ground;
            Upper = upper;
        }
    }
}
