using System;
using System.Collections.Generic;

namespace MiniKit.Core
{
    /// <summary>
    /// Keeps every section in one file. Before each write the last good save becomes the backup,
    /// so there is always one complete copy on the device.
    /// </summary>
    public sealed class SaveService : ISave
    {
        private const float WriteDelaySeconds = 0.5f;
        private const float RetryDelaySeconds = 5f;

        private readonly ISaveStore _store;
        private readonly ISaveCodec _codec;
        private readonly Action<string> _warn;
        private readonly string _name;
        private readonly SaveFile _file;
        private readonly HashSet<string> _opened = new HashSet<string>();
        private readonly Dictionary<string, Action> _changed = new Dictionary<string, Action>();

        private string _lastGood;
        private float _untilWrite;
        private bool _dirty;
        private bool _failing;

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
            if (!_dirty) return;
            _untilWrite -= deltaSeconds;
            if (_untilWrite <= 0f) Flush();
        }

        public bool Flush()
        {
            if (!_dirty) return true;

            foreach (Action encode in _changed.Values) encode();
            _changed.Clear();

            string text = SaveEnvelope.Wrap(_codec.Encode(_file));
            // Never touch the main file unless the backup is safe.
            if ((_lastGood != null && !_store.TryWrite(BackupName, _lastGood)) || !_store.TryWrite(_name, text))
            {
                _untilWrite = RetryDelaySeconds;
                if (!_failing) _warn?.Invoke("The save could not be written. Trying again every few seconds.");
                _failing = true;
                return false;
            }

            _lastGood = text;
            _dirty = false;
            _failing = false;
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
            bool hasMain = _store.TryRead(_name, out string main);
            if (hasMain && TryParse(main, out SaveFile file))
            {
                Loaded = SaveLoadResult.Loaded;
                return file;
            }

            if (hasMain)
            {
                _store.TryWrite(_name + ".bad", main);
                _warn?.Invoke($"The save is damaged. A copy is kept as '{_name}.bad'.");
            }

            bool hasBackup = _store.TryRead(BackupName, out string backup);
            if (hasBackup && TryParse(backup, out file))
            {
                Loaded = SaveLoadResult.RestoredFromBackup;
                return file;
            }

            Loaded = hasMain || hasBackup ? SaveLoadResult.StartedOver : SaveLoadResult.New;
            return new SaveFile();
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
