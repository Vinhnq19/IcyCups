using MiniKit.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MiniKit.Unity
{
    /// <summary>
    /// A full-screen image on a canvas above everything else. It also decides whether the EventSystem takes keys.
    /// </summary>
    [RequireComponent(typeof(Canvas), typeof(CanvasGroup))]
    public sealed class Fader : MonoBehaviour, ICurtain
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private CanvasGroup _group;

        public void Cover(float amount)
        {
            _group.alpha = amount;
            // A canvas that is off costs nothing to draw and lets touches through.
            _canvas.enabled = amount > 0f;

            // Enter and the arrow keys go to the selected button, whatever is drawn over it.
            EventSystem events = EventSystem.current;
            if (events != null) events.sendNavigationEvents = amount <= 0f;
        }

        private void Reset()
        {
            _canvas = GetComponent<Canvas>();
            _group = GetComponent<CanvasGroup>();
        }
    }
}
