using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace MiniKit.Unity
{
    /// <summary>
    /// Knows when somebody wants the debug panel. Players never see a button for it: development builds show it at
    /// once, a web page shows it with ?debug in its address, F1 or three fingers held for a second switch it.
    /// </summary>
    public sealed class DebugRequest
    {
        private const int Fingers = 3;
        private const float HoldSeconds = 1f;

        private readonly Func<int> _pressedFingers;
        private bool _holding;
        private float _held;

        /// <param name="pressedFingers">Leave out for the real touch screen.</param>
        public DebugRequest(Func<int> pressedFingers = null) => _pressedFingers = pressedFingers ?? PressedFingers;

        // The Editor counts as a development build, but there the panel would always be in the way.
        public static bool WantedAtStart =>
            (Debug.isDebugBuild && !Application.isEditor) || IsInAddress(Application.absoluteURL);

        /// <summary>True for the word "debug" as a parameter: page?debug or page?a=1&amp;debug=1.</summary>
        public static bool IsInAddress(string address)
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out Uri uri)) return false;
            foreach (string part in uri.Query.TrimStart('?').Split('&'))
            {
                if (part == "debug" || part.StartsWith("debug=", StringComparison.Ordinal)) return true;
            }

            return false;
        }

        /// <summary>Call once per frame. True in the one frame where the panel should appear or go away.</summary>
        public bool Tick(float deltaSeconds)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame) return true;

            // The frame that first sees the fingers started before they came down, so its time does not count.
            bool wasHolding = _holding;
            _holding = _pressedFingers() >= Fingers;
            float before = _held;
            _held = wasHolding && _holding ? _held + deltaSeconds : 0f;
            return before < HoldSeconds && _held >= HoldSeconds;
        }

        private static int PressedFingers()
        {
            Touchscreen screen = Touchscreen.current;
            if (screen == null) return 0;

            int pressed = 0;
            for (int i = 0; i < screen.touches.Count; i++)
            {
                TouchControl touch = screen.touches[i];
                if (touch.press.isPressed) pressed++;
            }

            return pressed;
        }
    }
}
