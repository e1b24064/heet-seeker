namespace HeatSeeker.Interaction
{
    /// <summary>今は使えない時に、Eを押すと手ごたえを返す物。鍵のかかった扉など。</summary>
    public interface IRefusable
    {
        /// <summary>使おうとして、だめだった。</summary>
        void Refuse();
    }
}
