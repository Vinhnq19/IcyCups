using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MiniKit.Core.Tests
{
    public sealed class ScreenFlowTests
    {
        private sealed class FakeScreen : IScreen
        {
            private readonly string _name;
            private readonly List<string> _log;
            public Action OnEnter;
            public Action OnExit;

            public FakeScreen(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public void Enter()
            {
                _log.Add("enter " + _name);
                OnEnter?.Invoke();
            }

            public void Exit()
            {
                _log.Add("exit " + _name);
                OnExit?.Invoke();
            }
        }

        private sealed class FakeCurtain : ICurtain
        {
            public float Amount = -1f;
            public void Cover(float amount) => Amount = amount;
        }

        private List<string> _log;
        private List<Exception> _errors;
        private FakeCurtain _curtain;
        private FakeScreen _home;
        private FakeScreen _play;
        private ScreenFlow _flow;

        [SetUp]
        public void SetUp()
        {
            _log = new List<string>();
            _errors = new List<Exception>();
            _curtain = new FakeCurtain();
            _home = new FakeScreen("home", _log);
            _play = new FakeScreen("play", _log);
            _flow = new ScreenFlow(_curtain, 0.2f, 0.4f, _errors.Add);
        }

        private void ShowHome()
        {
            _flow.Go(_home);
            _flow.Tick(1f);
            _log.Clear();
        }

        [Test]
        public void New_NothingShown_CurtainIsClosed()
        {
            Assert.That(_curtain.Amount, Is.EqualTo(1f));
            Assert.That(_flow.IsBusy, Is.False);
            Assert.That(_flow.Current, Is.Null);
        }

        [Test]
        public void Go_FirstScreen_EntersAtOnceThenOpens()
        {
            Assert.That(_flow.Go(_home), Is.True);

            Assert.That(_log, Is.EqualTo(new[] { "enter home" }));
            Assert.That(_curtain.Amount, Is.EqualTo(1f));
            _flow.Tick(0.2f);
            Assert.That(_curtain.Amount, Is.EqualTo(0.5f).Within(0.001f));
            _flow.Tick(0.2f);
            Assert.That(_curtain.Amount, Is.EqualTo(0f));
            Assert.That(_flow.IsBusy, Is.False);
        }

        [Test]
        public void Go_SecondScreen_SwapsOnlyBehindAClosedCurtain()
        {
            ShowHome();
            _home.OnExit = () => _log.Add("covered " + _curtain.Amount.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));

            _flow.Go(_play);
            _flow.Tick(0.1f);
            Assert.That(_log, Is.Empty);
            Assert.That(_flow.Current, Is.SameAs(_home));
            Assert.That(_curtain.Amount, Is.EqualTo(0.5f).Within(0.001f));

            _flow.Tick(0.1f);
            Assert.That(_curtain.Amount, Is.EqualTo(1f));
            Assert.That(_log, Is.Empty, "one covered frame comes first");

            _flow.Tick(0.016f);
            Assert.That(_log, Is.EqualTo(new[] { "exit home", "covered 1.0", "enter play" }));
            Assert.That(_flow.Current, Is.SameAs(_play));
            Assert.That(_curtain.Amount, Is.EqualTo(1f));
        }

        [Test]
        public void Go_JustCalled_BlocksTouchesBeforeTheNextTick()
        {
            ShowHome();

            _flow.Go(_play);

            Assert.That(_curtain.Amount, Is.GreaterThan(0f));
        }

        [Test]
        public void Go_WhileChanging_IsRefusedInEveryPhase()
        {
            ShowHome();
            _flow.Go(_play);

            Assert.That(_flow.Go(_home), Is.False, "closing");
            _flow.Tick(0.2f);
            Assert.That(_flow.Go(_home), Is.False, "covered");
            _flow.Tick(0.016f);
            Assert.That(_flow.Go(_home), Is.False, "opening");
            _flow.Tick(0.4f);

            Assert.That(_log, Is.EqualTo(new[] { "exit home", "enter play" }));
            Assert.That(_flow.Go(_home), Is.True, "idle again");
        }

        [Test]
        public void Go_FromInsideEnter_IsRefused()
        {
            bool accepted = true;
            _home.OnEnter = () => accepted = _flow.Go(_play);

            _flow.Go(_home);

            Assert.That(accepted, Is.False);
            Assert.That(_errors, Is.Empty);
        }

        [Test]
        public void Go_SameScreen_RestartsIt()
        {
            ShowHome();

            _flow.Go(_home);
            _flow.Tick(0.2f);
            _flow.Tick(0.016f);

            Assert.That(_log, Is.EqualTo(new[] { "exit home", "enter home" }));
        }

        [Test]
        public void Swap_ExitAndEnterThrow_ReportsBothAndStillOpens()
        {
            ShowHome();
            _home.OnExit = () => throw new InvalidOperationException("exit");
            _play.OnEnter = () => throw new InvalidOperationException("enter");

            _flow.Go(_play);
            _flow.Tick(0.2f);
            _flow.Tick(0.016f);
            _flow.Tick(0.4f);

            Assert.That(_errors.ConvertAll(e => e.Message), Is.EqualTo(new[] { "exit", "enter" }));
            Assert.That(_curtain.Amount, Is.EqualTo(0f));
            Assert.That(_flow.Current, Is.SameAs(_play));
            Assert.That(_flow.Go(_home), Is.True);
        }

        [Test]
        public void Tick_OneLongFrame_StillShowsTheNewScreenFadingIn()
        {
            ShowHome();
            _flow.Go(_play);

            _flow.Tick(10f);
            _flow.Tick(10f);

            Assert.That(_curtain.Amount, Is.EqualTo(1f));
            Assert.That(_flow.IsBusy, Is.True);
        }

        [Test]
        public void Tick_NoFadeTime_ChangesWithoutDividingByZero()
        {
            var flow = new ScreenFlow(_curtain, 0f, 0f, _errors.Add);
            flow.Go(_home);
            flow.Tick(0.016f);
            flow.Go(_play);
            flow.Tick(0.016f);
            flow.Tick(0.016f);
            flow.Tick(0.016f);

            Assert.That(flow.Current, Is.SameAs(_play));
            Assert.That(_curtain.Amount, Is.EqualTo(0f));
        }
    }
}
