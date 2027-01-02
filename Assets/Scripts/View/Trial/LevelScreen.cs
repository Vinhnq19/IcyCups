using IcyCups.Core;
using MiniKit.Core;
using MiniKit.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace IcyCups.View
{
    /// <summary>Trial screen: the first level's picture, which collapses where it is touched.</summary>
    public sealed class LevelScreen : ScreenView
    {
        private const uint Seed = 1;

        [SerializeField] private GridView _grid;
        [SerializeField] private TextAsset _levels;
        [SerializeField] private Button _back;

        private string[] _picture;
        private Tweens _tweens;
        private Vector3 _restPosition;

        public void Init(Tweens tweens, IScreens screens, IScreen home)
        {
            _tweens = tweens;
            _picture = JsonUtility.FromJson<LevelFile>(_levels.text).levels[0].pic;
            _restPosition = Square.anchoredPosition3D;
            _back.onClick.AddListener(() => screens.Go(home));
        }

        private RectTransform Square => (RectTransform)_grid.transform;

        protected override void OnEnter()
        {
            _grid.Show(IceGrid.FromPicture(_picture, Seed, FallMode.AwakeRows));
            Square.anchoredPosition3D = _restPosition + Vector3.up * 900f;
            _tweens.Move(Square, _restPosition, 0.7f, Ease.OutBack);
        }

        protected override void OnExit() => _tweens.Stop(Square);
    }
}
