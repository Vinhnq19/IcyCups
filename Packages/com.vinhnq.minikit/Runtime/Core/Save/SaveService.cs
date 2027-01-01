using System;
using System.Collections.Generic;

namespace MiniKit.Core
{
    /// <summary>
    /// Keeps every section in one file, with the last good save beside it as a backup,
    /// so there is always one complete copy on the device.
    /// </summary>
    public sealed class SaveService : ISave
    {
        private const float WriteDelaySeconds = 0.5f;
        private const float RetryDelaySeconds = 5f;
        private const int ReadAttempts = 3;
        private const int MostBrokenCopies = 3;

        private readonly ISaveStore _store;
        private readonly ISaveCodec _codec;
        private readonly Action<string> _warn;
        private readonly string _name;
        private readonly SaveFile _file;
        private readonly HashSet<string> _opened = new HashSet<string>();
        private readonly Dictionary<string, Action> _changed = new Dictionary<string, Action>();

        private string _lastGood;
        private bool _backupIsCurrent;
        private float _untilWrite;
        private bool _dirty;
        private bool _erased;

        /// <param name="name">Must be unique to the game: on itch.io several games can share one browser storage.</param>
        public SaveService(ISaveStore store, ISaveCodec codec, string name, Action<string> warn = null)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _codec = codec ?? throw new ArgumentNullException(nameof(codec));
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("A save needs a name.", nameof(name));
            _name = name;
            _warn = warn;
            _file = Load();
        }

        public SaveLoadResult Loaded { get; private set; }

        public SaveStatus Status { get; private set; }

        public event Action StatusChanged;

        private string BackupName => _name + ".bak";

        public SaveSection<T> Open<T>(string key, int version, Func<int, string, string> upgrade = null) where T : class, new()
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("A section needs a key.", nameof(key));
            if (!_opened.Add(key)) throw new InvalidOperationException($"Save section '{key}' is already open.");

            if (Loaded == SaveLoadResult.Unreadable) return new SaveSection<T>(new T(), true, null);

            SaveEntry entry = _file.entries.Find(e => e.key == key);
            if (entry == null) return Section(new T(), key, version);

            if (entry.version > version)
            {
                _warn?.Invoke($"Save section '{key}' is version {entry.version}, this game knows {version}. It is left alone.");
                return new SaveSection<T>(new T(), true, null);
            }

