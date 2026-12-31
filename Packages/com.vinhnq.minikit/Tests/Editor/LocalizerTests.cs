using System;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class LocalizerTests
    {
        private const string Table =
            "key,en,vi\n" +
            "play,Play,Chơi\n" +
            "lives.next,Next life in {0},Mạng tiếp theo sau {0}\n" +
            "only.english,English only,\n" +
            "empty,,\n" +
            "broken,Broken {1,Hỏng {1\n";

        private Localizer _text;

        [SetUp]
        public void SetUp() => _text = new Localizer(Table);

        [Test]
        public void Get_FirstColumnIsTheDefaultLanguage()
        {
            Assert.That(_text.Language, Is.EqualTo("en"));
            Assert.That(_text.Get("play"), Is.EqualTo("Play"));
        }

        [Test]
        public void Get_AfterSwitch_UsesTheNewLanguage()
        {
            Assert.That(_text.SetLanguage("vi"), Is.True);

            Assert.That(_text.Get("play"), Is.EqualTo("Chơi"));
            Assert.That(_text.Get("lives.next", "12:30"), Is.EqualTo("Mạng tiếp theo sau 12:30"));
        }

        [Test]
        public void Get_NoTranslation_FallsBackToTheDefaultLanguage()
        {
            _text.SetLanguage("vi");

            Assert.That(_text.Get("only.english"), Is.EqualTo("English only"));
        }

        [TestCase("missing")]
        [TestCase("empty")]
        public void Get_NoTextAtAll_ShowsTheKey(string key)
        {
            Assert.That(_text.Get(key), Is.EqualTo($"[{key}]"));
        }

        [Test]
        public void Get_BrokenPlaceholder_ShowsTheRawTextInsteadOfThrowing()
        {
            Assert.That(_text.Get("broken", 1), Is.EqualTo("Broken {1"));
        }

        [Test]
        public void SetLanguage_ReportsOnlyRealChanges()
        {
            int changes = 0;
            _text.LanguageChanged += () => changes++;

            _text.SetLanguage("vi");
            _text.SetLanguage("vi");

            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void SetLanguage_Unknown_KeepsTheCurrentOne()
        {
            _text.SetLanguage("vi");

            Assert.That(_text.SetLanguage("fr"), Is.False);
            Assert.That(_text.Language, Is.EqualTo("vi"));
        }

        [Test]
        public void New_SameKeyTwice_NamesTheKeyAndLine()
        {
            var error = Assert.Throws<FormatException>(() => new Localizer("key,en\nplay,Play\nplay,Start\n"));

            Assert.That(error.Message, Does.Contain("play").And.Contain("line 3"));
        }

        [Test]
        public void New_TextWithoutAKey_NamesTheLine()
        {
            var error = Assert.Throws<FormatException>(() => new Localizer("key,en\n,Play\n"));

            Assert.That(error.Message, Does.Contain("line 2"));
        }

        [TestCase("")]
        [TestCase("key\nplay\n")]
        public void New_TableWithoutLanguages_Throws(string csv)
        {
            Assert.Throws<FormatException>(() => new Localizer(csv));
        }
    }
}
