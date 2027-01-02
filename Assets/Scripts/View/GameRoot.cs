using MiniKit.Core;
using MiniKit.Unity;
using UnityEngine;

namespace IcyCups.View
{
    /// <summary>
    /// The one place that creates things and hands them to each other. Nothing else sees the whole kit.
    /// </summary>
    public sealed class GameRoot : MonoBehaviour
    {
        [SerializeField] private KitConfig _config;
        [SerializeField] private KitSceneRefs _refs;
        [SerializeField] private HomeScreen _home;
        [SerializeField] private LevelScreen _level;

        private Kit _kit;

        private void Awake()
        {
            _kit = Kit.Create(_config, _refs);

            SaveSection<TrialData> trial = _kit.Save.Open<TrialData>("trial", 1);
            trial.Data.opens++;
            trial.MarkDirty();

            _home.Init(trial, _kit.Save, _kit.SaveLoaded, _kit.Tweens, _kit.Screens, _level);
            _level.Init(_kit.Tweens, _kit.Screens, _home);
            _kit.Screens.Go(_home);
            if (GridBench.IsWanted) gameObject.AddComponent<GridBench>();
        }

        private void Update() => _kit.Tick(Time.unscaledDeltaTime);

        private void OnDestroy() => _kit?.Dispose();
    }
}
