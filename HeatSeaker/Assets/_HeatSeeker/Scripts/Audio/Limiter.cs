using System;

namespace HeatSeeker.Audio
{
    /// <summary>
    /// 音が重なって上限を超える時だけ、全体を下げて割れないようにする。シーンがなくてもテストできる。
    /// 音をほんの少し遅らせて出し、その間に先の大きさを見て、前もって滑らかに下げておく。
    /// </summary>
    public sealed class Limiter
    {
        private readonly float _ceiling;
        private readonly float _releaseSeconds;
        private readonly float _lookAheadSeconds;

        private int _channels;
        private int _sampleRate;
        private int _length;
        private int _position;
        private float[] _delayed;
        private float _released;
        private SlidingMinimum _lowest;
        private float[] _gains;
        private double _gainSum;

        /// <param name="ceiling">超えさせない大きさ。1で上限いっぱい</param>
        /// <param name="releaseSeconds">元の大きさに戻るまでの秒数</param>
        /// <param name="lookAheadSeconds">先を見る秒数。音はこの分だけ遅れる。短いほど、下げる時の濁りが増える</param>
        public Limiter(float ceiling, float releaseSeconds, float lookAheadSeconds)
        {
            _ceiling = ceiling;
            _releaseSeconds = releaseSeconds;
            _lookAheadSeconds = lookAheadSeconds;
        }

        /// <summary>音のかたまりを、その場で書き換える。</summary>
        /// <param name="samples">左、右、左、右…の順に並んだ音</param>
        public void Process(float[] samples, int channels, int sampleRate)
        {
            if (channels != _channels || sampleRate != _sampleRate) Prepare(channels, sampleRate);

            float releaseStep = 1f / (_releaseSeconds * sampleRate);
            for (int start = 0; start + channels <= samples.Length; start += channels)
            {
                float gain = NextGain(PeakAt(samples, start), releaseStep);
                int next = (_position + 1) % _length;
                for (int channel = 0; channel < channels; channel++)
                {
                    _delayed[_position * channels + channel] = samples[start + channel];
                    samples[start + channel] = _delayed[next * channels + channel] * gain;
                }
                _position = next;
            }
        }

        private void Prepare(int channels, int sampleRate)
        {
            _channels = channels;
            _sampleRate = sampleRate;
            _length = Math.Max(2, (int)(_lookAheadSeconds * sampleRate));
            _position = 0;
            _delayed = new float[_length * channels];
            _released = 1f;
            _lowest = new SlidingMinimum(_length);
            _gains = new float[_length];
            for (int i = 0; i < _length; i++) _gains[i] = 1f;
            _gainSum = _length;
        }

        private float PeakAt(float[] samples, int start)
        {
            float peak = 0f;
            for (int channel = 0; channel < _channels; channel++) peak = Math.Max(peak, Math.Abs(samples[start + channel]));
            return peak;
        }

        // 先にある一番大きい音に合わせた倍率を、同じ長さで平均する。
        // その音が出る時には、ちょうど必要な分まで滑らかに下がりきっている
        private float NextGain(float peak, float releaseStep)
        {
            float needed = peak > _ceiling ? _ceiling / peak : 1f;
            _released = Math.Min(needed, Math.Min(1f, _released + releaseStep));

            float lowest = _lowest.Add(_released);
            _gainSum += lowest - _gains[_position];
            _gains[_position] = lowest;
            return (float)(_gainSum / _length);
        }

        /// <summary>最後に入れたいくつかの値の中で、一番小さい値。</summary>
        private sealed class SlidingMinimum
        {
            private readonly float[] _values;
            private readonly long[] _times;
            private int _first;
            private int _count;
            private long _time;

            public SlidingMinimum(int length)
            {
                _values = new float[length];
                _times = new long[length];
            }

            public float Add(float value)
            {
                int length = _values.Length;
                _time++;
                if (_count > 0 && _times[_first] <= _time - length)
                {
                    _first = (_first + 1) % length;
                    _count--;
                }
                // 後から来た値より大きい物は、もう一番小さくなることがない
                while (_count > 0 && _values[(_first + _count - 1) % length] >= value) _count--;

                int last = (_first + _count) % length;
                _values[last] = value;
                _times[last] = _time;
                _count++;
                return _values[_first];
            }
        }
    }
}
