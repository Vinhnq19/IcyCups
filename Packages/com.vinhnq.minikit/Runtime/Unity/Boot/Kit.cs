using System;
using System.IO;
using MiniKit.Core;
using UnityEngine;

namespace MiniKit.Unity
{
    /// <summary>
    /// Builds the services in order and ticks them. Only the game's root may hold this object: every other class
    /// receives the one or two services it needs, so its constructor or Init shows what it depends on.
    /// </summary>
    public sealed class Kit : IDisposable
    {
        // After a long hitch, motion continues from where it was instead of jumping to its end.
        private const float LongestMotionStepSeconds = 0.1f;

        private readonly SaveService _save;
        private readonly ScreenFlow _screens;
        private readonly LeaveWatcher _leaveWatcher;
        private readonly DebugRequest _debugRequest = new DebugRequest();

        private DebugPanel _debugPanel;

        private Kit(KitConfig config, KitSceneRefs refs, ISaveStore store)
        {
            Clock = new SystemClock();
            _save = new SaveService(store, new UnityJsonCodec(), config.SaveName, Debug.LogWarning);
            Tweens = new Tweens();
            _screens = new ScreenFlow(refs.Fader, config.FadeOutSeconds, config.FadeInSeconds, Debug.LogException);
            _leaveWatcher = refs.LeaveWatcher;
            _leaveWatcher.Leaving += SaveNow;
            if (DebugRequest.WantedAtStart) ToggleDebugPanel();
        }

        public IClock Clock { get; }
        public ISave Save => _save;
        public SaveLoadResult SaveLoaded => _save.Loaded;
        public Tweens Tweens { get; }
        public IScreens Screens => _screens;

        /// <param name="store">Leave out for the platform's own storage.</param>
        public static Kit Create(KitConfig config, KitSceneRefs refs, ISaveStore store = null)
        {
            // An empty Inspector field should name itself instead of failing somewhere inside.
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (refs == null) throw new ArgumentNullException(nameof(refs));
            if (refs.Fader == null) throw new ArgumentNullException(nameof(refs), "The scene has no Fader set.");
            if (refs.LeaveWatcher == null) throw new ArgumentNullException(nameof(refs), "The scene has no LeaveWatcher set.");
            AskForFrameRate(config.PhoneFramesPerSecond);
            return new Kit(config, refs, store ?? PlatformStore());
        }

        /// <summary>The only update in the kit. Call once per frame with unscaled time.</summary>
        public void Tick(float deltaSeconds)
        {
            _save.Tick(deltaSeconds);
            float motionStep = Mathf.Min(deltaSeconds, LongestMotionStepSeconds);
            Tweens.Tick(motionStep);
            _screens.Tick(motionStep);
            if (_debugRequest.Tick(deltaSeconds)) ToggleDebugPanel();
            if (_debugPanel != null) _debugPanel.Tick(deltaSeconds);
        }

        public void Dispose()
        {
            _leaveWatcher.Leaving -= SaveNow;
            SaveNow();
        }

        private void ToggleDebugPanel()
        {
            if (_debugPanel == null) _debugPanel = DebugPanel.Create(_save.Erase);
            else _debugPanel.Toggle();
        }

        private static void AskForFrameRate(int wished)
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Application.targetFrameRate = FrameRate.For(Screen.currentResolution.refreshRateRatio.value, wished);
#endif
        }

        private void SaveNow() => _save.Flush();

        private static ISaveStore PlatformStore()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new WebSaveStore();
#else
            return new FileSaveStore(Path.Combine(Application.persistentDataPath, "save"));
#endif
        }
    }
}
