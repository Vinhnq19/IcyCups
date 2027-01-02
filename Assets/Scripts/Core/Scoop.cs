namespace IcyCups.Core
{
    /// <summary>One touch on the ice: takes every grain within <see cref="Radius"/> cells.</summary>
    public readonly struct Scoop
    {
        public readonly int Tick;
        public readonly int X;
        public readonly int Y;
        public readonly int Radius;

        public Scoop(int tick, int x, int y, int radius)
        {
            Tick = tick;
            X = x;
            Y = y;
            Radius = radius;
        }
    }
}
