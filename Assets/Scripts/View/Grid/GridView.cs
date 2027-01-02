using IcyCups.Core;
using Unity.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IcyCups.View
{
    /// <summary>Runs an <see cref="IceGrid"/> at 60 ticks a second, draws it as one texture and turns touches into scoops.</summary>
    [RequireComponent(typeof(RawImage))]
    public sealed class GridView : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        private const float TicksPerSecond = 60f;

        // A slow device slows the game down instead of falling further behind each frame.
        private const float MaxTicksPerFrame = 4f;

        private static readonly int FlavourColors = Shader.PropertyToID("_FlavourColors");

        [SerializeField, Min(0)] private int _scoopRadiusGrains = 6;
        [SerializeField, Tooltip("Flavour 1 first, in the order of IceGrid.FlavourLetters.")]
        private Color[] _palette =
        {
            new Color32(0xE8, 0x32, 0x3C, 255), new Color32(0xFF, 0x8A, 0x1F, 255), new Color32(0xFF, 0xD2, 0x1F, 255),
            new Color32(0x3F, 0xA5, 0x35, 255), new Color32(0x2F, 0xD3, 0xC9, 255), new Color32(0x24, 0x56, 0xD6, 255),
            new Color32(0x8A, 0x2F, 0xD0, 255), new Color32(0xFF, 0x6F, 0xB0, 255), new Color32(0xFF, 0xF6, 0xE3, 255)
        };

        private RawImage _image;
        private Texture2D _texture;
        private IceGrid _grid;
        private float _ticksOwed;
        private bool _isDirty;

        private void Awake()
        {
            _image = GetComponent<RawImage>();
            // Linear: the bytes are flavour numbers, and an sRGB texture would bend them.
            _texture = new Texture2D(IceGrid.Size, IceGrid.Size, TextureFormat.R8, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            _image.texture = _texture;

            var colors = new Vector4[_palette.Length + 1];
            for (int i = 0; i < _palette.Length; i++) colors[i + 1] = _palette[i].linear;
            _image.material.SetVectorArray(FlavourColors, colors);
        }

        private void OnDestroy() => Destroy(_texture);

        public void Show(IceGrid grid)
        {
            _grid = grid;
            _ticksOwed = 0f;
            Upload();
        }

        private void Update()
        {
            if (_grid == null) return;
            _ticksOwed = Mathf.Min(_ticksOwed + Time.deltaTime * TicksPerSecond, MaxTicksPerFrame);
            for (; _ticksOwed >= 1f; _ticksOwed--)
            {
                _grid.Step();
                _isDirty |= _grid.MovedLastTick > 0;
            }
            if (_isDirty) Upload();
        }

        public void OnPointerDown(PointerEventData eventData) => Scoop(eventData);

        public void OnDrag(PointerEventData eventData) => Scoop(eventData);

        private void Scoop(PointerEventData eventData)
        {
            var area = (RectTransform)transform;
            if (_grid == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    area, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;
            Vector2 cell = (point - area.rect.min) / area.rect.size * IceGrid.Size;
            _isDirty |= _grid.Scoop(Mathf.FloorToInt(cell.x), Mathf.FloorToInt(cell.y), _scoopRadiusGrains) > 0;
        }

        /// <summary>One byte a grain: flavour in the high four bits, shade in the low four.</summary>
        private void Upload()
        {
            NativeArray<byte> pixels = _texture.GetRawTextureData<byte>();
            var flavours = _grid.Flavours;
            var shades = _grid.Shades;
            for (int i = 0; i < pixels.Length; i++) pixels[i] = (byte)(flavours[i] << 4 | shades[i] >> 4);
            _texture.Apply(false);
            _isDirty = false;
        }
    }
}
