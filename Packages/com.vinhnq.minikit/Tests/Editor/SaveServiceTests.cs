using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class SaveServiceTests
    {
        [Serializable]
        public sealed class Progress
        {
            public int level = 1;
            public string name = "";
            public List<int> stars = new List<int>();
        }

        [Serializable]
        public sealed class Coins
        {
            public int amount;
        }

        private MemorySaveStore _store;

        [SetUp]
        public void SetUp() => _store = new MemorySaveStore();

        private SaveService Open() => new SaveService(_store, new TestCodec(), "game");

        [Test]
        public void Open_NothingSaved_GivesDefaults()
        {
            SaveService save = Open();

            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.New));
            Assert.That(save.Open<Progress>("progress", 1).Data.level, Is.EqualTo(1));
        }

        [Test]
        public void Erase_WithAChangeWaiting_StartsNewNextTime()
        {
            SaveService save = Open();
            SaveSection<Progress> progress = save.Open<Progress>("progress", 1);
            for (int level = 2; level < 4; level++)
            {
                progress.Data.level = level;
                progress.MarkDirty();
                save.Flush();
            }

            progress.Data.level = 9;
            progress.MarkDirty();
            Assert.That(save.Erase(), Is.True);
            save.Tick(10f);
            save.Flush();

            Assert.That(_store.Files, Is.Empty);
            Assert.That(Open().Loaded, Is.EqualTo(SaveLoadResult.New));
        }

        [TestCase("game")]
        [TestCase("game.bak")]
        public void Erase_StoreRefuses_KeepsTheSaveAndKeepsSaving(string refused)
        {
            SaveService save = Open();
            SaveSection<Progress> progress = save.Open<Progress>("progress", 1);
            for (int level = 2; level < 4; level++)
            {
                progress.Data.level = level;
                progress.MarkDirty();
                save.Flush();
            }

            _store.BreakOnDelete.Add(refused);
            Assert.That(save.Erase(), Is.False);
            Assert.That(Open().Open<Progress>("progress", 1).Data.level, Is.EqualTo(3));

            progress.Data.level = 4;
            progress.MarkDirty();
            Assert.That(save.Flush(), Is.True);

            Assert.That(Open().Open<Progress>("progress", 1).Data.level, Is.EqualTo(4));
            Assert.That(_store.Files, Contains.Key("game.bak"));
        }

        [TestCase("game")]
        [TestCase("game.bak")]
        public void Erase_OnlyTheBackupIsGoodAndStoreRefuses_KeepsThatBackup(string refused)
        {
            SaveService save = Open();
            SaveSection<Progress> progress = save.Open<Progress>("progress", 1);
            for (int level = 2; level < 4; level++)
            {
                progress.Data.level = level;
                progress.MarkDirty();
                save.Flush();
            }

            _store.Files["game"] = "damaged";
            save = Open();
            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.RestoredFromBackup));

            _store.BreakOnDelete.Add(refused);
            Assert.That(save.Erase(), Is.False);

            Assert.That(Open().Open<Progress>("progress", 1).Data.level, Is.EqualTo(2));
        }

        [Test]
        public void Flush_ThenReopen_GivesSameData()
        {
            SaveService save = Open();
            SaveSection<Progress> progress = save.Open<Progress>("progress", 1);
            progress.Data.level = 12;
            progress.Data.name = "Đá \"bào\"\n";
            progress.Data.stars.AddRange(new[] { 3, 2, 1 });
            progress.MarkDirty();
            Assert.That(save.Flush(), Is.True);

            SaveService again = Open();
            Progress loaded = again.Open<Progress>("progress", 1).Data;

            Assert.That(again.Loaded, Is.EqualTo(SaveLoadResult.Loaded));
            Assert.That(loaded.level, Is.EqualTo(12));
            Assert.That(loaded.name, Is.EqualTo("Đá \"bào\"\n"));
            Assert.That(loaded.stars, Is.EqualTo(new[] { 3, 2, 1 }));
        }

        [Test]
        public void Flush_OneSectionChanged_KeepsTheOthers()
        {
            SaveService save = Open();
            Set(save.Open<Progress>("progress", 1), p => p.level = 5);
            Set(save.Open<Coins>("coins", 1), c => c.amount = 100);
            save.Flush();

            // This run never opens "progress", like a game version without that module.
            SaveService second = Open();
            Set(second.Open<Coins>("coins", 1), c => c.amount = 70);
            second.Flush();

            SaveService third = Open();
            Assert.That(third.Open<Progress>("progress", 1).Data.level, Is.EqualTo(5));
            Assert.That(third.Open<Coins>("coins", 1).Data.amount, Is.EqualTo(70));
        }

        [Test]
        public void Tick_ManyChanges_WritesOnceAfterTheDelay()
        {
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);

            for (int i = 0; i < 10; i++)
            {
                Set(coins, c => c.amount++);
                save.Tick(0.04f);
            }
            Assert.That(MainWrites, Is.EqualTo(0));

            save.Tick(0.2f);
            save.Tick(5f);

            Assert.That(MainWrites, Is.EqualTo(1));
            Assert.That(Open().Open<Coins>("coins", 1).Data.amount, Is.EqualTo(10));
        }

        [Test]
        public void Tick_ChangesNeverStop_StillWrites()
        {
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);

            for (int i = 0; i < 60; i++)
            {
                Set(coins, c => c.amount++);
                save.Tick(0.05f);
            }

            Assert.That(MainWrites, Is.GreaterThanOrEqualTo(4));
        }

        [Test]
        public void Flush_NothingChanged_DoesNotWrite()
        {
            SaveService save = Open();
            save.Open<Coins>("coins", 1);

            Assert.That(save.Flush(), Is.True);
            Assert.That(_store.Writes, Is.Empty);
        }

        [Test]
        public void Open_SameKeyTwice_Throws()
        {
            SaveService save = Open();
            save.Open<Coins>("coins", 1);

            Assert.Throws<InvalidOperationException>(() => save.Open<Coins>("coins", 1));
        }

        private int MainWrites => _store.Writes.Count(name => name == "game");

        private static void Set<T>(SaveSection<T> section, Action<T> change) where T : class, new()
        {
            change(section.Data);
            section.MarkDirty();
        }
    }
}
