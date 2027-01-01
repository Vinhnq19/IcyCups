using System;
using System.Collections.Generic;
using MiniKit.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;
using Object = UnityEngine.Object;

namespace MiniKit.Unity.Tests
{
    public sealed class TweensTests
    {
        private readonly List<GameObject> _made = new List<GameObject>();
        private Tweens _tweens;
        private Transform _box;

        [SetUp]
        public void SetUp()
        {
            _tweens = new Tweens(2);
            _box = Make().transform;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject made in _made) if (made != null) Object.DestroyImmediate(made);
            _made.Clear();
        }

        private GameObject Make(params Type[] parts)
        {
            var made = new GameObject("box", parts);
            _made.Add(made);
            return made;
        }

        [Test]
        public void Move_HalfwayAndEnd_FollowsTheEaseAndStopsExactly()
        {
            int done = 0;
            _tweens.Move(_box, new Vector3(10f, 0f, 0f), 1f, Ease.OutQuad, () => done++);

            _tweens.Tick(0.5f);
            Assert.That(_box.localPosition.x, Is.EqualTo(7.5f).Within(0.001f));
            Assert.That(done, Is.EqualTo(0));

            _tweens.Tick(0.6f);
            Assert.That(_box.localPosition.x, Is.EqualTo(10f));
            Assert.That(done, Is.EqualTo(1));
            Assert.That(_tweens.Count, Is.EqualTo(0));
        }

        [Test]
        public void Move_UiObject_UsesItsAnchoredPosition()
        {
            RectTransform parent = Make(typeof(RectTransform)).GetComponent<RectTransform>();
            parent.sizeDelta = new Vector2(100f, 100f);
            RectTransform child = Make(typeof(RectTransform)).GetComponent<RectTransform>();
            child.SetParent(parent, false);
            child.anchorMin = child.anchorMax = Vector2.one;

            _tweens.Move(child, new Vector3(-20f, 5f, 0f), 1f);
            _tweens.Tick(1f);

            Assert.That(child.anchoredPosition, Is.EqualTo(new Vector2(-20f, 5f)));
        }

        [Test]
        public void Start_SameKindOnSameTarget_ReplacesFromWhereItIs()
        {
            bool firstDone = false;
            _tweens.Move(_box, new Vector3(10f, 0f, 0f), 1f, Ease.Linear, () => firstDone = true);
            _tweens.Tick(0.5f);

            _tweens.Move(_box, Vector3.zero, 1f, Ease.Linear);
            Assert.That(_tweens.Count, Is.EqualTo(1));
            _tweens.Tick(0.5f);
            Assert.That(_box.localPosition.x, Is.EqualTo(2.5f).Within(0.001f));
            _tweens.Tick(0.5f);

            Assert.That(_box.localPosition.x, Is.EqualTo(0f));
            Assert.That(firstDone, Is.False);
        }

        [Test]
        public void Start_DifferentKinds_RunTogether()
        {
            CanvasGroup group = Make(typeof(CanvasGroup)).GetComponent<CanvasGroup>();
            _tweens.Move(_box, Vector3.right, 1f);
            _tweens.Scale(_box, 3f, 1f);
            _tweens.Fade(group, 0f, 1f);

            Assert.That(_tweens.Count, Is.EqualTo(3), "grows past its capacity of 2");
            _tweens.Tick(1f);

            Assert.That(_box.localPosition, Is.EqualTo(Vector3.right));
            Assert.That(_box.localScale, Is.EqualTo(Vector3.one * 3f));
            Assert.That(group.alpha, Is.EqualTo(0f));
        }

        [Test]
        public void Tick_TargetDestroyed_DropsOnlyThatTween()
        {
            bool goneDone = false;
            Transform gone = Make().transform;
            _tweens.Move(gone, Vector3.right, 1f, Ease.Linear, () => goneDone = true);
            _tweens.Move(_box, Vector3.right, 1f, Ease.Linear);
            Object.DestroyImmediate(gone.gameObject);

            _tweens.Tick(1f);

            Assert.That(_box.localPosition, Is.EqualTo(Vector3.right));
            Assert.That(goneDone, Is.False);
            Assert.That(_tweens.Count, Is.EqualTo(0));
        }

        [Test]
        public void Stop_LeavesTheTargetAndDoesNotFinish()
        {
            bool done = false;
            _tweens.Move(_box, new Vector3(10f, 0f, 0f), 1f, Ease.Linear, () => done = true);
            _tweens.Tick(0.5f);

            _tweens.Stop(_box);
            _tweens.Tick(1f);

            Assert.That(_box.localPosition.x, Is.EqualTo(5f).Within(0.001f));
            Assert.That(done, Is.False);
        }

