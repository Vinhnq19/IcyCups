namespace MiniKit.Core
{
    /// <summary>What happens to the player's changes right now.</summary>
    public enum SaveStatus
    {
        /// <summary>Everything is saved, or will be in a moment.</summary>
        Working,

        /// <summary>The last write failed, for example because the storage is full. It is tried again every few seconds.</summary>
        Failing,

        /// <summary>
        /// Another copy of the game, such as a second browser tab, saved or erased after this one started. This
        /// copy writes nothing more, or it would replace the newer progress. It has to start again.
        /// </summary>
        ChangedElsewhere,

        /// <summary>The save could not be used safely at the start (see <see cref="SaveLoadResult.Unreadable"/>). Nothing is written.</summary>
        Off
    }
}
