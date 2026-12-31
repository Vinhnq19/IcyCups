using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace IcyCups.PlayTests
{
    /// <summary>
    /// Runs the real scene with the real save file of this machine, so it compares counts instead of expecting fixed ones.
    /// </summary>
    public sealed class MainSceneTests
    {
        private const float LongestWaitSeconds = 5f;

        private static string _firstError;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _firstError = null;
            Application.logMessageReceived += KeepFirstError;
            yield return OpenGame();
        }

        [TearDown]
        public void TearDown() => Application.logMessageReceived -= KeepFirstError;

        [UnityTest]
        public IEnumerator Play_ThenBack_ShowsOneScreenAtATime()
        {
            Click("Play");
            Click("Play");
            yield return WaitFor("Back");
            Assert.That(GameObject.Find("Home"), Is.Null);

            Click("Back");
            yield return WaitFor("Tap");
            Assert.That(GameObject.Find("Level"), Is.Null);
        }

        [UnityTest]
        public IEnumerator Taps_GameClosedRightAfter_AreThereNextTime()
        {
            int before = Taps();
            Click("Tap");
            Click("Tap");
            Assert.That(Taps(), Is.EqualTo(before + 2));

            yield return OpenGame();

            Assert.That(Taps(), Is.EqualTo(before + 2));
        }

        private static IEnumerator OpenGame()
        {
            yield return SceneManager.LoadSceneAsync("Main");
            yield return WaitFor("Tap");
        }

        private static IEnumerator WaitFor(string name)
        {
            float giveUp = Time.realtimeSinceStartup + LongestWaitSeconds;
            // The curtain is also gone when its canvas is off, and only then can a player tap.
            while (GameObject.Find(name) == null || GameObject.Find("Fader").GetComponent<Canvas>().enabled)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(giveUp),
                    $"'{name}' never became usable. Found: {GameObject.Find(name) != null}, scene: {SceneManager.GetActiveScene().name}, "
                    + $"first error: {_firstError ?? "none"}");
                yield return null;
            }
        }

        private static void KeepFirstError(string message, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error) _firstError ??= message + "\n" + stack;
        }

        private static void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();

        private static int Taps() => int.Parse(GameObject.Find("TapCount").GetComponent<TMP_Text>().text);
    }
}
