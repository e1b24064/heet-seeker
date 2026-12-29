namespace HeatSeeker.Fire
{
    /// <summary>
    /// ライターのふたの振れ方。開ける時は勢いで少し行き過ぎてから戻り、閉める時はその逆で、最後に勢いよく閉まる。
    /// </summary>
    public static class LidSwing
    {
        // 大きいほど、行き過ぎる
        private const float Overshoot = 1.7f;

        /// <summary>ふたの角度の割合。0で閉じていて、1で開ききった所。途中で1を少し超える。</summary>
        /// <param name="opening">開き具合。0〜1</param>
        public static float At(float opening)
        {
            float left = opening - 1f;
            return 1f + left * left * ((Overshoot + 1f) * left + Overshoot);
        }
    }
}
