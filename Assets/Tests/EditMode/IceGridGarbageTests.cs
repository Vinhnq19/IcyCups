using IcyCups.Core;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace IcyCups.Tests
{
    /// <summary>Apart from the other grid tests because this constraint only exists inside Unity.</summary>
    public sealed class IceGridGarbageTests
    {
        [Test]
        public void ScoopAndStep_WhileCollapsing_MakeNoGarbage([Values] FallMode mode)
        {
            IceGrid grid = IceGrid.FromPicture(PrototypeGolden.Pictures[0], 1, mode);
            grid.Scoop(64, 20, 10);
            grid.Step();

            Assert.That(() => { grid.Scoop(30, 20, 10); grid.Step(); }, Is.Not.AllocatingGCMemory());
            Assert.That(grid.MovedLastTick, NUnit.Framework.Is.GreaterThan(0));
        }
    }
}
