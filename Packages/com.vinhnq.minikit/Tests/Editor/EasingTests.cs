using System;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class EasingTests
    {
        private static readonly Ease[] All = (Ease[])Enum.GetValues(typeof(Ease));

        [TestCaseSource(nameof(All))]
        public void Evaluate_Ends_AreExact(Ease ease)
        {
            Assert.That(Easing.Evaluate(ease, 0f), Is.EqualTo(0f));
            Assert.That(Easing.Evaluate(ease, 1f), Is.EqualTo(1f));
            Assert.That(Easing.Evaluate(ease, -5f), Is.EqualTo(0f));
            Assert.That(Easing.Evaluate(ease, 5f), Is.EqualTo(1f));
        }

        [TestCaseSource(nameof(All))]
        public void Evaluate_NearTheEnds_DoesNotJump(Ease ease)
        {
            Assert.That(Easing.Evaluate(ease, 0.001f), Is.EqualTo(0f).Within(0.01f));
            Assert.That(Easing.Evaluate(ease, 0.999f), Is.EqualTo(1f).Within(0.01f));
        }

        [TestCase(Ease.Linear, 0.5f)]
        [TestCase(Ease.InQuad, 0.25f)]
        [TestCase(Ease.OutQuad, 0.75f)]
        [TestCase(Ease.InOutQuad, 0.5f)]
        [TestCase(Ease.OutCubic, 0.875f)]
        [TestCase(Ease.OutBack, 1.0876975f)]
        public void Evaluate_Halfway_MatchesTheFormula(Ease ease, float expected)
        {
            Assert.That(Easing.Evaluate(ease, 0.5f), Is.EqualTo(expected).Within(0.0001f));
        }
    }
}
