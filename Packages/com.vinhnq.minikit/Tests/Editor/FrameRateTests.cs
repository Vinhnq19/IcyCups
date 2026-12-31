using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class FrameRateTests
    {
        [TestCase(60.0, 60)]
        [TestCase(59.94, 60)]
        [TestCase(90.0, 90)]
        [TestCase(120.0, 60)]
        [TestCase(144.0, 72)]
        [TestCase(165.0, 165)]
        [TestCase(48.0, 48)]
        [TestCase(0.0, 60)]
        public void For_Wishing60_PicksARateTheScreenCanDivide(double screen, int expected) =>
            Assert.That(FrameRate.For(screen, 60), Is.EqualTo(expected));
    }
}
