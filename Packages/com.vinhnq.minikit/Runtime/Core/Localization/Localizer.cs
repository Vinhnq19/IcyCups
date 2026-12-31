using System;
using System.Collections.Generic;
using System.Globalization;

namespace MiniKit.Core
{
    /// <summary>Text from one table: a key column, then one column per language. The first language is the default.</summary>
    public sealed class Localizer : ILocalizer
    {
        private const int DefaultColumn = 1;

        private readonly string[] _header;
        private readonly Dictionary<string, string[]> _rows = new Dictionary<string, string[]>();
        private int _column = DefaultColumn;

        /// <exception cref="FormatException">The table is broken, has no language, or repeats a key.</exception>
        public Localizer(string csv)
        {
            List<CsvTable.Row> rows = CsvTable.Parse(csv);
            if (rows.Count == 0 || rows[0].Cells.Length <= DefaultColumn)
                throw new FormatException("The text table needs a key column and at least one language.");

            _header = rows[0].Cells;
            for (int i = 1; i < rows.Count; i++)
            {
                string key = rows[i].Cells[0];
                if (key.Length == 0) throw new FormatException($"CSV line {rows[i].Line}: text without a key.");
                if (!_rows.TryAdd(key, rows[i].Cells))
                    throw new FormatException($"CSV line {rows[i].Line}: key '{key}' is used twice.");
            }
        }

        public string Language => _header[_column];

        public event Action LanguageChanged;

        public bool SetLanguage(string language)
        {
            int column = Array.IndexOf(_header, language, DefaultColumn);
            if (column < 0) return false;
            if (column == _column) return true;

            _column = column;
            LanguageChanged?.Invoke();
            return true;
        }

        public string Get(string key)
        {
            if (!_rows.TryGetValue(key, out string[] cells)) return $"[{key}]";
            if (cells[_column].Length > 0) return cells[_column];
            return cells[DefaultColumn].Length > 0 ? cells[DefaultColumn] : $"[{key}]";
        }

        public string Get(string key, params object[] args)
        {
            string text = Get(key);
            try
            {
                return string.Format(CultureInfo.InvariantCulture, text, args);
            }
            // A translator's typo must not stop the game.
            catch (FormatException)
            {
                return text;
            }
        }
    }
}
