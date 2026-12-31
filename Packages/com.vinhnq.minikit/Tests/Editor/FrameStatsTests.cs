using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class FrameStatsTests
    {
        private static int Run(FrameStats stats, int frames, float seconds)
        {
            int updates = 0;
            for (int i = 0; i < frames; i++) if (stats.Add(seconds)) updates++;
            return updates;
        }

        [Test]
        public void Add_SteadyFrames_ReportsTheirRateOncePerSecond()
        {
            var stats = new FrameStats();

            // A power of two adds up without rounding errors.
            Assert.That(Run(stats, 63, 1f / 64f), Is.EqualTo(0));
            Assert.That(Run(stats, 65, 1f / 64f), Is.EqualTo(2));

            Assert.That(stats.FramesPerSecond, Is.EqualTo(64f));
            Assert.That(stats.WorstMilliseconds, Is.EqualTo(15.625f));
        }

        [Test]
        public void Add_FewLongFrames_CountsTimeAndNotAverageOfRates()
        {
            var stats = new FrameStats();
            // Averaging the rate of each frame would say 57 FPS here. The player saw 9 frames in one second.
            Run(stats, 8, 1f / 64f);
            Assert.That(stats.Add(0.875f), Is.True);

            Assert.That(stats.FramesPerSecond, Is.EqualTo(9f));
            Assert.That(stats.WorstMilliseconds, Is.EqualTo(875f));
        }

        [Test]
        public void WorstMilliseconds_OneHitch_IsKeptFiveSecondsThenForgotten()
        {
            var stats = new FrameStats();
            stats.Add(1f);
            for (int second = 0; second < 4; second++) Run(stats, 4, 0.25f);
            Assert.That(stats.WorstMilliseconds, Is.EqualTo(1000f));

            Run(stats, 4, 0.25f);

            Assert.That(stats.WorstMilliseconds, Is.EqualTo(250f));
        }
    }
}
