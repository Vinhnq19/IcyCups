using System;
using System.IO;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    /// <summary>Real files in a temporary folder.</summary>
    public sealed class FileSaveStoreTests
    {
        [Serializable]
        private sealed class Progress
        {
            public int level;
        }

        private string _folder;
        private FileSaveStore _store;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "minikit-" + Guid.NewGuid().ToString("N"));
            _store = new FileSaveStore(_folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
        }

        [Test]
        public void Read_NoFolderOrNoFile_IsMissing()
        {
            Assert.That(_store.Read("game", out string text), Is.EqualTo(SaveReadResult.Missing));
            Assert.That(text, Is.Null);

            Directory.CreateDirectory(_folder);
            Assert.That(_store.Read("game", out _), Is.EqualTo(SaveReadResult.Missing));
        }

        [Test]
        public void TryWrite_ThenRead_GivesTheSameTextAndLeavesNoSideFile()
        {
            Assert.That(_store.TryWrite("game", "một\nhai"), Is.True);
            Assert.That(_store.TryWrite("game", "đá bào 🍧"), Is.True);

            Assert.That(_store.Read("game", out string text), Is.EqualTo(SaveReadResult.Found));
            Assert.That(text, Is.EqualTo("đá bào 🍧"));
            Assert.That(Directory.GetFiles(_folder), Has.Length.EqualTo(1));
        }

        [Test]
        public void Read_FileHeldByAnotherProgram_IsFailedNotMissing()
        {
            _store.TryWrite("game", "text");
            using (new FileStream(Path.Combine(_folder, "game"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.That(_store.Read("game", out _), Is.EqualTo(SaveReadResult.Failed));
            }
        }

        [Test]
        public void TryWrite_SideFileCannotBeWritten_KeepsTheOldText()
        {
            _store.TryWrite("game", "old");
            Directory.CreateDirectory(Path.Combine(_folder, "game.tmp"));

            Assert.That(_store.TryWrite("game", "new"), Is.False);

            _store.Read("game", out string text);
            Assert.That(text, Is.EqualTo("old"));
        }

        [Test]
        public void TryWrite_FolderPathIsAFile_ReturnsFalse()
        {
            File.WriteAllText(_folder, "in the way");
            try
            {
                Assert.That(_store.TryWrite("game", "text"), Is.False);
            }
            finally
            {
                File.Delete(_folder);
            }
        }

        [Test]
        public void TryWrite_HalfWrittenSideFileFromACrash_IsReplaced()
        {
            _store.TryWrite("game", "old");
            File.WriteAllText(Path.Combine(_folder, "game.tmp"), "ha");

            Assert.That(_store.TryWrite("game", "new"), Is.True);

            _store.Read("game", out string text);
            Assert.That(text, Is.EqualTo("new"));
        }

        [Test]
        public void TryDelete_FileMissingFileOrMissingFolder_LeavesNothing()
        {
            Assert.That(_store.TryDelete("game"), Is.True, "no folder");
            _store.TryWrite("game", "text");

            Assert.That(_store.TryDelete("game"), Is.True);
            Assert.That(_store.TryDelete("game"), Is.True, "no file");

            Assert.That(_store.Read("game", out _), Is.EqualTo(SaveReadResult.Missing));
        }

        [Test]
        public void SaveService_OnRealFiles_KeepsDataAndRecoversFromADamagedFile()
        {
            Save(3);
            Save(4);
            File.WriteAllText(Path.Combine(_folder, "game"), "damaged");

            var save = new SaveService(_store, new TestCodec(), "game");

            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.RestoredFromBackup));
            Assert.That(save.Open<Progress>("progress", 1).Data.level, Is.EqualTo(3));
        }

        private void Save(int level)
        {
            var save = new SaveService(_store, new TestCodec(), "game");
            SaveSection<Progress> section = save.Open<Progress>("progress", 1);
            section.Data.level = level;
            section.MarkDirty();
            Assert.That(save.Flush(), Is.True);
        }
    }
}
