using System;
using MiniKit.Core;
using TMPro;
using global::Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiniKit.Unity
{
    /// <summary>
    /// Frame rate, slowest frame and garbage in a corner of the screen, and a button that erases the save.
    /// It builds itself, so a game needs no prefab for it and pays nothing until somebody asks for it.
    /// </summary>
    public sealed class DebugPanel : MonoBehaviour
    {
        private const int AboveEverything = 1000;

        // A double tap must not count as yes, and neither must a tap long after the question.
        private const float SureAfterSeconds = 0.5f;
        private const float SureUntilSeconds = 4f;

        private static readonly Vector2 Size = new Vector2(620f, 330f);

        private readonly FrameStats _stats = new FrameStats();
        private Func<bool> _eraseSave;
        private ProfilerRecorder _garbage;
        private long _mostGarbage;
        private TMP_Text _rate;
        private TMP_Text _slowest;
        private TMP_Text _garbageLine;
        private TMP_Text _eraseLabel;
        private bool _eraseArmed;
        private float _armedSeconds;

        public bool IsShown => gameObject.activeSelf;

        /// <param name="eraseSave">Erases the save, false when that failed. The scene starts again after it.</param>
        public static DebugPanel Create(Func<bool> eraseSave)
        {
            var made = new GameObject("MiniKit Debug", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var panel = made.AddComponent<DebugPanel>();
            panel._eraseSave = eraseSave;
            panel.Build();
            return panel;
        }

        public void Toggle() => gameObject.SetActive(!IsShown);

        /// <summary>Call once per frame with the real frame time.</summary>
        public void Tick(float deltaSeconds)
        {
            if (!IsShown) return;

            if (_eraseArmed)
            {
                _armedSeconds += deltaSeconds;
                if (_armedSeconds > SureUntilSeconds) Disarm();
            }

            if (_garbage.Valid) _mostGarbage = Math.Max(_mostGarbage, _garbage.LastValue);
            if (!_stats.Add(deltaSeconds)) return;

            // SetText with numbers makes no garbage, so the panel does not disturb what it measures.
            _rate.SetText("{0:1} FPS", _stats.FramesPerSecond);
            _slowest.SetText("slowest {0:1} ms in 5 s", _stats.WorstMilliseconds);
            if (_garbage.Valid) _garbageLine.SetText("garbage {0} B a frame", _mostGarbage);
            _mostGarbage = 0;
        }

        private void OnEnable()
        {
            _garbage = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            Disarm();
        }

        private void OnDisable() => _garbage.Dispose();

        private void Build()
        {
            var canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = AboveEverything;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            Image back = Box("Back", transform, new Color(0f, 0f, 0f, 0.75f));
            // The game below stays playable: only the erase button takes touches.
            back.raycastTarget = false;
            RectTransform corner = back.rectTransform;
            Rect safe = Screen.safeArea;
            corner.anchorMin = corner.anchorMax = new Vector2(safe.xMin / Screen.width, safe.yMax / Screen.height);
            corner.pivot = new Vector2(0f, 1f);
            corner.anchoredPosition = Vector2.zero;
            corner.sizeDelta = Size;

            _rate = Line(corner, 10f, 60f, "...");
            _slowest = Line(corner, 85f, 36f, "");
            _garbageLine = Line(corner, 130f, 36f, "garbage: not measured here");
            string build = Debug.isDebugBuild ? "development build" : "normal build";
            Line(corner, 175f, 30f, $"{build}, {Screen.width} x {Screen.height}");

            Image erase = Box("Erase", corner, new Color32(0xC0, 0x39, 0x2B, 0xFF));
            Place(erase.rectTransform, 230f, 85f);
            erase.gameObject.AddComponent<Button>().onClick.AddListener(Erase);
            _eraseLabel = Line(erase.rectTransform, 20f, 40f, "");
            _eraseLabel.alignment = TextAlignmentOptions.Top;
            Disarm();
        }

        private void Erase()
        {
            if (!_eraseArmed)
            {
                _eraseArmed = true;
                _armedSeconds = 0f;
                _eraseLabel.text = "Sure? Tap again";
                return;
            }

            if (_armedSeconds < SureAfterSeconds) return;

            if (_eraseSave()) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            else _eraseLabel.text = "Could not erase";
            _eraseArmed = false;
        }

        // Runs once before Build, when the label does not exist yet.
        private void Disarm()
        {
            _eraseArmed = false;
            if (_eraseLabel != null) _eraseLabel.text = "Erase save";
        }

        private static Image Box(string name, Transform parent, Color color)
        {
            var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.color = color;
            return image;
        }

        private static TMP_Text Line(RectTransform parent, float top, float size, string text)
        {
            var line = new GameObject("Line", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            line.transform.SetParent(parent, false);
            Place(line.rectTransform, top, size * 1.4f);
            line.fontSize = size;
            line.raycastTarget = false;
            line.text = text;
            return line;
        }

        private static void Place(RectTransform rect, float top, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -top);
            rect.sizeDelta = new Vector2(-40f, height);
        }
    }
}
