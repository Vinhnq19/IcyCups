using System;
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
