using System;
using IcyCups.Core;
using NUnit.Framework;

namespace IcyCups.Tests
{
    public sealed class IceGridTests
    {
        private const int N = IceGrid.Size;

        private static byte[] Empty() => new byte[N * N];

        private static IceGrid Grid(byte[] flavours, uint seed = 1) => new IceGrid(flavours, seed, FallMode.FullScan);

        [Test]
        public void Step_NothingBelow_GrainFallsTwoCellsATick()
        {
            byte[] cells = Empty();
            cells[10 * N + 5] = 3;
            IceGrid grid = Grid(cells);
            byte shade = grid.Shades[10 * N + 5];

            grid.Step();

            Assert.That(grid.Flavours[8 * N + 5], Is.EqualTo(3));
            Assert.That(shade, Is.Not.Zero);
            Assert.That(grid.Shades[8 * N + 5], Is.EqualTo(shade), "a grain keeps its shade as it falls");
            Assert.That(grid.MovedLastTick, Is.EqualTo(2));
        }

        [Test]
        public void Step_BlockedBelowOnTheFirstTick_GrainSlidesToThePrototypesSide()
        {
            byte[] cells = Empty();
            cells[5] = 1;
            cells[N + 5] = 2;
            IceGrid grid = Grid(cells);

            grid.Step();

            // Counting ticks from 0 instead of 1 would send it to column 6.
            Assert.That(grid.Flavours[4], Is.EqualTo(2));
            Assert.That(grid.Flavours[N + 5], Is.Zero);
        }

        [Test]
        public void Step_ColumnAgainstEachWall_NeverWrapsToTheOtherSide()
        {
            byte[] cells = Empty();
            for (int y = 0; y < 4; y++) cells[y * N] = 1;
            for (int y = 0; y < 4; y++) cells[y * N + N - 1] = 2;
            IceGrid grid = Grid(cells);

            for (int i = 0; i < 20; i++) grid.Step();

            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                    Assert.That(grid.Flavours[y * N + x], Is.Not.EqualTo(x < N / 2 ? 2 : 1), $"at {x},{y}");
            Assert.That(CountOf(grid), Is.EqualTo(8));
        }

        [Test]
        public void Scoop_FullGrid_TakesExactlyTheGrainsItReports()
        {
            byte[] cells = Empty();
            Array.Fill(cells, (byte)1);
            IceGrid grid = Grid(cells);

            int taken = grid.Scoop(64, 64, 1) + grid.Scoop(0, 0, 1) + grid.Scoop(64, 64, 1);

            Assert.That(taken, Is.EqualTo(5 + 3), "a repeated scoop finds nothing, one in a corner stays inside");
            Assert.That(grid.GrainsLeft, Is.EqualTo(N * N - taken));
            Assert.That(CountOf(grid), Is.EqualTo(grid.GrainsLeft));
        }

        [Test]
        public void FromPicture_TopRowOfThePicture_IsTheTopOfTheGrid()
        {
            var rows = new string[32];
            Array.Fill(rows, new string('.', 32));
            rows[0] = "D" + new string('.', 31);
            rows[31] = new string('.', 31) + "K";

            IceGrid grid = IceGrid.FromPicture(rows, 1, FallMode.FullScan);

            Assert.That(grid.Flavours[(N - 1) * N], Is.EqualTo(1));
            Assert.That(grid.Flavours[N - 1], Is.EqualTo(9));
            Assert.That(grid.GrainsLeft, Is.EqualTo(2 * 16));
        }

        [Test]
        public void FromPicture_WrongSizeOrUnknownFlavour_Throws()
        {
            var rows = new string[32];
            Array.Fill(rows, new string('D', 32));
            rows[3] = new string('?', 32);

            Assert.Throws<ArgumentException>(() => IceGrid.FromPicture(rows, 1, FallMode.FullScan));
            Assert.Throws<ArgumentException>(() => IceGrid.FromPicture(new[] { "D" }, 1, FallMode.FullScan));
        }

        [Test]
        public void CopyFrom_MidCollapse_BothGoOnTheSame([Values] FallMode mode)
        {
            IceGrid original = IceGrid.FromPicture(PrototypeGolden.Pictures[1], 5, mode);
            original.Scoop(60, 10, 12);
            for (int i = 0; i < 10; i++) original.Step();
            IceGrid copy = IceGrid.FromPicture(PrototypeGolden.Pictures[0], 5, mode);

            copy.CopyFrom(original);
            for (int i = 0; i < 50; i++)
            {
                original.Step();
                copy.Step();
            }

            Assert.That(copy.StateHash(), Is.EqualTo(original.StateHash()));
            Assert.That(copy.Shades.SequenceEqual(original.Shades), Is.True);
            Assert.That(copy.Tick, Is.EqualTo(original.Tick));
            Assert.That(copy.GrainsLeft, Is.EqualTo(original.GrainsLeft));
            Assert.Throws<ArgumentException>(() => copy.CopyFrom(IceGrid.FromPicture(PrototypeGolden.Pictures[1], 6, mode)));
        }

        internal static int CountOf(IceGrid grid)
        {
            int count = 0;
            foreach (byte flavour in grid.Flavours) if (flavour != 0) count++;
            return count;
        }
    }
}
