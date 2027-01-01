using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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

        // Writing goes through this file first, so a folder with its name makes every write fail.
        private static string SideFile => Path.Combine(Application.persistentDataPath, "save", "icycups.tmp");

        private static string _firstError;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _firstError = null;
            Application.logMessageReceived += KeepFirstError;
            yield return OpenGame();
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= KeepFirstError;
            if (Directory.Exists(SideFile)) Directory.Delete(SideFile);
        }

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

        // The curtain stops fingers by itself. Enter and the arrow keys do not ask what is in front.
        [UnityTest]
        public IEnumerator Play_CurtainClosed_KeyboardIsBlockedUntilItOpens()
        {
            Assert.That(EventSystem.current.sendNavigationEvents, Is.True);

            Click("Play");
            var curtain = GameObject.Find("Fader").GetComponent<Canvas>();
            int frames = 0;
            while (curtain.enabled && frames < 10000)
            {
                Assert.That(EventSystem.current.sendNavigationEvents, Is.False, $"frame {frames}");
                frames++;
                yield return null;
            }

            Assert.That(frames, Is.GreaterThan(1));
            yield return WaitFor("Back");
            Assert.That(EventSystem.current.sendNavigationEvents, Is.True);
        }

        // Loading the scene again is a normal goodbye. Killing the app can only be tried on a device.
        [UnityTest]
        public IEnumerator Taps_SceneLoadedAgainRightAfter_AreStillThere()
        {
            int before = Taps();
            Click("Tap");
            Click("Tap");
            Assert.That(Taps(), Is.EqualTo(before + 2));

            yield return OpenGame();

            Assert.That(Taps(), Is.EqualTo(before + 2));
        }

        [UnityTest]
        public IEnumerator Tap_StorageRefuses_SaysItIsNotSavedUntilItIs()
        {
            Assert.That(Details(), Does.Contain("save: on"));
            int before = Taps();
            if (File.Exists(SideFile)) File.Delete(SideFile); // left behind when the Editor was closed during a write
            Directory.CreateDirectory(SideFile);

            Click("Tap");
            yield return WaitForDetails("save: FAILING");

            Directory.Delete(SideFile);
            yield return WaitForDetails("save: on");
            yield return OpenGame();
            Assert.That(Taps(), Is.EqualTo(before + 1));
        }

        private static IEnumerator WaitForDetails(string wanted)
        {
            // Longer than the pause between two attempts to save.
            float giveUp = Time.realtimeSinceStartup + 2f * LongestWaitSeconds;
            while (!Details().Contains(wanted))
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(giveUp), $"'{wanted}' never appeared, the screen says: {Details()}");
                yield return null;
            }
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

        private static string Details() => GameObject.Find("Details").GetComponent<TMP_Text>().text;

        private static int Taps() => int.Parse(GameObject.Find("TapCount").GetComponent<TMP_Text>().text);
    }
}
