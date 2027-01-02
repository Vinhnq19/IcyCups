using IcyCups.Core;
using NUnit.Framework;

namespace IcyCups.Tests
{
    /// <summary>Milestone 2 replays the prototype's saved solutions, so falling must match it grain for grain.</summary>
    public sealed class PrototypeMatchTests
    {
        [Test]
        public void Step_RecordedScoops_GivesThePrototypeHashes(
            [Range(0, 11)] int game, [Values] FallMode mode)
        {
            PrototypeGolden.Game golden = PrototypeGolden.Games[game];
            IceGrid grid = IceGrid.FromPicture(PrototypeGolden.Pictures[golden.Picture], golden.Seed, mode);
            var recording = new ScoopRecording(golden.Seed);
            for (int i = 0; i < golden.Scoops.Length; i += 4)
                recording.Add(new Scoop(golden.Scoops[i], golden.Scoops[i + 1], golden.Scoops[i + 2], golden.Scoops[i + 3]));

            for (int i = 0; i < golden.Hashes.Length; i++)
            {
                for (int t = 0; t < PrototypeGolden.TicksPerHash; t++) recording.Step(grid);
                Assert.That(grid.StateHash(), Is.EqualTo(golden.Hashes[i]), $"after tick {grid.Tick}");
            }
        }
    }
}
