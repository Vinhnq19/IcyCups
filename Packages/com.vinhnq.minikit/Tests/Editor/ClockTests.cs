using System;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class ClockTests
    {
        [Test]
        public void SystemClock_UtcNow_IsUtc()
        {
            Assert.That(new SystemClock().UtcNow.Kind, Is.EqualTo(DateTimeKind.Utc));
        }

        [Test]
        public void SystemClock_Today_IsTheDevicesOwnDate()
        {
            Assert.That(new SystemClock().Today.Kind, Is.EqualTo(DateTimeKind.Local));
        }

        [Test]
        public void FakeClock_LateEveningUtc_TodayFollowsThePlayersOffset()
        {
            var clock = new FakeClock(new DateTime(2026, 12, 31, 18, 0, 0, DateTimeKind.Utc)) { Offset = TimeSpan.FromHours(7) };

            Assert.That(clock.Today, Is.EqualTo(new DateTime(2027, 1, 1)));
        }
    }
}
