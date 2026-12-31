using System;

namespace MiniKit.Core
{
    /// <summary>Close the curtain, swap the screens, open the curtain. Moves only when ticked.</summary>
    public sealed class ScreenFlow : IScreens
    {
        private enum Phase { NothingShown, Idle, Closing, Covered, Opening }

        private readonly ICurtain _curtain;
        private readonly float _closeSeconds;
        private readonly float _openSeconds;
        private readonly Action<Exception> _report;
        private readonly StateMachine<Phase> _phase;

        private IScreen _next;
        private float _elapsed;

        /// <param name="report">Receives what a screen throws. The curtain opens anyway: a stuck black screen is worse.</param>
        public ScreenFlow(ICurtain curtain, float closeSeconds, float openSeconds, Action<Exception> report)
        {
            _curtain = curtain ?? throw new ArgumentNullException(nameof(curtain));
            _report = report ?? throw new ArgumentNullException(nameof(report));
            _closeSeconds = closeSeconds;
            _openSeconds = openSeconds;
            _phase = new StateMachine<Phase>(Phase.NothingShown)
                .Allow(Phase.NothingShown, Phase.Opening)
                .Allow(Phase.Idle, Phase.Closing)
                .Allow(Phase.Closing, Phase.Covered)
                .Allow(Phase.Covered, Phase.Opening)
                .Allow(Phase.Opening, Phase.Idle)
                .OnEnter(Phase.Opening, Swap);
            _curtain.Cover(1f);
        }

        public IScreen Current { get; private set; }

        public bool IsBusy => _phase.Current != Phase.NothingShown && _phase.Current != Phase.Idle;

        public bool Go(IScreen next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (IsBusy) return false;

            _next = next;
            _elapsed = 0f;
            // At the start of the game there is nothing to fade out.
            _phase.Go(_phase.Current == Phase.NothingShown ? Phase.Opening : Phase.Closing);
            _curtain.Cover(Covered());
            return true;
        }

        /// <summary>Call once per frame.</summary>
        public void Tick(float deltaSeconds)
        {
            if (!IsBusy) return;

            _elapsed += deltaSeconds;
            if (_phase.Current == Phase.Closing && _elapsed >= _closeSeconds)
            {
                // Waits for the next tick, so a fully covered frame is on screen while a slow screen loads.
                _phase.Go(Phase.Covered);
            }
            else if (_phase.Current == Phase.Covered)
            {
                // Time left over is dropped, so the player always sees the new screen fade in.
                _elapsed = 0f;
                _phase.Go(Phase.Opening);
            }
            else if (_phase.Current == Phase.Opening && _elapsed >= _openSeconds)
            {
                _phase.Go(Phase.Idle);
            }

            _curtain.Cover(Covered());
        }

        private float Covered()
        {
            switch (_phase.Current)
            {
                // Never 0 while closing: touches have to be blocked from the first moment.
                case Phase.Closing: return _closeSeconds > 0f ? Math.Max(0.001f, _elapsed / _closeSeconds) : 1f;
                case Phase.Opening: return _openSeconds > 0f ? Math.Max(0.001f, 1f - _elapsed / _openSeconds) : 1f;
                case Phase.Idle: return 0f;
                default: return 1f;
            }
        }

        private void Swap()
        {
            IScreen previous = Current;
            Current = _next;
            _next = null;
            if (previous != null) Try(previous.Exit);
            Try(Current.Enter);
        }

        private void Try(Action step)
        {
            try
            {
                step();
            }
            catch (Exception error)
            {
                _report(error);
            }
        }
    }
}
