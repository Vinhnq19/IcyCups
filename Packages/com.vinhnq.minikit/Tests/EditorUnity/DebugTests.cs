using System;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MiniKit.Unity.Tests
{
    public sealed class DebugTests
    {
        private DebugPanel _panel;
        private bool _erased;

        [SetUp]
        public void SetUp()
        {
            _erased = false;
            _panel = DebugPanel.Create(() =>
            {
                _erased = true;
                return false;
            });
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_panel.gameObject);

        private bool Shows(string text) =>
            Array.Exists(_panel.GetComponentsInChildren<TMP_Text>(true), line => line.GetParsedText().Contains(text));

        [TestCase("https://site.io/game/?debug", true)]
        [TestCase("https://site.io/game/?a=1&debug=1", true)]
        [TestCase("https://site.io/game/", false)]
        [TestCase("https://site.io/debug/?a=debug", false)]
        [TestCase("https://site.io/?debugger", false)]
        [TestCase("", false)]
        [TestCase(null, false)]
        public void IsInAddress_OnlyTheParameterCounts(string address, bool expected) =>
            Assert.That(DebugRequest.IsInAddress(address), Is.EqualTo(expected));

        [Test]
        public void DebugRequest_ThreeFingersHeldForASecond_AsksOnce()
        {
            var request = new DebugRequest(() => 3);

            // Eighths add up exactly. The first frame only notices the fingers, so a second is over at frame 9.
            var askedAt = new List<int>();
            for (int frame = 1; frame <= 40; frame++) if (request.Tick(0.125f)) askedAt.Add(frame);

            Assert.That(askedAt, Is.EqualTo(new[] { 9 }));
        }

        // The frame that first sees the fingers lasted long before they came down.
        [Test]
        public void DebugRequest_FingersComeDownDuringAHitch_TheHitchDoesNotCount()
        {
            int fingers = 0;
            var request = new DebugRequest(() => fingers);
            request.Tick(0.02f);

            fingers = 3;
            Assert.That(request.Tick(2f), Is.False);
            Assert.That(request.Tick(0.5f), Is.False);
            Assert.That(request.Tick(0.6f), Is.True);
        }

        [Test]
        public void DebugRequest_FingersLifted_StartsOver()
        {
            int fingers = 3;
            var request = new DebugRequest(() => fingers);
            request.Tick(0.1f);
            request.Tick(0.9f);

            fingers = 2;
            request.Tick(0.1f);
            fingers = 3;

            Assert.That(request.Tick(0.9f), Is.False);
            Assert.That(request.Tick(0.9f), Is.False);
            Assert.That(request.Tick(0.2f), Is.True);
        }

        [Test]
        public void Tick_AfterOneSecond_ShowsTheRate()
        {
            for (int i = 0; i < 64; i++) _panel.Tick(1f / 64f);
            Canvas.ForceUpdateCanvases();

            Assert.That(Shows("64.0 FPS"), Is.True);
            Assert.That(Shows("slowest 15.6 ms"), Is.True);
        }

        [Test]
        public void Erase_NeedsTwoSeparateTapsAndTellsWhenItFailed()
        {
            Button erase = _panel.GetComponentInChildren<Button>();

            erase.onClick.Invoke();
            erase.onClick.Invoke();
            Assert.That(_erased, Is.False, "a double tap is not an answer");
            _panel.Tick(0.6f);
            erase.onClick.Invoke();

            Assert.That(_erased, Is.True);
            Canvas.ForceUpdateCanvases();
            Assert.That(Shows("Could not erase"), Is.True);
        }

        [Test]
        public void Erase_SecondTapMuchLater_AsksAgain()
        {
            Button erase = _panel.GetComponentInChildren<Button>();

            erase.onClick.Invoke();
            _panel.Tick(5f);
            erase.onClick.Invoke();

            Assert.That(_erased, Is.False);
        }

        [Test]
        public void Toggle_Hidden_TicksDoNothing()
        {
            _panel.Toggle();
            Assert.That(_panel.IsShown, Is.False);
            _panel.Tick(2f);
            Assert.That(Array.Exists(_panel.GetComponentsInChildren<TMP_Text>(true), line => line.text.Contains("FPS")), Is.False);

            _panel.Toggle();
            Assert.That(_panel.IsShown, Is.True);
        }
    }
}