            try
            {
                string json = entry.data;
                for (int from = entry.version; from < version; from++)
                {
                    if (upgrade == null) throw new InvalidOperationException("there is no upgrade for it");
                    json = upgrade(from, json);
                }

                T data = _codec.Decode<T>(json) ?? throw new FormatException("it holds no data");
                SaveSection<T> section = Section(data, key, version);
                if (entry.version < version) section.MarkDirty();
                return section;
            }
            // Upgrades and codecs can throw anything, and none of it may cost the player their save.
            catch (Exception error)
            {
                _warn?.Invoke($"Save section '{key}' version {entry.version} cannot be read: {error.Message}. It is left alone.");
                return new SaveSection<T>(new T(), true, null);
            }
        }

        /// <summary>Call once per frame.</summary>
        public void Tick(float deltaSeconds)
        {
            if (!_dirty || _erased) return;
            _untilWrite -= deltaSeconds;
            if (_untilWrite <= 0f) Flush();
        }

        public bool Flush()
        {
            if (!_dirty || _erased) return true;
            if (Status == SaveStatus.ChangedElsewhere) return false;

            string problem = EncodeChanges();
            SaveReadResult mainRead = Read(_name, out string main);
            if (IsFromAnotherCopy(main) || (mainRead == SaveReadResult.Missing && IsErasedByAnotherCopy()))
            {
                _warn?.Invoke("Another copy of the game saved or erased in the meantime. This one saves nothing more until it starts again.");
                SetStatus(SaveStatus.ChangedElsewhere);
                return false;
            }

            // Without knowing what is there, a write could replace the newer save of another copy.
            if (mainRead == SaveReadResult.Failed || !TryWriteFile(main)) problem = "it could not be written";
            if (problem != null)
            {
                _untilWrite = RetryDelaySeconds;
                if (Status != SaveStatus.Failing) _warn?.Invoke($"Not everything was saved: {problem}. Trying again every few seconds.");
                SetStatus(SaveStatus.Failing);
                return false;
            }

            _dirty = false;
            SetStatus(SaveStatus.Working);
            return true;
        }

        /// <summary>
        /// Deletes the save and its backup. After that nothing is written, because the open sections still hold
        /// the old data: the game has to start again. False when it did not work, and the game can go on.
        /// </summary>
        public bool Erase()
        {
            // The good copy goes last, so a refusal in between never leaves just a damaged file. Looks at the files
            // again, because a main file that could not be read at the start says nothing about the backup.
            bool mainGoesFirst = !IsGood(_name) && (_backupIsCurrent || IsGood(BackupName));
            if (!mainGoesFirst && !TryDeleteBackup()) return false;
            if (!_store.TryDelete(_name)) return false;
            if (mainGoesFirst && !TryDeleteBackup()) return false;
            _erased = true;
            return true;
        }

        private bool TryDeleteBackup()
        {
            if (!_store.TryDelete(BackupName)) return false;
            _backupIsCurrent = false;
            return true;
        }

        private bool IsGood(string name) => Read(name, out string text) == SaveReadResult.Found && IsWhole(text);

        private bool IsWhole(string text) => SaveEnvelope.IsNewer(text) || TryParse(text, out _);

        /// <summary>
        /// True for a whole save that this service did not write. Damage proves nothing: it can be our own failed write.
        /// Two browser tabs that write in the same instant can still miss each other, the browser offers no lock for that.
        /// </summary>
        private bool IsFromAnotherCopy(string main) => main != null && main != _lastGood && IsWhole(main);

        /// <summary>Called when the main file is missing. With the backup gone too it was no accident, so the save must not come back.</summary>
        private bool IsErasedByAnotherCopy() => _lastGood != null && Read(BackupName, out _) == SaveReadResult.Missing;

        private void SetStatus(SaveStatus status)
        {
            if (Status == status) return;
            Status = status;
            StatusChanged?.Invoke();
        }

        /// <summary>Returns what went wrong, or null. One section that cannot be encoded must not stop the others.</summary>
        private string EncodeChanges()
        {
            string problem = null;
            foreach (string key in new List<string>(_changed.Keys))
            {
                try
                {
                    _changed[key]();
                    _changed.Remove(key);
                }
                catch (Exception error)
                {
                    problem = $"section '{key}' failed with {error.Message}";
                }
            }

            return problem;
        }

        /// <param name="main">What the main file holds now, null when it is missing.</param>
        private bool TryWriteFile(string main)
        {
            string text = SaveEnvelope.Wrap(_codec.Encode(_file));
            if (text == main) return true;

            // At every moment one of the two files is complete: the main file is only touched once the backup
            // holds the last good save, and a backup that already holds it is not touched at all.
            if (_lastGood != null && !_backupIsCurrent)
            {
                if (!_store.TryWrite(BackupName, _lastGood)) return false;
                _backupIsCurrent = true;
            }

            if (!_store.TryWrite(_name, text)) return false;
            _lastGood = text;
            _backupIsCurrent = false;
            return true;
        }

        private SaveSection<T> Section<T>(T data, string key, int version) where T : class, new() =>
            new SaveSection<T>(data, false, () =>
            {
                // Encoding waits until the write, so ten changes in a row cost one.
                _changed[key] = () => Store(key, version, _codec.Encode(data));
                if (_dirty) return;
                _dirty = true;
                _untilWrite = WriteDelaySeconds;
            });

        private void Store(string key, int version, string json)
        {
            SaveEntry entry = _file.entries.Find(e => e.key == key);
            if (entry == null) _file.entries.Add(entry = new SaveEntry { key = key });
            entry.version = version;
            entry.data = json;
        }

        private SaveFile Load()
        {
            SaveReadResult mainRead = Read(_name, out string main);
            if (mainRead == SaveReadResult.Failed) return Unusable($"'{_name}' could not be read");
            if (SaveEnvelope.IsNewer(main)) return Unusable($"'{_name}' is from a newer version of the game");
            if (mainRead == SaveReadResult.Found && TryParse(main, out SaveFile file))
            {
                _lastGood = main;
                Loaded = SaveLoadResult.Loaded;
                return file;
            }

            SaveReadResult backupRead = Read(BackupName, out string backup);
            if (backupRead == SaveReadResult.Failed) return Unusable($"'{BackupName}' could not be read");
            if (SaveEnvelope.IsNewer(backup)) return Unusable($"'{BackupName}' is from a newer version of the game");
            bool isKept = mainRead != SaveReadResult.Found || TryKeepBroken(_name, main);
            if (backupRead == SaveReadResult.Found && TryParse(backup, out file))
            {
                _lastGood = backup;
                _backupIsCurrent = true;
                Loaded = SaveLoadResult.RestoredFromBackup;
                return file;
            }

            if (backupRead == SaveReadResult.Found) isKept &= TryKeepBroken(BackupName, backup);
            // The damaged files are all that is left of the player's progress. Saving would replace them.
            if (!isKept) return Unusable(null);

            bool hadSave = mainRead == SaveReadResult.Found || backupRead == SaveReadResult.Found;
            Loaded = hadSave ? SaveLoadResult.StartedOver : SaveLoadResult.New;
            return new SaveFile();
        }

        private SaveReadResult Read(string name, out string text)
        {
            SaveReadResult result = SaveReadResult.Failed;
            text = null;
            for (int i = 0; i < ReadAttempts && result == SaveReadResult.Failed; i++) result = _store.Read(name, out text);
            return result;
        }

        /// <param name="why">Null when the player's log already says it.</param>
        private SaveFile Unusable(string why)
        {
            if (why != null) _warn?.Invoke($"{why}. Nothing will be saved until the game starts again.");
            Loaded = SaveLoadResult.Unreadable;
            Status = SaveStatus.Off;
            return new SaveFile();
        }

        /// <summary>
        /// Copies go to .bad, .bad2 and .bad3, each damage once. When all are taken only the last one is replaced:
        /// the first damage is the one that explains the rest, and the browser's storage is small.
        /// </summary>
        private bool TryKeepBroken(string name, string text)
        {
            string copy = null;
            for (int i = 1; i <= MostBrokenCopies; i++)
            {
                copy = name + ".bad" + (i == 1 ? "" : i.ToString());
                SaveReadResult there = Read(copy, out string kept);
                if (there == SaveReadResult.Found && kept == text) return true;
                if (there == SaveReadResult.Missing) break;
            }

            bool isKept = _store.TryWrite(copy, text);
            _warn?.Invoke(isKept ? $"'{name}' is damaged. A copy is kept as '{copy}'."
                                 : $"'{name}' is damaged, and a copy could not be kept.");
            return isKept;
        }

        private bool TryParse(string text, out SaveFile file)
        {
            file = null;
            if (!SaveEnvelope.TryUnwrap(text, out string body)) return false;
            try
            {
                file = _codec.Decode<SaveFile>(body);
            }
            catch (Exception)
            {
                return false;
            }

            return file?.entries != null;
        }
    }
}
