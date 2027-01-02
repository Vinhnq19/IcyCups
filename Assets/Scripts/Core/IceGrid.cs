using System;

namespace IcyCups.Core
{
    /// <summary>
    /// The picture as 128 x 128 grains that fall. Row 0 is the bottom. Integers only, so the same seed
    /// and touches give the same grid on every platform.
    /// </summary>
    public sealed class IceGrid
    {
        public const int Size = 128;
        public const int PictureSize = 32;
        public const int FallStepsPerTick = 2;

        /// <summary>Flavour n is letter n - 1; 0 is an empty cell.</summary>
        public const string FlavourLetters = "DCXTBVNUK";

        private const int GrainsPerPictureCell = Size / PictureSize;
        private const uint ShadeStep = 7;

        // When this many grains move in one step, noting which columns to wake costs more than looking at every cell.
        private const int CrowdedStepMoves = Size * Size / 4;

        private readonly byte[] _flavours = new byte[Size * Size];
        private readonly byte[] _shades = new byte[Size * Size];
        private readonly uint _seed;

        // Lowest row of each column that may still move; Size means the column sleeps.
        private int[] _awakeFrom = new int[Size];
        private int[] _awakeNext = new int[Size];
        private int _movedLastStep;

        public FallMode Mode { get; }
        public int Tick { get; private set; }
        public int GrainsLeft { get; private set; }
        public int MovedLastTick { get; private set; }
        public ReadOnlySpan<byte> Flavours => _flavours;
        public ReadOnlySpan<byte> Shades => _shades;

        public IceGrid(byte[] flavours, uint seed, FallMode mode)
        {
            if (flavours.Length != Size * Size)
                throw new ArgumentException($"Expected {Size * Size} cells, got {flavours.Length}.", nameof(flavours));
            _seed = seed;
            Mode = mode;
            flavours.CopyTo(_flavours, 0);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    if (_flavours[y * Size + x] == 0) continue;
                    _shades[y * Size + x] = (byte)Hash(seed, ShadeStep, x, y);
                    GrainsLeft++;
                }
        }

        /// <summary>Builds the grid from picture rows, top row first, with '.' for an empty cell.</summary>
        public static IceGrid FromPicture(string[] rows, uint seed, FallMode mode)
        {
            if (rows.Length != PictureSize) throw new ArgumentException($"Expected {PictureSize} rows, got {rows.Length}.", nameof(rows));
            var flavours = new byte[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                string row = rows[(Size - 1 - y) / GrainsPerPictureCell];
                if (row.Length != PictureSize) throw new ArgumentException($"Expected {PictureSize} cells in row \"{row}\".", nameof(rows));
                for (int x = 0; x < Size; x++)
                {
                    char letter = row[x / GrainsPerPictureCell];
                    int flavour = FlavourLetters.IndexOf(letter) + 1;
                    if (flavour == 0 && letter != '.') throw new ArgumentException($"Unknown flavour '{letter}'.", nameof(rows));
                    flavours[y * Size + x] = (byte)flavour;
                }
            }
            return new IceGrid(flavours, seed, mode);
        }

        /// <summary>Takes the grains within a circle and returns how many there were.</summary>
        public int Scoop(int centreX, int centreY, int radius)
        {
            int before = GrainsLeft;
            for (int y = Math.Max(0, centreY - radius); y <= Math.Min(Size - 1, centreY + radius); y++)
                for (int x = Math.Max(0, centreX - radius); x <= Math.Min(Size - 1, centreX + radius); x++)
                {
                    int dx = x - centreX, dy = y - centreY, cell = y * Size + x;
                    if (dx * dx + dy * dy > radius * radius || _flavours[cell] == 0) continue;
                    _flavours[cell] = 0;
                    GrainsLeft--;
                    Wake(_awakeFrom, x, y);
                }
            return before - GrainsLeft;
        }

        public void Step()
        {
            Tick++; // before falling, as the prototype does: the tick decides which way a grain slides
            MovedLastTick = 0;
            for (int n = 0; n < FallStepsPerTick; n++)
            {
                uint step = (uint)(Tick * FallStepsPerTick + n);
                bool isCrowded = Mode == FallMode.AwakeRows && _movedLastStep > CrowdedStepMoves;
                _movedLastStep = Mode == FallMode.FullScan || isCrowded ? FallEverywhere(step) : FallWhereAwake(step);
                if (isCrowded) Array.Fill(_awakeFrom, 1); // nobody noted what moved, so the next step asks every column
                MovedLastTick += _movedLastStep;
            }
        }

