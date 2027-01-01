using System;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MiniKit.Unity
{
    /// <summary>
    /// Says when the player may be leaving, on every platform. Closing a browser tab does not reach
    /// OnApplicationQuit, so on the web the page itself is asked. The name of the game object must be unique.
    /// </summary>
    public sealed class LeaveWatcher : MonoBehaviour
    {
        /// <summary>Can be raised several times in a row, and the player may come back.</summary>
        public event Action Leaving;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void MiniKitWeb_ListenForHide(string objectName, string methodName);

        private void Awake() => MiniKitWeb_ListenForHide(name, nameof(OnPageHidden));

        // Called by name from MiniKitWeb.jslib, which the build's code stripping cannot see.
        [UnityEngine.Scripting.Preserve]
        private void OnPageHidden() => Leaving?.Invoke();
#endif

        private void OnApplicationPause(bool paused)
        {
            if (paused) Leaving?.Invoke();
        }

        // Split screen or a system window takes the focus without a pause, and the app can be closed from there.
        private void OnApplicationFocus(bool focused)
        {
            if (!focused) Leaving?.Invoke();
        }

        private void OnApplicationQuit() => Leaving?.Invoke();
    }
}
