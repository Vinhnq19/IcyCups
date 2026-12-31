using System;
using UnityEngine;

namespace MiniKit.Unity
{
    /// <summary>What the kit needs from the scene.</summary>
    [Serializable]
    public sealed class KitSceneRefs
    {
        [SerializeField] private Fader _fader;
        [SerializeField] private LeaveWatcher _leaveWatcher;

        public KitSceneRefs(Fader fader, LeaveWatcher leaveWatcher)
        {
            _fader = fader;
            _leaveWatcher = leaveWatcher;
        }

        public Fader Fader => _fader;
        public LeaveWatcher LeaveWatcher => _leaveWatcher;
    }
}
