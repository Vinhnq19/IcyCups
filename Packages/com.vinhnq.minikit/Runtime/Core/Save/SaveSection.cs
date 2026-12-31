using System;

namespace MiniKit.Core
{
    /// <summary>One system's part of the save. Change <see cref="Data"/>, then call <see cref="MarkDirty"/>.</summary>
    public sealed class SaveSection<T> where T : class, new()
    {
        private readonly Action _markDirty;

        internal SaveSection(T data, bool isLocked, Action markDirty)
        {
            Data = data;
            IsLocked = isLocked;
            _markDirty = markDirty;
        }

        public T Data { get; }

        /// <summary>
        /// True when the saved data could not be used: it could not be read, it is from a newer version of the
        /// game, or its upgrade failed. The game runs on defaults and the saved data is left as it is.
        /// </summary>
        public bool IsLocked { get; }

        public void MarkDirty()
        {
            if (!IsLocked) _markDirty();
        }
    }
}
