using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    /// <summary>Two copies of the game on one save, and what the game can tell the player about saving.</summary>
    public sealed class SaveConflictTests
    {
        [Serializable]
        public sealed class Coins
        {
            public int amount;
        }

        /// <summary>One browser tab: its own service on the shared storage.</summary>
        private sealed class Tab
        {
            public readonly SaveService Save;
            private readonly SaveSection<Coins> _coins;

            public Tab(ISaveStore store, Action<string> warn)
            {
                Save = new SaveService(store, new TestCodec(), "game", warn);
                _coins = Save.Open<Coins>("coins", 1);
            }

            public int Amount => _coins.Data.amount;

            public void Change(int amount)
            {
                _coins.Data.amount = amount;
                _coins.MarkDirty();
            }

            public bool SaveAmount(int amount)
            {
                Change(amount);
                return Save.Flush();
            }
        }

        private MemorySaveStore _store;
        private List<string> _warnings;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _warnings = new List<string>();
        }

        private Tab OpenTab() => new Tab(_store, _warnings.Add);

        [Test]
        public void Flush_AnotherTabSavedSince_KeepsItsSave()
        {
            OpenTab().SaveAmount(10);
            Tab first = OpenTab(), second = OpenTab();
            first.SaveAmount(30);
            string backup = _store.Files["game.bak"];

            Assert.That(second.SaveAmount(11), Is.False);

            Assert.That(OpenTab().Amount, Is.EqualTo(30));
            Assert.That(_store.Files["game.bak"], Is.EqualTo(backup));
            Assert.That(second.Save.Status, Is.EqualTo(SaveStatus.ChangedElsewhere));
            Assert.That(first.Save.Status, Is.EqualTo(SaveStatus.Working));
        }

        [Test]
        public void Flush_NewGameButAnotherTabSavedFirst_KeepsItsSave()
        {
            Tab first = OpenTab(), second = OpenTab();
            first.SaveAmount(30);

            second.SaveAmount(1);

            Assert.That(OpenTab().Amount, Is.EqualTo(30));
        }

        [Test]
        public void Tick_AfterAnotherTabSaved_WarnsOnceAndNeverWritesAgain()
        {
            Tab first = OpenTab(), second = OpenTab();
            first.SaveAmount(30);
            _store.Writes.Clear();

            for (int i = 0; i < 1200; i++)
            {
                second.Change(i);
                second.Save.Tick(1f / 60f);
            }

            Assert.That(_store.Writes, Is.Empty);
            Assert.That(_warnings, Has.Count.EqualTo(1));
        }

        [Test]
        public void Flush_SameTabManyTimes_IsNotTakenForAnotherTab()
        {
            Tab tab = OpenTab();

            for (int i = 1; i <= 5; i++) Assert.That(tab.SaveAmount(i), Is.True);

            Assert.That(OpenTab().Amount, Is.EqualTo(5));
        }

        // Only a whole save proves another writer. Damage does not, and must not stop the saving.
        [Test]
        public void Flush_MainDamagedWhileRunning_SavesOverIt()
        {
            Tab tab = OpenTab();
            tab.SaveAmount(10);
            _store.Files["game"] = "broken";

            Assert.That(tab.SaveAmount(20), Is.True);

            Assert.That(OpenTab().Amount, Is.EqualTo(20));
        }

        [Test]
        public void Flush_MainRemovedWhileRunning_WritesItAgain()
        {
            Tab tab = OpenTab();
            tab.SaveAmount(10);
            tab.SaveAmount(20);
            _store.Files.Remove("game");

            Assert.That(tab.SaveAmount(20), Is.True);

            Assert.That(OpenTab().Save.Loaded, Is.EqualTo(SaveLoadResult.Loaded));
            Assert.That(OpenTab().Amount, Is.EqualTo(20));
        }

        [Test]
        public void Flush_AnotherTabRunsANewerGameWithANewerFormat_KeepsItsSave()
        {
            Tab tab = OpenTab();
            tab.SaveAmount(10);
            string newer = _store.Files["game"] = _store.Files["game"].Replace("MK1 ", "MK2 ");

            Assert.That(tab.SaveAmount(11), Is.False);

            Assert.That(_store.Files["game"], Is.EqualTo(newer));
        }

        [Test]
        public void Flush_AnotherTabErasedTheSave_DoesNotBringItBack()
        {
            OpenTab().SaveAmount(10);
            Tab first = OpenTab(), second = OpenTab();
            second.Save.Erase();

            Assert.That(first.SaveAmount(11), Is.False);

            Assert.That(OpenTab().Save.Loaded, Is.EqualTo(SaveLoadResult.New));
            Assert.That(first.Save.Status, Is.EqualTo(SaveStatus.ChangedElsewhere));
        }

        [Test]
        public void Flush_MainCannotBeChecked_LeavesItAloneAndTriesAgain()
        {
            Tab tab = OpenTab();
            tab.SaveAmount(10);
            string main = _store.Files["game"];
            _store.FailedReads["game"] = 100;

            Assert.That(tab.SaveAmount(20), Is.False);
            Assert.That(_store.Files["game"], Is.EqualTo(main));
            Assert.That(tab.Save.Status, Is.EqualTo(SaveStatus.Failing));

            _store.FailedReads.Clear();
            tab.Save.Tick(10f);
            Assert.That(OpenTab().Amount, Is.EqualTo(20));
        }

        [Test]
        public void Status_WriteFails_IsFailingUntilOneWorks()
        {
            Tab tab = OpenTab();
            Assert.That(tab.Save.Status, Is.EqualTo(SaveStatus.Working));

            _store.BreakOnWrite.Add("game");
            tab.SaveAmount(10);
            Assert.That(tab.Save.Status, Is.EqualTo(SaveStatus.Failing));

            _store.BreakOnWrite.Clear();
            tab.Save.Tick(10f);
            Assert.That(tab.Save.Status, Is.EqualTo(SaveStatus.Working));
            Assert.That(OpenTab().Amount, Is.EqualTo(10));
        }

        [Test]
        public void StatusChanged_FailsTwiceThenWorks_IsRaisedOncePerChange()
        {
            Tab tab = OpenTab();
            var seen = new List<SaveStatus>();
            tab.Save.StatusChanged += () => seen.Add(tab.Save.Status);

            _store.BreakOnWrite.Add("game");
            tab.SaveAmount(10);
            tab.Save.Flush();
            _store.BreakOnWrite.Clear();
            tab.Save.Flush();
            tab.SaveAmount(20);

            Assert.That(seen, Is.EqualTo(new[] { SaveStatus.Failing, SaveStatus.Working }));
        }

        [Test]
        public void Status_SaveCannotBeRead_IsOff()
        {
            OpenTab().SaveAmount(10);
            _store.FailedReads["game"] = 100;

            Assert.That(OpenTab().Save.Status, Is.EqualTo(SaveStatus.Off));
        }
    }
}
