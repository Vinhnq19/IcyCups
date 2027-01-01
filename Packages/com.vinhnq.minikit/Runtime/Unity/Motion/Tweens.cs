using System;
using System.Collections.Generic;
using MiniKit.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MiniKit.Unity
{
    /// <summary>
    /// Moves, scales and fades things over time. Makes no garbage while running: all tweens live in one array
    /// that only grows when more run at once than ever before.
    /// </summary>
    public sealed class Tweens
    {
        private enum Kind { Move, Scale, Fade }

        private struct Tween
        {
            public Object Target;
            public Kind Kind;
            public Vector3 From;
            public Vector3 To;
            public float Elapsed;
            public float Duration;
            public Ease Ease;
            public Action Done;
        }

        private struct Ending
        {
            public Object Target;
            public Kind Kind;
            public Action Done;
        }

        private readonly List<Ending> _endings = new List<Ending>();
        private Tween[] _running;
        private bool _reducedMotion;

        public Tweens(int capacity = 64) => _running = new Tween[Mathf.Max(1, capacity)];

        public int Count { get; private set; }

        /// <summary>
        /// When on, everything jumps straight to its end. For players who feel sick from motion.
        /// Callbacks still wait for the next tick, or an effect that restarts itself would never return.
        /// </summary>
        public bool ReducedMotion
        {
            get => _reducedMotion;
            set
            {
                _reducedMotion = value;
                if (value) EndAll();
            }
        }

        /// <param name="to">Anchored position for UI, local position for anything else.</param>
        /// <param name="done">Not called when the tween is replaced, stopped, or its target is destroyed.</param>
        public void Move(Transform target, Vector3 to, float seconds, Ease ease = Ease.OutCubic, Action done = null) =>
            Start(target, Kind.Move, to, seconds, ease, done);

        public void Scale(Transform target, float to, float seconds, Ease ease = Ease.OutCubic, Action done = null) =>
            Start(target, Kind.Scale, new Vector3(to, to, to), seconds, ease, done);

        public void Fade(CanvasGroup target, float to, float seconds, Ease ease = Ease.Linear, Action done = null) =>
            Start(target, Kind.Fade, new Vector3(to, 0f, 0f), seconds, ease, done);

        /// <summary>Leaves the target where it is now.</summary>
        public void Stop(Object target)
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_running[i].Target, target)) RemoveAt(i);
            }

            for (int i = 0; i < _endings.Count; i++)
            {
                if (ReferenceEquals(_endings[i].Target, target)) _endings[i] = default;
            }
        }

        /// <summary>Call once per frame.</summary>
        public void Tick(float deltaSeconds)
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                ref Tween tween = ref _running[i];
                if (tween.Target == null)
                {
                    RemoveAt(i);
                    continue;
                }

                tween.Elapsed += deltaSeconds;
                bool ended = tween.Elapsed >= tween.Duration;
                float part = ended ? 1f : Easing.Evaluate(tween.Ease, tween.Elapsed / tween.Duration);
                Write(tween.Target, tween.Kind, Vector3.LerpUnclamped(tween.From, tween.To, part));
                if (!ended) continue;

                AddEnding(tween.Target, tween.Kind, tween.Done);
                RemoveAt(i);
            }

            RunEndings();
        }

        private void EndAll()
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                Tween tween = _running[i];
                RemoveAt(i);
                if (tween.Target == null) continue;
                Write(tween.Target, tween.Kind, tween.To);
                AddEnding(tween.Target, tween.Kind, tween.Done);
            }
        }

        private void Start(Object target, Kind kind, Vector3 to, float seconds, Ease ease, Action done)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));

            ForgetEnding(target, kind);
            int index = Find(target, kind);
            if (_reducedMotion || seconds <= 0f)
            {
                if (index >= 0) RemoveAt(index);
                Write(target, kind, to);
                AddEnding(target, kind, done);
                return;
            }

            if (index < 0)
            {
                if (Count == _running.Length) Array.Resize(ref _running, Count * 2);
                index = Count++;
            }

            // Starts from where the target is now, so replacing a tween halfway does not make it jump.
            _running[index] = new Tween
            {
                Target = target, Kind = kind, From = Read(target, kind), To = to, Duration = seconds, Ease = ease, Done = done
            };
        }

        // After the loop, because a callback may start or stop tweens and reorder the array.
        private void RunEndings()
        {
            // Endings added by these callbacks run in the next tick.
            int count = _endings.Count;
            if (count == 0) return;

            for (int i = 0; i < count; i++)
            {
                Ending ending = _endings[i];
                // An earlier callback may have stopped, replaced or destroyed this one.
                if (ending.Done == null || ending.Target == null) continue;
                try
                {
                    ending.Done();
                }
                catch (Exception error)
                {
                    Debug.LogException(error);
                }
            }

            _endings.RemoveRange(0, count);
        }

        private void AddEnding(Object target, Kind kind, Action done)
        {
            if (done != null) _endings.Add(new Ending { Target = target, Kind = kind, Done = done });
        }

        private void ForgetEnding(Object target, Kind kind)
        {
            for (int i = 0; i < _endings.Count; i++)
            {
                if (_endings[i].Kind == kind && ReferenceEquals(_endings[i].Target, target)) _endings[i] = default;
            }
        }

        private int Find(Object target, Kind kind)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_running[i].Kind == kind && ReferenceEquals(_running[i].Target, target)) return i;
            }

            return -1;
        }

        private void RemoveAt(int index)
        {
            Count--;
            _running[index] = _running[Count];
            _running[Count] = default;
        }

        private static Vector3 Read(Object target, Kind kind)
        {
            switch (kind)
            {
                case Kind.Move: return target is RectTransform rect ? rect.anchoredPosition3D : ((Transform)target).localPosition;
                case Kind.Scale: return ((Transform)target).localScale;
                default: return new Vector3(((CanvasGroup)target).alpha, 0f, 0f);
            }
        }

        private static void Write(Object target, Kind kind, Vector3 value)
        {
            switch (kind)
            {
                case Kind.Move:
                    if (target is RectTransform rect) rect.anchoredPosition3D = value;
                    else ((Transform)target).localPosition = value;
                    break;
                case Kind.Scale:
                    ((Transform)target).localScale = value;
                    break;
                default:
                    ((CanvasGroup)target).alpha = value.x;
                    break;
            }
        }
    }
}
