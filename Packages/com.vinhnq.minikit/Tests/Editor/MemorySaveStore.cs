using System.Collections.Generic;

namespace MiniKit.Core.Tests
{
    /// <summary>Keeps saves in memory and can fail on purpose.</summary>
    public sealed class MemorySaveStore : ISaveStore
    {
        public readonly Dictionary<string, string> Files = new Dictionary<string, string>();
        public readonly List<string> Writes = new List<string>();

        /// <summary>Writing these names fails and leaves half of the text behind, like a phone dying mid-write.</summary>
        public readonly HashSet<string> BreakOnWrite = new HashSet<string>();

        public readonly HashSet<string> BreakOnDelete = new HashSet<string>();

        /// <summary>How many more reads of a name fail before it works again.</summary>
        public readonly Dictionary<string, int> FailedReads = new Dictionary<string, int>();

        public SaveReadResult Read(string name, out string text)
        {
            text = null;
            if (FailedReads.TryGetValue(name, out int left) && left > 0)
            {
                FailedReads[name] = left - 1;
                return SaveReadResult.Failed;
            }

            return Files.TryGetValue(name, out text) ? SaveReadResult.Found : SaveReadResult.Missing;
        }

        public bool TryWrite(string name, string text)
        {
            Writes.Add(name);
            bool works = !BreakOnWrite.Contains(name);
            Files[name] = works ? text : text.Substring(0, text.Length / 2);
            return works;
        }

        public bool TryDelete(string name)
        {
            if (BreakOnDelete.Contains(name)) return false;
            Files.Remove(name);
            return true;
        }
    }
}
