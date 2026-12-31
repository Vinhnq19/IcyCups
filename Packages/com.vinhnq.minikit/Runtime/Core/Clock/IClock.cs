using System;

namespace MiniKit.Core
{
    /// <summary>The only source of real time, so tests can move it.</summary>
    public interface IClock
    {
        DateTime UtcNow { get; }

        /// <summary>The date on the player's device. Daily features follow this, not UTC.</summary>
        DateTime Today { get; }
    }
}