        /// <summary>Becomes a copy of another grid with the same seed and mode, so one tick can be run many times.</summary>
        public void CopyFrom(IceGrid other)
        {
            if (other._seed != _seed || other.Mode != Mode)
                throw new ArgumentException("The grids must share seed and mode.", nameof(other));
            other._flavours.CopyTo(_flavours, 0);
            other._shades.CopyTo(_shades, 0);
            other._awakeFrom.CopyTo(_awakeFrom, 0);
            _movedLastStep = other._movedLastStep;
            Tick = other.Tick;
            GrainsLeft = other.GrainsLeft;
            MovedLastTick = other.MovedLastTick;
        }

        /// <summary>FNV-1a over the flavours. Shades are only for show, so they are left out.</summary>
        public uint StateHash()
        {
            uint hash = 2166136261;
            foreach (byte flavour in _flavours) hash = unchecked((hash ^ flavour) * 16777619);
            return hash;
        }

        private int FallEverywhere(uint step)
        {
            int moved = 0;
            bool leftToRight = (step & 1) != 0;
            for (int y = 1; y < Size; y++)
                for (int i = 0; i < Size; i++)
                {
                    int x = leftToRight ? i : Size - 1 - i;
                    int to = Landing(x, y, step);
                    if (to < 0) continue;
                    Move(y * Size + x, to);
                    moved++;
                }
            return moved;
        }

        // A grain can only start moving when a cell below or beside it empties. Every move therefore wakes
        // its column and both neighbours: for the rest of this step, and for the next one.
        private int FallWhereAwake(uint step)
        {
            int moved = 0, lowest = Size;
            for (int x = 0; x < Size; x++)
            {
                if (Mode == FallMode.AwakeColumns && _awakeFrom[x] < Size) _awakeFrom[x] = 1;
                lowest = Math.Min(lowest, _awakeFrom[x]);
                _awakeNext[x] = Size;
            }

            bool leftToRight = (step & 1) != 0;
            for (int y = Math.Max(1, lowest); y < Size; y++)
                for (int i = 0; i < Size; i++)
                {
                    int x = leftToRight ? i : Size - 1 - i;
                    if (_awakeFrom[x] > y) continue;
                    int to = Landing(x, y, step);
                    if (to < 0) continue;
                    Move(y * Size + x, to);
                    moved++;
                    Wake(_awakeFrom, x, y);
                    Wake(_awakeNext, x, y);
                    int landedX = to % Size;
                    _awakeNext[landedX] = Math.Min(_awakeNext[landedX], y - 1);
                }

            (_awakeFrom, _awakeNext) = (_awakeNext, _awakeFrom);
            return moved;
        }

        /// <summary>The cell this grain falls to, or -1 when it is empty or rests.</summary>
        private int Landing(int x, int y, uint step)
        {
            int cell = y * Size + x;
            if (_flavours[cell] == 0) return -1;
            if (_flavours[cell - Size] == 0) return cell - Size;

            // Hashed from the position, never drawn from a sequence: skipping a resting grain must not
            // change the direction of the next one.
            int side = (Hash(_seed, step, x, y) & 1) != 0 ? 1 : -1;
            if (CanSlide(x, cell, side)) return cell + side - Size;
            return CanSlide(x, cell, -side) ? cell - side - Size : -1;
        }

        private bool CanSlide(int x, int cell, int side) =>
            (uint)(x + side) < Size && _flavours[cell + side] == 0 && _flavours[cell + side - Size] == 0;

        private void Move(int from, int to)
        {
            _flavours[to] = _flavours[from];
            _shades[to] = _shades[from];
            _flavours[from] = 0;
        }

        private static void Wake(int[] awakeFrom, int x, int y)
        {
            for (int i = Math.Max(0, x - 1); i <= Math.Min(Size - 1, x + 1); i++)
                if (y < awakeFrom[i]) awakeFrom[i] = y;
        }

        /// <summary>The prototype's hash, bit for bit.</summary>
        private static uint Hash(uint seed, uint step, int x, int y)
        {
            unchecked
            {
                uint h = (seed ^ (step * 0x9E3779B1)) * 0x85EBCA6B
                    ^ (uint)(x + 1) * 0xC2B2AE35 ^ (uint)(y + 1) * 0x27D4EB2F;
                h = (h ^ (h >> 15)) * 0x2C1B3C6D;
                return h ^ (h >> 12);
            }
        }
    }
}
