using System;

namespace HeatSeeker.Audio
{
    /// <summary>
    /// 音が重なって上限を超える時だけ、全体を下げて割れないようにする。シーンがなくてもテストできる。
    /// </summary>
    public sealed class Limiter
    {
        // 下げ始めの段差が、プツッという音にならない長さ
        private const int AttackFrames = 64;

        private readonly float _ceiling;
        private readonly float _releaseSeconds;
        private float _gain = 1f;

        /// <param name="ceiling">超えさせない大きさ。1で上限いっぱい</param>
        /// <param name="releaseSeconds">元の大きさに戻るまでの秒数</param>
        public Limiter(float ceiling, float releaseSeconds)
        {
            _ceiling = ceiling;
            _releaseSeconds = releaseSeconds;
        }

        /// <summary>音のかたまりを、その場で書き換える。</summary>
        /// <param name="samples">左、右、左、右…の順に並んだ音</param>
        public void Process(float[] samples, int channels, int sampleRate)
        {
            int frames = samples.Length / channels;
            float peak = 0f;
            foreach (float sample in samples) peak = Math.Max(peak, Math.Abs(sample));

            float start = _gain;
            float safe = peak > _ceiling ? _ceiling / peak : 1f;
            float recovered = Math.Min(1f, start + frames / (_releaseSeconds * sampleRate));
            float end = Math.Min(safe, recovered);
            int length = end < start ? Math.Min(AttackFrames, frames) : frames;

            for (int frame = 0; frame < frames; frame++)
            {
                float gain = frame < length ? start + (end - start) * (frame + 1) / length : end;
                for (int channel = 0; channel < channels; channel++)
                {
                    int index = frame * channels + channel;
                    samples[index] = Math.Max(-_ceiling, Math.Min(_ceiling, samples[index] * gain));
                }
            }
            _gain = end;
        }
    }
}
