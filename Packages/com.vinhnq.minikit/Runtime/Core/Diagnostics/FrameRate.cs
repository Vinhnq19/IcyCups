using System;

namespace MiniKit.Core
{
    public static class FrameRate
    {
        /// <summary>
        /// The rate to ask a phone for. A rate that does not divide the screen's own is rounded down, so asking a
        /// 90 Hz screen for 60 gives 45. This picks the lowest rate that divides evenly and is not below the wish.
        /// </summary>
        public static int For(double screenHertz, int wished)
        {
            int hertz = (int)Math.Round(screenHertz);
            // Some devices report 0. A screen slower than the wish cannot do better than its own rate.
            if (hertz <= 0) return wished;
            if (hertz <= wished) return hertz;

            int divisor = hertz / wished;
            while (hertz % divisor != 0) divisor--;
            return hertz / divisor;
        }
    }
}
