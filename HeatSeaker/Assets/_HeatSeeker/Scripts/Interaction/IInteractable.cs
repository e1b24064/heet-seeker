namespace HeatSeeker.Interaction
{
    /// <summary>見ている時に、Eで何かが起きる物。拾える物、暖炉、扉、氷など。</summary>
    public interface IInteractable
    {
        /// <summary>trueなら、Eを押し続けている間ずっとInteractを呼ぶ。falseなら、押した時に1回だけ呼ぶ。</summary>
        bool IsHold { get; }

        /// <summary>今の手で、何かが起きるか。falseなら、手に持っている物を使う方に回る。</summary>
        bool CanInteract(IHand hand);

        /// <summary>見ている時に出す文章の名前（TextKeys）。何も出さないならnull。</summary>
        string GetTextKey(IHand hand);

        /// <param name="deltaTime">押し続ける物で、進める秒数</param>
        void Interact(IHand hand, float deltaTime);
    }
}
