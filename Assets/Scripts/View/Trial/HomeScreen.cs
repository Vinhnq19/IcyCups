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
        private SaveLoadResult _loaded;
        private Tweens _tweens;

        public void Init(SaveSection<TrialData> trial, SaveLoadResult loaded, Tweens tweens, IScreens screens, IScreen level)
        {
            _trial = trial;
            _loaded = loaded;
            _tweens = tweens;
            _tap.onClick.AddListener(AddTap);
            _play.onClick.AddListener(() => screens.Go(level));
        }

        protected override void OnEnter()
        {
            _tapCount.text = _trial.Data.taps.ToString();
            _details.text = $"opened {_trial.Data.opens} times\nsave: {(_trial.IsLocked ? "OFF" : "on")} ({_loaded})\n"
                            + $"version {Application.version}, build {Application.buildGUID}\n{Address()}";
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
