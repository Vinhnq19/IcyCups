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
            _store.BreakOnWrite.Add("game");
            Save(20);
            _store.BreakOnWrite.Clear();

            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Flush_BackupCannotBeWritten_LeavesTheMainFileAlone()
        {
            Save(10);
            string before = _store.Files["game"];
            _store.BreakOnWrite.Add("game.bak");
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
            _store.BreakOnWrite.Add("game");
            save.Tick(1f);
            _store.BreakOnWrite.Clear();

            save.Tick(10f);

            Assert.That(Amount(), Is.EqualTo(20));
        }

        [Test]
        public void Tick_WriteKeepsFailing_WarnsOnceAndDoesNotRetryEveryFrame()
        {
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.MarkDirty();
            _store.BreakOnWrite.Add("game");

            for (int i = 0; i < 600; i++) save.Tick(1f / 60f);

            Assert.That(_store.Writes.Count, Is.InRange(2, 4));
            Assert.That(_warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Flush_MainThenBackupWritesFail_OneGoodCopyIsLeft()
        {
            Save(10);
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.Data.amount = 20;
            coins.MarkDirty();
            _store.BreakOnWrite.Add("game");
            save.Flush();

            _store.BreakOnWrite.Add("game.bak");
            save.Flush();

            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Flush_AfterRestore_DoesNotRiskTheOnlyGoodCopy()
        {
            Save(10);
            Save(20);
            _store.Files["game"] = "broken";
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.MarkDirty();
            _store.BreakOnWrite.Add("game.bak");
            _store.BreakOnWrite.Add("game");
            save.Flush();

            Assert.That(Amount(), Is.EqualTo(10));
        }

        // Whatever order writes fail in, a save that once succeeded is never lost.
        [Test]
        public void Flush_WritesFailAtRandom_NeverLosesASavedValue()
        {
            for (uint seed = 1; seed <= 2000; seed++)
            {
                var random = new SeededRandom(seed);
                _store = new MemorySaveStore();
                int amount = 0, saved = 0;

                for (int run = 0; run < 5; run++)
                {
                    _store.BreakOnWrite.Clear();
                    SaveService save = Open();
                    SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
                    Assert.That(coins.Data.amount, Is.InRange(saved, amount), $"seed {seed}, run {run}");

                    for (int change = random.Range(1, 5); change > 0; change--)
                    {
                        _store.BreakOnWrite.Clear();
                        if (random.Range(0, 3) == 0) _store.BreakOnWrite.Add("game");
                        if (random.Range(0, 3) == 0) _store.BreakOnWrite.Add("game.bak");
                        coins.Data.amount = ++amount;
                        coins.MarkDirty();
                        if (save.Flush()) saved = amount;
                    }
                }
            }
        }

        [Test]
        public void Load_ReadFailsOnce_TriesAgain()
        {
            Save(10);
            Save(20);
            _store.FailedReads["game"] = 1;

            Assert.That(Amount(), Is.EqualTo(20));
        }

        [TestCase("game")]
        [TestCase("game.bak")]
        public void Load_ReadKeepsFailing_NeverWrites(string unreadable)
        {
            Save(10);
            Save(20);
            if (unreadable == "game.bak") _store.Files["game"] = "broken";
            _store.FailedReads[unreadable] = 100;
            string main = _store.Files["game"], backup = _store.Files["game.bak"];

            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.Data.amount = 1;
            coins.MarkDirty();
            save.Flush();

            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.Unreadable));
            Assert.That(coins.IsLocked, Is.True);
            Assert.That(_store.Files["game"], Is.EqualTo(main));
            Assert.That(_store.Files["game.bak"], Is.EqualTo(backup));
            Assert.That(_warnings, Is.Not.Empty);
        }

        [Test]
        public void Load_BothFilesBroken_KeepsBothBrokenCopies()
        {
            _store.Files["game"] = "broken main";
            _store.Files["game.bak"] = "broken backup";

            Open();

            Assert.That(_store.Files["game.bad"], Is.EqualTo("broken main"));
            Assert.That(_store.Files["game.bak.bad"], Is.EqualTo("broken backup"));
        }

        [Test]
        public void Load_BrokenCopyCannotBeKept_DoesNotClaimItWas()
        {
            _store.Files["game"] = "broken";
            _store.BreakOnWrite.Add("game.bad");

            Open();

            Assert.That(_warnings, Has.Count.EqualTo(1));
            Assert.That(_warnings[0], Does.Contain("could not be kept"));
        }

        // A full disk: the damaged file is all that is left of the player's progress, so it must stay.
        [TestCase("game.bad")]
        [TestCase("game.bak.bad")]
        public void Load_BothDamagedAndACopyCannotBeKept_NeverWrites(string refused)
        {
            _store.Files["game"] = "broken main";
            _store.Files["game.bak"] = "broken backup";
            _store.BreakOnWrite.Add(refused);

            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            for (int i = 1; i <= 2; i++)
            {
                coins.Data.amount = i;
                coins.MarkDirty();
                save.Flush();
            }

            Assert.That(_store.Files["game"], Is.EqualTo("broken main"));
            Assert.That(_store.Files["game.bak"], Is.EqualTo("broken backup"));
            Assert.That(save.Loaded, Is.EqualTo(SaveLoadResult.Unreadable));
            Assert.That(save.Status, Is.EqualTo(SaveStatus.Off));
            Assert.That(coins.IsLocked, Is.True);
        }

        // The checksum covers the body only, so this is exactly what a later format with the same first line looks like.
        private static string InNewerFormat(string file) => file.Replace("MK1 ", "MK2 ");

        [TestCase("game")]
        [TestCase("game.bak")]
        public void Load_FileInANewerFormat_NeverWrites(string newer)
        {
            Save(10);
            Save(20);
            _store.Files[newer] = InNewerFormat(_store.Files[newer]);
            if (newer == "game.bak") _store.Files["game"] = "broken";
            string main = _store.Files["game"], backup = _store.Files["game.bak"];

            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.Data.amount = 1;
            coins.MarkDirty();
            save.Flush();

            Assert.That(save.Status, Is.EqualTo(SaveStatus.Off));
            Assert.That(_store.Files["game"], Is.EqualTo(main));
            Assert.That(_store.Files["game.bak"], Is.EqualTo(backup));
            Assert.That(_warnings, Has.Count.EqualTo(1));
        }

        [Test]
        public void Load_LooksNewerButIsDamaged_UsesTheBackup()
        {
            Save(10);
            Save(20);
            _store.Files["game"] = InNewerFormat(_store.Files["game"]).Replace("20", "99");

            Assert.That(Amount(), Is.EqualTo(10));
        }

        [TestCase("MK0 ")]
        [TestCase("MKx ")]
        public void Load_FormatIsNoKnownNumber_CountsAsDamage(string mark)
        {
            Save(10);
            Save(20);
            _store.Files["game"] = _store.Files["game"].Replace("MK1 ", mark);

            Assert.That(Open().Loaded, Is.EqualTo(SaveLoadResult.RestoredFromBackup));
        }

        [Test]
        public void Erase_MainInANewerFormat_DeletesItLast()
        {
            Save(10);
            Save(20);
            string main = _store.Files["game"] = InNewerFormat(_store.Files["game"]);
            _store.BreakOnDelete.Add("game.bak");

            Assert.That(Open().Erase(), Is.False);

            Assert.That(_store.Files["game"], Is.EqualTo(main));
        }

        [Test]
        public void Load_RestoredButTheBrokenCopyCannotBeKept_StillSaves()
        {
            Save(10);
            Save(20);
            _store.Files["game"] = "broken";
            _store.BreakOnWrite.Add("game.bad");

            Save(30);

            Assert.That(Amount(), Is.EqualTo(30));
        }

        [Test]
        public void Load_DamagedTwice_KeepsBothBrokenCopies()
        {
            _store.Files["game"] = "first";
            Save(10);
            _store.Files["game"] = "second";

            Open();

            Assert.That(_store.Files["game.bad"], Is.EqualTo("first"));
            Assert.That(_store.Files["game.bad2"], Is.EqualTo("second"));
        }

        [Test]
        public void Load_SameDamageAtEveryStart_IsKeptOnce()
        {
            _store.Files["game"] = "broken";

            Open();
            Open();

            Assert.That(_store.Writes, Is.EqualTo(new[] { "game.bad" }));
        }

        [Test]
        public void Load_DamagedManyTimes_KeepsTheFirstAndTheLatestInThreeFiles()
        {
            for (int i = 1; i <= 6; i++)
            {
                _store.Files["game"] = $"broken {i}";
                Open();
            }

            Assert.That(_store.Files["game.bad"], Is.EqualTo("broken 1"));
            Assert.That(_store.Files["game.bad3"], Is.EqualTo("broken 6"));
            Assert.That(_store.Files, Has.Count.EqualTo(4));
        }

        [Test]
        public void Erase_MainUnreadableAndCannotBeDeleted_KeepsTheGoodBackup()
        {
            Save(10);
            Save(20);
            _store.Files["game"] = "broken";
            _store.FailedReads["game"] = 100;
            _store.BreakOnDelete.Add("game");

            Assert.That(Open().Erase(), Is.False);

            _store.FailedReads.Clear();
            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Erase_MainUnreadableAndBackupDamaged_DeletesTheMainLast()
        {
            Save(10);
            _store.Files["game.bak"] = "broken";
            _store.FailedReads["game"] = 100;
            _store.BreakOnDelete.Add("game.bak");

            Assert.That(Open().Erase(), Is.False);

            _store.FailedReads.Clear();
            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Erase_BackupWasUsedButCannotBeReadNow_StillDeletesItLast()
        {
            Save(10);
            Save(20);
            _store.Files["game"] = "broken";
            SaveService save = Open();
            _store.FailedReads["game.bak"] = 100;
            _store.BreakOnDelete.Add("game");

            Assert.That(save.Erase(), Is.False);

            _store.FailedReads.Clear();
            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Erase_MainUnreadable_DeletesBoth()
        {
            Save(10);
            Save(20);
            _store.FailedReads["game"] = 100;

            Assert.That(Open().Erase(), Is.True);

            _store.FailedReads.Clear();
            Assert.That(Open().Loaded, Is.EqualTo(SaveLoadResult.New));
        }

        // The backup was current when the erase took it away, so the next save must not count on it.
        [Test]
        public void Flush_AfterAnEraseThatOnlyTookTheBackup_MakesANewBackupFirst()
        {
            Save(10);
            string main = _store.Files["game"];
            SaveService save = Open();
            SaveSection<Coins> coins = save.Open<Coins>("coins", 1);
            coins.Data.amount = 20;
            coins.MarkDirty();
            _store.BreakOnWrite.Add("game");
            save.Flush();
            _store.Files["game"] = main; // a real file store leaves the old file whole
            _store.BreakOnDelete.Add("game");
            Assert.That(save.Erase(), Is.False);

            save.Flush();

            Assert.That(Amount(), Is.EqualTo(10));
        }

        [Test]
        public void Tick_OneSectionCannotBeEncoded_SavesTheOthersAndDoesNotThrowEveryFrame()
        {
            var codec = new PickyCodec();
            var save = new SaveService(_store, codec, "game", _warnings.Add);
            SaveSection<Coins> good = save.Open<Coins>("good", 1);
            SaveSection<Coins> bad = save.Open<Coins>("bad", 1);
            good.Data.amount = 7;
            bad.Data.amount = PickyCodec.Refused;
            bad.MarkDirty();
            good.MarkDirty();

            for (int i = 0; i < 600; i++) save.Tick(1f / 60f);

            Assert.That(Open().Open<Coins>("good", 1).Data.amount, Is.EqualTo(7));
            Assert.That(codec.Refusals, Is.InRange(2, 4));
            Assert.That(_warnings, Has.Count.EqualTo(1));

            bad.Data.amount = 8;
            Assert.That(save.Flush(), Is.True);
            Assert.That(Open().Open<Coins>("bad", 1).Data.amount, Is.EqualTo(8));
        }

        private sealed class PickyCodec : ISaveCodec
        {
            public const int Refused = -1;

            private readonly TestCodec _inner = new TestCodec();

            public int Refusals { get; private set; }

            public string Encode<T>(T value) where T : class
            {
                if (value is Coins coins && coins.amount == Refused)
                {
                    Refusals++;
                    throw new Exception("cannot encode");
                }

                return _inner.Encode(value);
            }

            public T Decode<T>(string text) where T : class => _inner.Decode<T>(text);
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
