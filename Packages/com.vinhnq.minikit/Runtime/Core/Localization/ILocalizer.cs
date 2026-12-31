using System;

namespace MiniKit.Core
{
    public interface ILocalizer
    {
        string Language { get; }

        event Action LanguageChanged;

        /// <summary>False, and nothing changes, when the table has no such language.</summary>
        bool SetLanguage(string language);

        /// <summary>The text for a key. Falls back to the default language, then to "[key]".</summary>
        string Get(string key);

        string Get(string key, params object[] args);
    }
}
