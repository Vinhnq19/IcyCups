using System;
using IcyCups.Core;
using NUnit.Framework;

namespace IcyCups.Tests
{
    public sealed class FallModeTests
    {
        [Test]
        public void Step_RandomGames_EveryModeMatchesFullScanOnEveryTick()
        {
            int gamesThatCalmedDown = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var random = new Random(seed);
                var cells = new byte[IceGrid.Size * IceGrid.Size];
                int holesPercent = random.Next(0, 40);
                for (int i = 0; i < cells.Length; i++)
                    cells[i] = random.Next(100) < holesPercent ? (byte)0 : (byte)random.Next(1, 10);

                var expected = new IceGrid(cells, (uint)seed, FallMode.FullScan);
                var columns = new IceGrid(cells, (uint)seed, FallMode.AwakeColumns);
                var rows = new IceGrid(cells, (uint)seed, FallMode.AwakeRows);
                int total = expected.GrainsLeft, taken = 0, pause = random.Next(1, 40);
                bool wasCrowded = false, calmedDown = false;

                for (int tick = 0; tick < 120; tick++)
                {
                    // Some ticks get several scoops, and some land on the walls.
                    for (int n = tick % pause == 0 ? random.Next(1, 4) : 0; n > 0; n--)
                    {
                        int x = random.Next(4) == 0 ? random.Next(2) * (IceGrid.Size - 1) : random.Next(IceGrid.Size);
                        int y = random.Next(IceGrid.Size), radius = random.Next(0, 12);
                        taken += expected.Scoop(x, y, radius);
                        columns.Scoop(x, y, radius);
                        rows.Scoop(x, y, radius);
                    }
                    expected.Step();
                    columns.Step();
                    rows.Step();
                    AssertSame(expected, columns, seed, tick);
                    AssertSame(expected, rows, seed, tick);

                    // Over half the cells in two steps: one step alone moved over a quarter. Under a quarter: neither did.
                    const int quarter = IceGrid.Size * IceGrid.Size / 4;
                    calmedDown |= wasCrowded && expected.MovedLastTick > 0 && expected.MovedLastTick <= quarter;
                    wasCrowded |= expected.MovedLastTick > 2 * quarter;
                }
                if (calmedDown) gamesThatCalmedDown++;
                Assert.That(IceGridTests.CountOf(expected) + taken, Is.EqualTo(total), $"grains lost, seed {seed}");
            }
            Assert.That(gamesThatCalmedDown, Is.GreaterThan(20), "AwakeRows must switch to every cell and back in many games");
        }

        private static void AssertSame(IceGrid expected, IceGrid actual, int seed, int tick)
        {
            if (!expected.Flavours.SequenceEqual(actual.Flavours) || !expected.Shades.SequenceEqual(actual.Shades)
                || expected.MovedLastTick != actual.MovedLastTick || expected.GrainsLeft != actual.GrainsLeft)
                Assert.Fail($"{actual.Mode} differs from FullScan: seed {seed}, tick {tick}");
        }
    }
}
