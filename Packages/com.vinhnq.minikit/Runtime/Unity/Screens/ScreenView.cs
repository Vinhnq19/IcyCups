using MiniKit.Core;
using UnityEngine;

namespace MiniKit.Unity
{
    /// <summary>A screen that is one object in the scene, switched on while it is shown.</summary>
    public abstract class ScreenView : MonoBehaviour, IScreen
    {
        void IScreen.Enter()
        {
            gameObject.SetActive(true);
            OnEnter();
        }

        void IScreen.Exit()
        {
            // Switched off even if the screen's own clean-up fails, or two screens would show at once.
            try
            {
                OnExit();
            }
            finally
            {
                gameObject.SetActive(false);
            }
        }

        protected virtual void OnEnter() { }

        protected virtual void OnExit() { }
    }
}
