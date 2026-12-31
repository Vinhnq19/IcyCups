using System;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class SeededRandomTests
    {
        [Test]
        public void Next_SameSeed_GivesSameSequence()
        {
            var a = new SeededRandom(42);
            var b = new SeededRandom(42);

            for (int i = 0; i < 1000; i++) Assert.That(a.Next(), Is.EqualTo(b.Next()));
        }

        [Test]
        public void Next_SeedZero_StillMoves()
        {
            var random = new SeededRandom(0);

            Assert.That(random.Next(), Is.Not.EqualTo(random.Next()));
        }

        // Frozen output: if this fails, saved seeds no longer replay the same way.
        [Test]
        public void Next_SeedOne_KeepsItsFirstFiveNumbers()
        {
            var random = new SeededRandom(1);
            var got = new uint[5];
            for (int i = 0; i < got.Length; i++) got[i] = random.Next();

            Assert.That(got, Is.EqualTo(new uint[] { 3090573325, 3553206358, 530670935, 1383597714, 132618023 }));
        }

        [Test]
        public void Range_ManyCalls_StaysInsideAndSpreadsEvenly()
        {
            var random = new SeededRandom(7);
            var counts = new int[10];
            for (int i = 0; i < 100_000; i++) counts[random.Range(-5, 5) + 5]++;

            foreach (int count in counts) Assert.That(count, Is.InRange(9_700, 10_300));
        }

        [Test]
        public void Range_WholeIntRange_DoesNotOverflow()
        {
            var random = new SeededRandom(3);
            bool negative = false, positive = false;
            for (int i = 0; i < 100; i++)
            {
                int value = random.Range(int.MinValue, int.MaxValue);
                negative |= value < 0;
                positive |= value > 0;
            }

            Assert.That(negative && positive);
        }

        [Test]
        public void Range_EmptyRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SeededRandom(1).Range(5, 5));
        }
    }
}
