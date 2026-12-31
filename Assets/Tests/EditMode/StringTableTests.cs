using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using MiniKit.Core;
using NUnit.Framework;
using UnityEngine;

namespace IcyCups.Tests
{
    /// <summary>Checks the real text table, so a bad edit in a spreadsheet is caught before a player sees it.</summary>
    public sealed class StringTableTests
    {
        private const int LevelCount = 50;

        private string _csv;
        private List<CsvTable.Row> _rows;

        [OneTimeSetUp]
        public void ReadTable()
        {
            _csv = File.ReadAllText(Path.Combine(Application.dataPath, "Localization/strings.csv"));
            _rows = CsvTable.Parse(_csv);
        }

        [Test]
        public void Table_OpensAndStartsInEnglishWithVietnamese()
        {
            var text = new Localizer(_csv);

            Assert.That(text.Language, Is.EqualTo("en"));
            Assert.That(text.SetLanguage("vi"), Is.True);
        }

        [Test]
        public void EveryLevel_HasItsOwnNameInBothLanguages()
        {
            var text = new Localizer(_csv);
            foreach (string language in new[] { "en", "vi" })
            {
                text.SetLanguage(language);
                var names = Enumerable.Range(1, LevelCount).Select(id => text.Get($"level.{id}.name")).ToList();

                Assert.That(names, Has.None.StartsWith("["));
                Assert.That(names, Is.Unique);
            }
        }

        [Test]
        public void EveryRow_IsFilledAndUsesTheSamePlaceholders()
        {
            foreach (CsvTable.Row row in _rows.Skip(1))
            {
                Assert.That(row.Cells, Has.None.Empty, $"line {row.Line}");
                Assert.That(Placeholders(row.Cells[2]), Is.EqualTo(Placeholders(row.Cells[1])), $"line {row.Line}");
            }
        }

        private static string[] Placeholders(string text) =>
            Regex.Matches(text, @"\{\d+").Cast<Match>().Select(match => match.Value).OrderBy(value => value).ToArray();
    }
}
