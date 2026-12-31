using MiniKit.Core;
using UnityEngine;

namespace MiniKit.Unity
{
    /// <summary>A full-screen image on a canvas above everything else.</summary>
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
        }

        private void Reset()
        {
            _canvas = GetComponent<Canvas>();
            _group = GetComponent<CanvasGroup>();
        }
    }
}
