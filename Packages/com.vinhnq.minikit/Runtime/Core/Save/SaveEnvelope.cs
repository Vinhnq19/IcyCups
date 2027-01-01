using System;

namespace MiniKit.Core
{
    /// <summary>
    /// One header line with a checksum, then the body. Finds files that were cut short or damaged.
    /// It does not stop cheating: the player can work out a new checksum.
    /// Every later format must keep this first line and only raise its number, up to 9. That is how a game that is
    /// already out there knows a newer save from a damaged one.
    /// </summary>
    internal static class SaveEnvelope
    {
        private const string Mark = "MK";
        private const char Format = '1';
        private const int BodyStart = 13; // mark, format, space, 8 hex digits, line break

        public static string Wrap(string body) => FirstLine(Format, body) + body;

        public static bool TryUnwrap(string text, out string body) => TryOpen(text, out char format, out body) && format == Format;

        /// <summary>True for a whole save in a format this game does not know yet.</summary>
        public static bool IsNewer(string text) => TryOpen(text, out char format, out _) && format > Format && format <= '9';

        private static bool TryOpen(string text, out char format, out string body)
        {
            format = default;
            body = null;
            if (text == null || text.Length <= BodyStart) return false;

            format = text[Mark.Length];
            string candidate = text.Substring(BodyStart);
            if (!text.StartsWith(FirstLine(format, candidate), StringComparison.Ordinal)) return false;

            body = candidate;
            return true;
        }

        private static string FirstLine(char format, string body) => $"{Mark}{format} {Checksum(body):x8}\n";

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
