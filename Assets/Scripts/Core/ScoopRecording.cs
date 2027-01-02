using System;
using System.Collections.Generic;

namespace IcyCups.Core
{
    /// <summary>A seed and the touches in tick order: enough to play the same collapse again.</summary>
    public sealed class ScoopRecording
    {
        private readonly List<Scoop> _scoops = new List<Scoop>();
        private int _next;

        public readonly uint Seed;

        public ScoopRecording(uint seed) => Seed = seed;

        public void Add(Scoop scoop)
        {
            if (_scoops.Count > 0 && scoop.Tick < _scoops[_scoops.Count - 1].Tick)
                throw new ArgumentException("Scoops must be added in tick order.", nameof(scoop));
            _scoops.Add(scoop);
        }

        public void Rewind() => _next = 0;

        public void Step(IceGrid grid)
        {
            Touch(grid);
            grid.Step();
        }

        /// <summary>Applies the touches recorded for the grid's current tick.</summary>
        public void Touch(IceGrid grid)
        {
            for (; _next < _scoops.Count && _scoops[_next].Tick <= grid.Tick; _next++)
                grid.Scoop(_scoops[_next].X, _scoops[_next].Y, _scoops[_next].Radius);
        }
    }
}
