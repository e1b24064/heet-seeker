namespace HeatSeeker.Interaction
{
    /// <summary>手の届く所で見ただけで、気づくことがある物。</summary>
    public interface INoticeable
    {
        /// <summary>見ている間、毎フレーム呼ばれる。</summary>
        void Notice();
    }
}
