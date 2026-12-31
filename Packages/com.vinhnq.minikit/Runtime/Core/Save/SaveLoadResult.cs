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
        StartedOver
    }
}
