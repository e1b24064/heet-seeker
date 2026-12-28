using System;

namespace HeatSeeker.Flow
{
    /// <summary>
    /// ゲームの段階の決まり。どこからどこへ進めるかだけを知っていて、シーンや画面のことは知らない。
    /// シーンがなくてもテストできる。
    /// </summary>
    public sealed class GameFlow
    {
        public GamePhase Phase { get; private set; }

        /// <summary>館に入ってから、脱出するまでの秒数。まだ脱出していなければnull。</summary>
        public float? ClearSeconds { get; private set; }

        /// <summary>段階が変わった時に呼ばれる。</summary>
        public event Action<GamePhase> Changed;

        /// <param name="phase">始める段階</param>
        public GameFlow(GamePhase phase) => Phase = phase;

        /// <summary>次へ進む。プレイ中は進まない。</summary>
        public void Advance()
        {
            switch (Phase)
            {
                case GamePhase.Title: ChangeTo(GamePhase.Intro); break;
                case GamePhase.Intro: ChangeTo(GamePhase.Playing); break;
                // 遊び直す時は、導入を見せない
                case GamePhase.Frozen: ChangeTo(GamePhase.Playing); break;
                case GamePhase.Escaped: ChangeTo(GamePhase.Title); break;
            }
        }

        /// <summary>凍死した。</summary>
        public void Freeze()
        {
            if (Phase == GamePhase.Playing) ChangeTo(GamePhase.Frozen);
        }

        /// <summary>脱出した。</summary>
        /// <param name="seconds">館に入ってから、ここまでにかかった秒数</param>
        public void Escape(float seconds)
        {
            if (Phase != GamePhase.Playing) return;

            ClearSeconds = seconds;
            ChangeTo(GamePhase.Escaped);
        }

        /// <summary>途中でやめて、タイトルに戻る。</summary>
        public void Quit()
        {
            if (Phase == GamePhase.Playing) ChangeTo(GamePhase.Title);
        }

        private void ChangeTo(GamePhase phase)
        {
            Phase = phase;
            Changed?.Invoke(phase);
        }
    }
}
