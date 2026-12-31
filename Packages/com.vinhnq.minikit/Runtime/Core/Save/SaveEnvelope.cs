using System;

namespace MiniKit.Core
{
    /// <summary>
    /// One header line with a checksum, then the body. Finds files that were cut short or damaged.
    /// It does not stop cheating: the player can work out a new checksum.
    /// </summary>
    internal static class SaveEnvelope
    {
        private const string Mark = "MK1 ";
        private const int BodyStart = 13; // mark, 8 hex digits, line break

        public static string Wrap(string body) => $"{Mark}{Checksum(body):x8}\n{body}";

        public static bool TryUnwrap(string text, out string body)
        {
            body = null;
            if (text == null || text.Length <= BodyStart || !text.StartsWith(Mark, StringComparison.Ordinal)) return false;

            string candidate = text.Substring(BodyStart);
            if (text.Substring(0, BodyStart) != $"{Mark}{Checksum(candidate):x8}\n") return false;

            body = candidate;
            return true;
        }

        // FNV-1a over the UTF-16 bytes.
        private static uint Checksum(string text)
        {
            uint hash = 2166136261;
            foreach (char c in text)
            {
                hash = (hash ^ (byte)c) * 16777619;
                hash = (hash ^ (byte)(c >> 8)) * 16777619;
            }

            return hash;
        }
    }
}
