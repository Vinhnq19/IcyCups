using System;
using System.Linq;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class CsvTableTests
    {
        private static string[] Row(string csv, int row) => CsvTable.Parse(csv)[row].Cells;

        [Test]
        public void Parse_QuotedCells_KeepCommasQuotesAndLineBreaks()
        {
            Assert.That(Row("a,b,c\nk,\"one, two\",\"say \"\"hi\"\"\nnow\"", 1), Is.EqualTo(new[] { "k", "one, two", "say \"hi\"\nnow" }));
        }

        [Test]
        public void Parse_BomAndWindowsLineEnds_AreRemoved()
        {
            var rows = CsvTable.Parse("\uFEFFkey,en\r\nplay,Play\r\n");

            Assert.That(rows.Select(r => string.Join("|", r.Cells)), Is.EqualTo(new[] { "key|en", "play|Play" }));
        }

        [Test]
        public void Parse_EmptyCellsAndBlankLines()
        {
            var rows = CsvTable.Parse("a,b,c\n\nk,,\n");

            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[1].Cells, Is.EqualTo(new[] { "k", "", "" }));
        }

        [Test]
        public void Parse_RowOfEmptyCells_IsABlankLine()
        {
            Assert.That(CsvTable.Parse("a,b\n,\nk,v\n,\n").Count, Is.EqualTo(2));
        }

        [Test]
        public void Parse_MissingCell_NamesTheLine()
        {
            var error = Assert.Throws<FormatException>(() => CsvTable.Parse("a,b\nk,\"x\ny\"\nbad\n"));

            Assert.That(error.Message, Does.Contain("line 4"));
        }

        [Test]
        public void Parse_QuoteNeverClosed_NamesTheLineItStartedOn()
        {
            var error = Assert.Throws<FormatException>(() => CsvTable.Parse("a,b\nk,\"open\nmore\nmore\n"));

            Assert.That(error.Message, Does.Contain("line 2"));
        }

        [Test]
        public void Parse_TextAfterClosingQuote_Throws()
        {
            Assert.Throws<FormatException>(() => CsvTable.Parse("a,b\nk,\"x\"y\n"));
        }

        [Test]
        public void Parse_Nothing_GivesNoRows()
        {
            Assert.That(CsvTable.Parse(""), Is.Empty);
        }
    }
}
