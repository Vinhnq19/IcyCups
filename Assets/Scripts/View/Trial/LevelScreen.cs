using MiniKit.Core;
using MiniKit.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace IcyCups.View
{
    /// <summary>Trial screen: an empty square where the ice will be.</summary>
    public sealed class LevelScreen : ScreenView
    {
        [SerializeField] private RectTransform _square;
        [SerializeField] private Button _back;

        private Tweens _tweens;
        private Vector3 _restPosition;

        public void Init(Tweens tweens, IScreens screens, IScreen home)
        {
            _tweens = tweens;
            _restPosition = _square.anchoredPosition3D;
            _back.onClick.AddListener(() => screens.Go(home));
        }

        protected override void OnEnter()
        {
            _square.anchoredPosition3D = _restPosition + Vector3.up * 900f;
            _tweens.Move(_square, _restPosition, 0.7f, Ease.OutBack);
        }

        protected override void OnExit() => _tweens.Stop(_square);
    }
}
