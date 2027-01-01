using System;
using System.IO;
using System.Text;

namespace MiniKit.Core
{
    /// <summary>One file per name in one folder. A write goes to a side file first, then takes the place of the old one.</summary>
    public sealed class FileSaveStore : ISaveStore
    {
        private static readonly Encoding Utf8 = new UTF8Encoding(false);

        private readonly string _folder;

        /// <param name="folder">Created on the first write.</param>
        public FileSaveStore(string folder)
        {
            if (string.IsNullOrEmpty(folder)) throw new ArgumentException("A store needs a folder.", nameof(folder));
            _folder = folder;
        }

        public SaveReadResult Read(string name, out string text)
        {
            text = null;
            try
            {
                text = File.ReadAllText(PathOf(name), Utf8);
                return SaveReadResult.Found;
            }
            // Only these two prove there is no file. File.Exists also says no when it is not allowed to look.
            catch (Exception error) when (error is FileNotFoundException || error is DirectoryNotFoundException)
            {
                return SaveReadResult.Missing;
            }
            catch (Exception)
            {
                return SaveReadResult.Failed;
            }
        }

        public bool TryWrite(string name, string text)
        {
            try
            {
                Directory.CreateDirectory(_folder);
                string path = PathOf(name);
                string side = path + ".tmp";
                using (var stream = new FileStream(side, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = Utf8.GetBytes(text);
                    stream.Write(bytes, 0, bytes.Length);
                    // Without this the rename can reach the disk before the text does. Unity does not report it when
                    // this fails, which takes a broken disk; the backup then still holds the save before this one.
                    stream.Flush(true);
                }

                if (File.Exists(path)) File.Replace(side, path, null);
                else File.Move(side, path);
                return true;
            }
            // A full disk, a missing permission, a file held open: the caller only needs to know it did not work.
            catch (Exception)
            {
                return false;
            }
        }

        public bool TryDelete(string name)
        {
            try
            {
                File.Delete(PathOf(name));
                return true;
            }
            // No folder means no file. File.Delete already accepts a missing file.
            catch (DirectoryNotFoundException)
            {
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string PathOf(string name) => Path.Combine(_folder, name);
    }
}
