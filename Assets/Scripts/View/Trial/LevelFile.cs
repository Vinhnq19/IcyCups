using System;

namespace IcyCups.View
{
    /// <summary>The part of levels.json this milestone needs: the pictures. Cups and tune come with the rules.</summary>
    [Serializable]
    public sealed class LevelFile
    {
        public Level[] levels;

        [Serializable]
        public sealed class Level
        {
            public int id;
            public string[] pic;
        }
    }
}
