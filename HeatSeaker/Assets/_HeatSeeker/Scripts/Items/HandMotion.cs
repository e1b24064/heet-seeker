namespace HeatSeeker.Items
{
    /// <summary>物を持っている手の動き。</summary>
    public enum HandMotion
    {
        /// <summary>普段の位置で持つ。</summary>
        Hold,

        /// <summary>前へ伸ばす。火を当てる時と、暖炉にかざす時。</summary>
        Reach,

        /// <summary>口元へ運んで傾ける。</summary>
        Drink,
    }
}
