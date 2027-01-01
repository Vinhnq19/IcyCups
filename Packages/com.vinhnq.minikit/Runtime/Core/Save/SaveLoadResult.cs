namespace MiniKit.Core
{
    public enum SaveLoadResult
    {
        /// <summary>No save on this device yet.</summary>
        New,
        Loaded,

        /// <summary>The save was damaged or missing; the one before it was used.</summary>
        RestoredFromBackup,

        /// <summary>Both copies were damaged.</summary>
        StartedOver,

        /// <summary>
        /// A save may exist but could not be read, its format is from a newer version of the game, or it is damaged
        /// and no copy of it could be kept. Every section is locked and nothing is written, so a passing fault, an old
        /// version or a full disk cannot replace the player's progress.
        /// Create a new SaveService to try again.
        /// </summary>
        Unreadable
    }
}
