namespace MiniKit.Core
{
    public enum SaveReadResult
    {
        Found,
        Missing,

        /// <summary>Something may be there but it could not be read. Never report this as Missing.</summary>
        Failed
    }

    /// <summary>
    /// Where the text goes: a file, the browser, or memory in tests. Neither method throws.
    /// A store should replace a file in one step (write aside, then rename) where the platform allows it.
    /// </summary>
    public interface ISaveStore
    {
        SaveReadResult Read(string name, out string text);

        /// <summary>False when the write did not work. The old text may be damaged then.</summary>
        bool TryWrite(string name, string text);

        /// <summary>True when nothing is left under that name, also when there was nothing to begin with.</summary>
        bool TryDelete(string name);
    }
}