        [Test]
        public void Done_StartsAndStopsOtherTweens_OthersMoveOncePerTick()
        {
            Transform other = Make().transform;
            Transform third = Make().transform;
            _tweens.Move(other, Vector3.right, 1f, Ease.Linear);
            _tweens.Move(third, Vector3.right, 1f, Ease.Linear);
            _tweens.Move(_box, Vector3.right, 0.1f, Ease.Linear, () =>
            {
                _tweens.Stop(third);
                _tweens.Scale(_box, 2f, 1f, Ease.Linear);
            });

            _tweens.Tick(0.25f);

            Assert.That(other.localPosition.x, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(_box.localScale.x, Is.EqualTo(1f));
            Assert.That(_tweens.Count, Is.EqualTo(2));
        }

        [Test]
        public void Done_Throws_OtherCallbacksStillRunOnce()
        {
            var ran = new List<string>();
            // One on each side of the failing one, whatever order they end in.
            _tweens.Scale(Make().transform, 2f, 0.1f, Ease.Linear, () => ran.Add("before"));
            _tweens.Move(_box, Vector3.right, 0.1f, Ease.Linear, () => throw new InvalidOperationException("oops"));
            _tweens.Scale(_box, 2f, 0.1f, Ease.Linear, () => ran.Add("after"));
            LogAssert.Expect(LogType.Exception, "InvalidOperationException: oops");

            _tweens.Tick(0.1f);
            _tweens.Tick(0.1f);

            Assert.That(ran, Is.EquivalentTo(new[] { "before", "after" }));
        }

        [Test]
        public void ReducedMotion_TurnedOnHalfway_RunningOnesJumpToTheirEnd()
        {
            int done = 0;
            Transform gone = Make().transform;
            _tweens.Move(_box, Vector3.right, 1f, Ease.Linear, () => done++);
            _tweens.Scale(_box, 3f, 1f, Ease.Linear, () => done++);
            _tweens.Move(gone, Vector3.right, 1f, Ease.Linear, () => done += 100);
            _tweens.Tick(0.1f);
            Object.DestroyImmediate(gone.gameObject);

            _tweens.ReducedMotion = true;

            Assert.That(_box.localPosition, Is.EqualTo(Vector3.right));
            Assert.That(_box.localScale.x, Is.EqualTo(3f));
            Assert.That(_tweens.Count, Is.EqualTo(0));
            Assert.That(done, Is.EqualTo(0), "callbacks wait for the next tick");
            _tweens.Tick(0.016f);
            Assert.That(done, Is.EqualTo(2));
        }

        [Test]
        public void ReducedMotion_JumpsToTheEndAndFinishesInTheNextTick()
        {
            bool done = false;
            _tweens.Move(_box, Vector3.up, 1f);
            _tweens.ReducedMotion = true;

            _tweens.Move(_box, Vector3.right, 1f, Ease.Linear, () => done = true);

            Assert.That(_box.localPosition, Is.EqualTo(Vector3.right));
            Assert.That(_tweens.Count, Is.EqualTo(0));
            _tweens.Tick(0.016f);
            Assert.That(done, Is.True);
        }

        [Test]
        public void ReducedMotion_EffectThatRestartsItself_RunsOncePerTick()
        {
            int rounds = 0;
            _tweens.ReducedMotion = true;
            void Pulse()
            {
                rounds++;
                _tweens.Scale(_box, 2f, 1f, Ease.Linear, Pulse);
            }

            Pulse();
            _tweens.Tick(0.016f);
            _tweens.Tick(0.016f);

            Assert.That(rounds, Is.EqualTo(3));
        }

        [Test]
        public void Done_StopsReplacesOrDestroysOthersEndingInTheSameTick_TheirDoneIsNotCalled()
        {
            Transform stopped = Make().transform;
            Transform replaced = Make().transform;
            Transform destroyed = Make().transform;
            var called = new List<string>();
            // The array is walked from its end, so the last one started ends first.
            _tweens.Move(stopped, Vector3.right, 0.1f, Ease.Linear, () => called.Add("stopped"));
            _tweens.Move(replaced, Vector3.right, 0.1f, Ease.Linear, () => called.Add("replaced"));
            _tweens.Move(destroyed, Vector3.right, 0.1f, Ease.Linear, () => called.Add("destroyed"));
            _tweens.Move(_box, Vector3.right, 0.1f, Ease.Linear, () =>
            {
                called.Add("first");
                _tweens.Stop(stopped);
                _tweens.Move(replaced, Vector3.zero, 1f);
                Object.DestroyImmediate(destroyed.gameObject);
            });

            _tweens.Tick(0.1f);

            Assert.That(called, Is.EqualTo(new[] { "first" }));
        }

        [Test]
        public void Tick_WhileRunning_MakesNoGarbage()
        {
            _tweens.Move(_box, Vector3.right, 100f);
            _tweens.Scale(_box, 2f, 100f);
            _tweens.Tick(0.1f);

            Assert.That(() => _tweens.Tick(0.1f), Is.Not.AllocatingGCMemory());
        }
    }
}
