using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    /// <summary>What happens when the phone dies, the file breaks, or versions do not match.</summary>
    public sealed class SaveDamageTests
    {
        [Serializable]
        public sealed class Coins
        {
            public int amount;
        }

        private MemorySaveStore _store;
        private List<string> _warnings;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _warnings = new List<string>();
        }

        private SaveService Open() => new SaveService(_store, new TestCodec(), "game", _warnings.Add);

        private void Save(int amount, int version = 1)
        {
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", version, (from, json) => json);
            coins.Data.amount = amount;
            coins.MarkDirty();
            save.Flush();
        }

        private int Amount(int version = 1) => Open().Open<Coins>("coins", version).Data.amount;

        [Test]
        public void Load_FileCutShort_UsesBackupAndKeepsTheBrokenFile()
        {
            Save(10);
            Save(20);
            string broken = _store.Files["game"].Substring(0, _store.Files["game"].Length - 5);
            _store.Files["game"] = broken;

            SaveService save = Open();

            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.RestoredFromBackup));
            Assert.That(save.Open<Coins>("coins", 1).Data.amount, Is.EqualTo(10));
            Assert.That(_store.Files["game.bad"], Is.EqualTo(broken));
            Assert.That(_warnings, Is.Not.Empty);
        }

        [Test]
        public void Load_OneDigitChanged_IsNoticed()
        {
            Save(10);
            Save(20);
            _store.Files["game"] = _store.Files["game"].Replace("20", "99");

            Assert.That(Open().Loaded, Is.EqualTo(SaveLoadResult.RestoredFromBackup));
        }

        [Test]
        public void Load_MainMissingButBackupThere_UsesBackup()
        {
            Save(10);
            Save(20);
            _store.Files.Remove("game");

            Assert.That(Amount(), Is.EqualTo(10));
        }

        [TestCase("")]
        [TestCase("not a save")]
        [TestCase("MK1 00000000\n{")]
        [TestCase("MK1 ")]
        public void Load_BothFilesBroken_StartsOverWithoutThrowing(string garbage)
        {
            Save(10);
            Save(20);
            _store.Files["game"] = garbage;
            _store.Files["game.bak"] = garbage;

            SaveService save = Open();

            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.StartedOver));
            Assert.That(save.Open<Coins>("coins", 1).Data.amount, Is.EqualTo(0));
        }

        [Test]
        public void Flush_DiesWhileWriting_NextStartHasTheLastGoodSave()
        {
            Save(10);
            _store.BreakOn = "game";
            Save(20);
            _store.BreakOn = null;

            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Flush_BackupCannotBeWritten_LeavesTheMainFileAlone()
        {
            Save(10);
            string before = _store.Files["game"];
            _store.BreakOn = "game.bak";
            Save(20);

            Assert.That(_store.Files["game"], Is.EqualTo(before));
        }

        [Test]
        public void Tick_WriteFailed_TriesAgainLater()
        {
            Save(10);
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.Data.amount = 20;
            coins.MarkDirty();
            _store.BreakOn = "game";
            save.Tick(1f);
            _store.BreakOn = null;

            save.Tick(10f);

            Assert.That(Amount(), Is.EqualTo(20));
        }

        [Test]
        public void Tick_WriteKeepsFailing_WarnsOnceAndDoesNotRetryEveryFrame()
        {
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.MarkDirty();
            _store.BreakOn = "game";

            for (int i = 0; i < 600; i++) save.Tick(1f / 60f);

            Assert.That(_store.Writes.Count, Is.InRange(2, 4));
            Assert.That(_warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Open_OlderVersion_RunsEveryUpgradeStep()
        {
            Save(10, version: 1);
            var steps = new List<int>();

            SaveSection<Coins> coins = Open().Open<Coins>("coins", 3, (from, json) =>
            {
                steps.Add(from);
                return json.Replace("\"amount\":1", "\"amount\":2");
            });

            Assert.That(steps, Is.EqualTo(new[] { 1, 2 }));
            Assert.That(coins.Data.amount, Is.EqualTo(20));
        }

        [Test]
        public void Open_Upgraded_IsSavedInTheNewVersion()
        {
            Save(10, version: 1);
            SaveService save = Open();
            save.Open<Coins>("coins", 2, (from, json) => json);
            save.Flush();

            Assert.That(Amount(version: 2), Is.EqualTo(10));
        }

        [Test]
        public void Open_UpgradeThrows_LocksTheSectionAndKeepsOldData()
        {
            Save(10, version: 1);
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 2, (from, json) => throw new Exception("bug"));
            coins.Data.amount = 999;
            coins.MarkDirty();
            save.Flush();

            Assert.That(coins.IsLocked, Is.True);
            Assert.That(Amount(version: 1), Is.EqualTo(10));
        }

        [Test]
        public void Open_OlderVersionWithoutUpgrade_LocksTheSection()
        {
            Save(10, version: 1);

            Assert.That(Open().Open<Coins>("coins", 2).IsLocked, Is.True);
        }

        [Test]
        public void Open_NewerVersion_UsesDefaultsAndNeverOverwrites()
        {
            Save(10, version: 5);
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 4);
            Assert.That(coins.Data.amount, Is.EqualTo(0));
            coins.Data.amount = 1;
            coins.MarkDirty();
            save.Flush();

            Assert.That(Amount(version: 5), Is.EqualTo(10));
        }
    }
}
