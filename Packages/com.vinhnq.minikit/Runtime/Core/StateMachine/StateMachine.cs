using System;
using System.Collections.Generic;

namespace MiniKit.Core
{
    /// <summary>
    /// One current state and an explicit list of steps. A step that was not allowed throws at once,
    /// instead of letting the game run on in a state nobody planned.
    /// </summary>
    public sealed class StateMachine<TState> where TState : struct, Enum
    {
        private readonly HashSet<(TState from, TState to)> _steps = new HashSet<(TState, TState)>();
        private readonly Dictionary<TState, Action> _enter = new Dictionary<TState, Action>();
        private readonly Dictionary<TState, Action> _exit = new Dictionary<TState, Action>();
        private bool _moving;

        public StateMachine(TState initial) => Current = initial;

        public TState Current { get; private set; }

        /// <summary>Raised after the new state was entered: (from, to).</summary>
        public event Action<TState, TState> Changed;

        public StateMachine<TState> Allow(TState from, params TState[] to)
        {
            foreach (TState target in to) _steps.Add((from, target));
            return this;
        }

        public StateMachine<TState> OnEnter(TState state, Action action)
        {
            Add(_enter, state, action);
            return this;
        }

        public StateMachine<TState> OnExit(TState state, Action action)
        {
            Add(_exit, state, action);
            return this;
        }

        public bool CanGo(TState to) => !_moving && _steps.Contains((Current, to));

        /// <remarks>
        /// If the exit action throws, the machine stays where it was. If the enter action throws, it is already in
        /// the new state, <see cref="Changed"/> is not raised, and it can leave normally.
        /// </remarks>
        /// <exception cref="InvalidOperationException">The step is not allowed, or another step is running.</exception>
        public void Go(TState to)
        {
            // A step inside a step would run the handlers of two states interleaved.
            if (_moving) throw new InvalidOperationException($"Cannot go to {to} while another step is running.");
            if (!_steps.Contains((Current, to))) throw new InvalidOperationException($"No step from {Current} to {to}.");

            TState from = Current;
            _moving = true;
            try
            {
                Run(_exit, from);
                Current = to;
                Run(_enter, to);
                Changed?.Invoke(from, to);
            }
            finally
            {
                _moving = false;
            }
        }

        private static void Add(Dictionary<TState, Action> actions, TState state, Action action)
        {
            actions.TryGetValue(state, out Action existing);
            actions[state] = existing + action;
        }

        private static void Run(Dictionary<TState, Action> actions, TState state)
        {
            if (actions.TryGetValue(state, out Action action)) action();
        }
    }
}
