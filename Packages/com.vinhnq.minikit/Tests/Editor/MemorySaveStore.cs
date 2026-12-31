using System.Collections.Generic;

namespace MiniKit.Core.Tests
{
    /// <summary>Keeps saves in memory and can fail on purpose.</summary>
    public sealed class MemorySaveStore : ISaveStore
    {
        public readonly Dictionary<string, string> Files = new Dictionary<string, string>();
        public readonly List<string> Writes = new List<string>();

        /// <summary>Writing this name fails and leaves half of the text behind, like a phone dying mid-write.</summary>
        public string BreakOn { get; set; }

        public bool TryRead(string name, out string text) => Files.TryGetValue(name, out text);

        public bool TryWrite(string name, string text)
        {
            Writes.Add(name);
            if (name == BreakOn)
            {
                Files[name] = text.Substring(0, text.Length / 2);
                return false;
            }

            Files[name] = text;
            return true;
        }
    }
}
