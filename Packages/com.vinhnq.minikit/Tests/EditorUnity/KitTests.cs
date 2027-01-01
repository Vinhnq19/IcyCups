using System;
using System.Reflection;
using MiniKit.Core;
using MiniKit.Core.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;
using Object = UnityEngine.Object;

namespace MiniKit.Unity.Tests
{
    public sealed class KitTests
    {
        [Serializable]
        private sealed class Progress
        {
            public int level;
        }

        [Serializable]
        private sealed class Note
        {
            public string text;
        }

        private sealed class PlainScreen : IScreen
        {
            public void Enter() { }
            public void Exit() { }
        }

        private KitConfig _config;
        private GameObject _object;
        private Fader _fader;
        private MemorySaveStore _store;
        private Kit _kit;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<KitConfig>();
            Set(_config, "_saveName", "test");
            _object = new GameObject("kit", typeof(Canvas), typeof(CanvasGroup), typeof(Fader), typeof(LeaveWatcher));
            _fader = _object.GetComponent<Fader>();
            _store = new MemorySaveStore();
            _kit = Kit.Create(_config, new KitSceneRefs(_fader, _object.GetComponent<LeaveWatcher>()), _store);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_object);
            Object.DestroyImmediate(_config);
        }

        private static void Set(Object target, string field, string value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).stringValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // What the next start of the game would read.
        private int SavedLevel() =>
            new SaveService(_store, new UnityJsonCodec(), "test").Open<Progress>("progress", 1).Data.level;

        // Unity only delivers this message in Play mode, so the test calls the same method itself.
        private void PauseApp() => Tell("OnApplicationPause", true);

        private void Tell(string message, bool value)
        {
            MethodInfo method = typeof(LeaveWatcher).GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null, $"LeaveWatcher does not listen to {message}");
            method.Invoke(_object.GetComponent<LeaveWatcher>(), new object[] { value });
        }

        private SaveSection<Progress> ChangeProgress(int level)
        {
            SaveSection<Progress> progress = _kit.Save.Open<Progress>("progress", 1);
            progress.Data.level = level;
            progress.MarkDirty();
            return progress;
        }

        [Test]
        public void Tick_HalfASecondAfterAChange_WritesTheSave()
        {
            ChangeProgress(7);
            _kit.Tick(0.3f);
            Assert.That(_store.Writes, Is.Empty);

            _kit.Tick(0.3f);

            Assert.That(SavedLevel(), Is.EqualTo(7));
        }

        [Test]
        public void Leaving_WithAChangeWaiting_WritesAtOnce()
        {
            ChangeProgress(8);

            PauseApp();

            Assert.That(SavedLevel(), Is.EqualTo(8));
        }

        // Split screen or a notification: Android takes the focus away without a pause.
        [Test]
        public void FocusLost_WithAChangeWaiting_WritesAtOnce()
        {
            ChangeProgress(8);

            Tell("OnApplicationFocus", true);
            Assert.That(_store.Writes, Is.Empty);
            Tell("OnApplicationFocus", false);

            Assert.That(SavedLevel(), Is.EqualTo(8));
        }

        [Test]
        public void Dispose_WritesAndStopsListening()
        {
            SaveSection<Progress> progress = ChangeProgress(9);
            _kit.Dispose();
            Assert.That(SavedLevel(), Is.EqualTo(9));
            int writes = _store.Writes.Count;

            // Unchanged data would not be written anyway.
            progress.Data.level = 10;
            progress.MarkDirty();
            PauseApp();

            Assert.That(_store.Writes, Has.Count.EqualTo(writes));
        }

        [Test]
        public void Tick_ScreenChange_MovesTheRealFader()
        {
            Assert.That(_object.GetComponent<Canvas>().enabled, Is.True);
            Assert.That(_object.GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f));

            _kit.Screens.Go(new PlainScreen());
            for (int i = 0; i < 10; i++) _kit.Tick(0.1f);

            Assert.That(_kit.Screens.IsBusy, Is.False);
            Assert.That(_object.GetComponent<Canvas>().enabled, Is.False);
        }

        [Test]
        public void Tick_NothingHappening_MakesNoGarbage()
        {
            _kit.Screens.Go(new PlainScreen());
            for (int i = 0; i < 10; i++) _kit.Tick(0.1f);

            Assert.That(() => _kit.Tick(0.016f), Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void UnityJsonCodec_TextWithQuotesAndVietnamese_ComesBackTheSame()
        {
            var codec = new UnityJsonCodec();
            var note = new Note { text = "{\"tên\":\"đá \\\"bào\\\"\"}\n" };

            Note back = codec.Decode<Note>(codec.Encode(note));

            Assert.That(back.text, Is.EqualTo(note.text));
        }
    }
}
