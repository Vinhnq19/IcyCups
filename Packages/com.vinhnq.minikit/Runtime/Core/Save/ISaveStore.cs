namespace MiniKit.Core
{
    /// <summary>
    /// Where the text goes: a file, the browser, or memory in tests.
    /// Neither method throws; false means it did not work.
    /// </summary>
    public interface ISaveStore
    {
        bool TryRead(string name, out string text);

        bool TryWrite(string name, string text);
    }
}
