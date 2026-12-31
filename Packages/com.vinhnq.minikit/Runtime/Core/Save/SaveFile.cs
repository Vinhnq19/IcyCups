using System;
using System.Collections.Generic;

namespace MiniKit.Core
{
    // Lower-case public fields: this is the JSON on the player's device. Renaming one loses their data.
    [Serializable]
    internal sealed class SaveFile
    {
        public List<SaveEntry> entries = new List<SaveEntry>();
    }

    [Serializable]
    internal sealed class SaveEntry
    {
        public string key;
        public int version;
        public string data;
    }
}
