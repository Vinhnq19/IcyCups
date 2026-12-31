using System;

namespace MiniKit.Core
{
    /// <summary>Sums up frame times once a second, and remembers the slowest frame a little longer so it can be read.</summary>
    public sealed class FrameStats
    {
        private const float IntervalSeconds = 1f;
        private const int WorstMemoryIntervals = 5;

        private readonly float[] _worst = new float[WorstMemoryIntervals];
        private int _next;
        private int _frames;
        private float _elapsed;
        private float _slowest;

        /// <summary>Frames per second over the last full second.</summary>
        public float FramesPerSecond { get; private set; }

        /// <summary>The slowest frame of the last five seconds.</summary>
        public float WorstMilliseconds { get; private set; }

        /// <summary>True when the numbers have just changed, about once a second.</summary>
        public bool Add(float frameSeconds)
        {
            _frames++;
            _elapsed += frameSeconds;
            _slowest = Math.Max(_slowest, frameSeconds);
            if (_elapsed < IntervalSeconds) return false;

            FramesPerSecond = _frames / _elapsed;
            _worst[_next] = _slowest;
            _next = (_next + 1) % _worst.Length;
            float worst = 0f;
            foreach (float seconds in _worst) worst = Math.Max(worst, seconds);
            WorstMilliseconds = worst * 1000f;

            _frames = 0;
            _elapsed = 0f;
            _slowest = 0f;
            return true;
        }
    }
}
