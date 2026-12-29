namespace HeatSeeker.Interaction
{
    /// <summary>終わるまでに時間のかかる物。どこまで進んだかを、照準のまわりの輪で見せる。</summary>
    public interface ITimedWork
    {
        /// <summary>進み具合。0〜1。始まっていなければ0で、輪は出ない。</summary>
        float GetProgress(IHand hand);
    }
}
