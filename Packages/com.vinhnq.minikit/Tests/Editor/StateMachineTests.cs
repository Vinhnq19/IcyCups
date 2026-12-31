using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class StateMachineTests
    {
        private enum Screen { Boot, Home, Play }

        private List<string> _log;
        private StateMachine<Screen> _machine;

        [SetUp]
        public void SetUp()
        {
            _log = new List<string>();
            _machine = new StateMachine<Screen>(Screen.Boot)
                .Allow(Screen.Boot, Screen.Home)
                .Allow(Screen.Home, Screen.Play)
                .Allow(Screen.Play, Screen.Home);
        }

        [Test]
        public void Go_AllowedStep_ExitsThenEntersThenReports()
        {
            _machine.OnExit(Screen.Boot, () => _log.Add("exit " + _machine.Current));
            _machine.OnEnter(Screen.Home, () => _log.Add("enter " + _machine.Current));
            _machine.Changed += (from, to) => _log.Add($"{from}>{to}");

            _machine.Go(Screen.Home);

            Assert.That(_log, Is.EqualTo(new[] { "exit Boot", "enter Home", "Boot>Home" }));
        }

        [Test]
        public void Go_StepNotAllowed_ThrowsAndStays()
        {
            _machine.OnExit(Screen.Boot, () => _log.Add("exit"));

            Assert.Throws<InvalidOperationException>(() => _machine.Go(Screen.Play));
            Assert.That(_machine.Current, Is.EqualTo(Screen.Boot));
            Assert.That(_log, Is.Empty);
        }

        [Test]
        public void Go_ToCurrentState_ThrowsUnlessAllowed()
        {
            Assert.Throws<InvalidOperationException>(() => _machine.Go(Screen.Boot));
        }

        [Test]
        public void Go_InsideAnotherStep_Throws()
        {
            _machine.OnEnter(Screen.Home, () => _machine.Go(Screen.Play));

            Assert.Throws<InvalidOperationException>(() => _machine.Go(Screen.Home));
        }

        [Test]
        public void Go_AfterAHandlerThrew_StillWorks()
        {
            bool fail = true;
            _machine.OnExit(Screen.Boot, () => { if (fail) throw new Exception("broken"); });

            Assert.Throws<Exception>(() => _machine.Go(Screen.Home));
            Assert.That(_machine.Current, Is.EqualTo(Screen.Boot));

            fail = false;
            _machine.Go(Screen.Home);
            Assert.That(_machine.Current, Is.EqualTo(Screen.Home));
        }

        [Test]
        public void Go_EnterThrew_IsInTheNewStateAndCanLeaveIt()
        {
            int reports = 0;
            _machine.Changed += (from, to) => reports++;
            _machine.OnEnter(Screen.Home, () => throw new Exception("broken"));

            Assert.Throws<Exception>(() => _machine.Go(Screen.Home));

            Assert.That(_machine.Current, Is.EqualTo(Screen.Home));
            Assert.That(reports, Is.EqualTo(0));
            Assert.That(_machine.CanGo(Screen.Play), Is.True);
        }

        [Test]
        public void CanGo_ReportsWithoutMoving()
        {
            Assert.That(_machine.CanGo(Screen.Home), Is.True);
            Assert.That(_machine.CanGo(Screen.Play), Is.False);
            Assert.That(_machine.Current, Is.EqualTo(Screen.Boot));
        }
    }
}
