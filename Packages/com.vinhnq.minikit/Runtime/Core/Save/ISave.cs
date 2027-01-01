using System;

namespace MiniKit.Core
{
    public interface ISave
    {
        /// <summary>
        /// Opens one section of the save file. Each system owns its own key and version.
        /// <paramref name="upgrade"/> gets (version, json) and returns the json for version + 1.
        /// </summary>
        SaveSection<T> Open<T>(string key, int version, Func<int, string, string> upgrade = null) where T : class, new();

        /// <summary>Writes now if anything changed. False when something was not saved; it is tried again later.</summary>
        bool Flush();

        /// <summary>Show the player anything but Working: what they do now may not be there next time.</summary>
        SaveStatus Status { get; }

        event Action StatusChanged;
    }
}
