using System;
using MiniKit.Core;
using MiniKit.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IcyCups.View
{
    /// <summary>
    /// Trial screen: proves that taps, screen changes and saves work on a real device. Its text is for the
    /// developer, so it is not in the text table.
    /// </summary>
    public sealed class HomeScreen : ScreenView
    {
        [SerializeField] private TMP_Text _tapCount;
        [SerializeField] private TMP_Text _details;
        [SerializeField] private Button _tap;
        [SerializeField] private Button _play;

        private SaveSection<TrialData> _trial;
        private ISave _save;
        private SaveLoadResult _loaded;
        private Tweens _tweens;

        public void Init(SaveSection<TrialData> trial, ISave save, SaveLoadResult loaded, Tweens tweens, IScreens screens,
            IScreen level)
        {
            _trial = trial;
            _save = save;
            _loaded = loaded;
            _tweens = tweens;
            _tap.onClick.AddListener(AddTap);
            _play.onClick.AddListener(() => screens.Go(level));
        }

        protected override void OnEnter()
        {
            _tapCount.text = _trial.Data.taps.ToString();
            _save.StatusChanged += ShowDetails;
            ShowDetails();
        }

        protected override void OnExit() => _save.StatusChanged -= ShowDetails;

        private void ShowDetails()
        {
            // The last save runs while the scene is being destroyed, and this text may already be gone.
            if (_details == null) return;
            _details.text = $"opened {_trial.Data.opens} times\nsave: {SaveState()} ({_loaded})\n"
                            + $"version {Application.version}, build {Application.buildGUID}\n{Address()}";
        }

        private string SaveState()
        {
            if (_trial.IsLocked) return "OFF";
            switch (_save.Status)
            {
                case SaveStatus.Working: return "on";
                case SaveStatus.Failing: return "FAILING, trying again";
                case SaveStatus.ChangedElsewhere: return "OFF, open somewhere else too";
                default: return "OFF";
            }
        }

        private void AddTap()
        {
            _trial.Data.taps++;
            _trial.MarkDirty();
            _tapCount.text = _trial.Data.taps.ToString();
            _tapCount.transform.localScale = Vector3.one * 1.4f;
            _tweens.Scale(_tapCount.transform, 1f, 0.25f, Ease.OutBack);
        }

        // Browser storage belongs to the address, so a lost save is explained by a changed one.
        private static string Address() =>
            Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out Uri uri) ? uri.Host + uri.AbsolutePath : "not a web page";
    }
}
