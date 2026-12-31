using System;

namespace MiniKit.Core.Tests
{
    public sealed class FakeClock : IClock
    {
        public FakeClock(DateTime utcNow) => UtcNow = utcNow;

        public DateTime UtcNow { get; set; }

        /// <summary>How far the player's local time is ahead of UTC.</summary>
        public TimeSpan Offset { get; set; }

        public DateTime Today => (UtcNow + Offset).Date;

        public void Advance(TimeSpan time) => UtcNow += time;
    }
}
