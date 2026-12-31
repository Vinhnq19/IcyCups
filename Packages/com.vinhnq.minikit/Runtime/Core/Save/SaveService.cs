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
        private bool _failing;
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

            string problem = EncodeChanges();
            if (!TryWriteFile()) problem = "it could not be written";
            if (problem != null)
            {
                _untilWrite = RetryDelaySeconds;
                if (!_failing) _warn?.Invoke($"Not everything was saved: {problem}. Trying again every few seconds.");
                _failing = true;
                return false;
            }

            _dirty = false;
            _failing = false;
            return true;
        }

        /// <summary>
        /// Deletes the save and its backup. After that nothing is written, because the open sections still hold
        /// the old data: the game has to start again. False when it did not work, and the game can go on.
        /// </summary>
        public bool Erase()
        {
            // The only good copy goes last, so a refusal in between never leaves just a damaged file.
            if (!_store.TryDelete(_backupIsCurrent ? _name : BackupName)) return false;
            if (!_store.TryDelete(_backupIsCurrent ? BackupName : _name)) return false;
            _erased = true;
            return true;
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

        private bool TryWriteFile()
        {
            string text = SaveEnvelope.Wrap(_codec.Encode(_file));
            if (text == _lastGood && !_backupIsCurrent) return true;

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
            if (mainRead == SaveReadResult.Failed) return Unreadable(_name);
            if (mainRead == SaveReadResult.Found && TryParse(main, out SaveFile file))
            {
                Loaded = SaveLoadResult.Loaded;
                return file;
            }

            SaveReadResult backupRead = Read(BackupName, out string backup);
            if (backupRead == SaveReadResult.Failed) return Unreadable(BackupName);
            if (mainRead == SaveReadResult.Found) KeepBroken(_name, main);
            if (backupRead == SaveReadResult.Found && TryParse(backup, out file))
            {
                _backupIsCurrent = true;
                Loaded = SaveLoadResult.RestoredFromBackup;
                return file;
            }

            if (backupRead == SaveReadResult.Found) KeepBroken(BackupName, backup);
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

        private SaveFile Unreadable(string name)
        {
            _warn?.Invoke($"'{name}' could not be read. Nothing will be saved until the game starts again.");
            Loaded = SaveLoadResult.Unreadable;
            return new SaveFile();
        }

        private void KeepBroken(string name, string text)
        {
            bool kept = _store.TryWrite(name + ".bad", text);
            _warn?.Invoke(kept ? $"'{name}' is damaged. A copy is kept as '{name}.bad'."
                               : $"'{name}' is damaged, and a copy could not be kept.");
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

            if (file?.entries == null) return false;
            _lastGood = text;
            return true;
        }
    }
}
