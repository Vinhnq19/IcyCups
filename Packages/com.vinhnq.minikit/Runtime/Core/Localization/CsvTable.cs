using System;
using System.Collections.Generic;
using System.Text;

namespace MiniKit.Core
{
    /// <summary>Reads comma-separated text the way Google Sheets and Excel write it.</summary>
    public static class CsvTable
    {
        public readonly struct Row
        {
            public Row(int line, string[] cells)
            {
                Line = line;
                Cells = cells;
            }

            /// <summary>1-based line in the file, for error messages.</summary>
            public int Line { get; }

            public string[] Cells { get; }
        }

        /// <exception cref="FormatException">A quote never closes, or a row has a different number of cells.</exception>
        public static List<Row> Parse(string text)
        {
            var rows = new List<Row>();
            var cells = new List<string>();
            var cell = new StringBuilder();
            int line = 1;
            int at = text.Length > 0 && text[0] == '\uFEFF' ? 1 : 0;

            while (at < text.Length)
            {
                int rowLine = line;
                cells.Clear();
                do
                {
                    cells.Add(ReadCell(text, ref at, ref line, cell));
                }
                while (Take(text, ref at, ','));

                // Spreadsheets export an empty row as ",,".
                bool blank = cells.TrueForAll(c => c.Length == 0);
                if (!blank)
                {
                    if (rows.Count > 0 && cells.Count != rows[0].Cells.Length)
                        throw new FormatException($"CSV line {rowLine}: {cells.Count} cells, expected {rows[0].Cells.Length}.");
                    rows.Add(new Row(rowLine, cells.ToArray()));
                }

                Take(text, ref at, '\r');
                if (Take(text, ref at, '\n')) line++;
                else if (at < text.Length && text[at - 1] != '\r')
                    throw new FormatException($"CSV line {line}: text after a closing quote.");
            }

            return rows;
        }

        private static string ReadCell(string text, ref int at, ref int line, StringBuilder cell)
        {
            cell.Clear();
            if (!Take(text, ref at, '"'))
            {
                while (at < text.Length && text[at] != ',' && text[at] != '\r' && text[at] != '\n') cell.Append(text[at++]);
                return cell.ToString();
            }

            int startLine = line;
            while (at < text.Length)
            {
                char c = text[at++];
                if (c == '"')
                {
                    if (!Take(text, ref at, '"')) return cell.ToString();
                }
                else if (c == '\n')
                {
                    line++;
                }

                // A line break inside a cell is '\n' however the file was saved.
                if (c != '\r') cell.Append(c);
            }

            throw new FormatException($"CSV line {startLine}: a quote is never closed.");
        }

        private static bool Take(string text, ref int at, char expected)
        {
            if (at >= text.Length || text[at] != expected) return false;
            at++;
            return true;
        }
    }
}
