#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using MiniKit.Core;

namespace MiniKit.Unity
{
    /// <summary>
    /// The browser's localStorage. It belongs to the site's address and is written at once, while files in
    /// persistentDataPath belong to the page's folder and reach the disk some time later.
    /// </summary>
    public sealed class WebSaveStore : ISaveStore
    {
        // The first character says what happened, so one call answers both questions. Must match MiniKitWeb.jslib.
        private const char Found = '+';
        private const char Missing = '-';

        [DllImport("__Internal")] private static extern string MiniKitWeb_Read(string key);
        [DllImport("__Internal")] private static extern int MiniKitWeb_Write(string key, string text);
        [DllImport("__Internal")] private static extern int MiniKitWeb_Delete(string key);

        public SaveReadResult Read(string name, out string text)
        {
            text = null;
            string answer = MiniKitWeb_Read(name);
            if (string.IsNullOrEmpty(answer)) return SaveReadResult.Failed;
            if (answer[0] == Missing) return SaveReadResult.Missing;
            if (answer[0] != Found) return SaveReadResult.Failed;
            text = answer.Substring(1);
            return SaveReadResult.Found;
        }

        public bool TryWrite(string name, string text) => MiniKitWeb_Write(name, text) == 1;

        public bool TryDelete(string name) => MiniKitWeb_Delete(name) == 1;
    }
}
#endif
