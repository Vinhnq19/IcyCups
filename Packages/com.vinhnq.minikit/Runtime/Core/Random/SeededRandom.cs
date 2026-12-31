using System;

namespace MiniKit.Core
{
    /// <summary>
    /// Same seed, same numbers, on every platform. Marsaglia's xorshift32 on integers.
    /// For variety such as picking a sound, not for security.
    /// </summary>
    public sealed class SeededRandom
    {
        private uint _state;

        public SeededRandom(uint seed)
        {
            // Neighbouring seeds would start with similar numbers, so mix the bits first.
            uint x = seed + 0x9E3779B9u;
            x = (x ^ (x >> 16)) * 0x85EBCA6Bu;
            x = (x ^ (x >> 13)) * 0xC2B2AE35u;
            x ^= x >> 16;
            // Zero is the one state xorshift never leaves.
            _state = x == 0 ? 1u : x;
        }

        public uint Next()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return _state;
        }

        /// <summary>A number from <paramref name="min"/> up to but not including <paramref name="max"/>.</summary>
        public int Range(int min, int max)
        {
            if (max <= min) throw new ArgumentOutOfRangeException(nameof(max), $"Empty range {min}..{max}.");

            uint width = (uint)((long)max - min);
            return (int)(min + (long)(((ulong)Next() * width) >> 32));
        }
    }
}
