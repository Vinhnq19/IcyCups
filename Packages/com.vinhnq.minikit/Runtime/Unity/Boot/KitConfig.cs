using UnityEngine;

namespace MiniKit.Unity
{
    [CreateAssetMenu(menuName = "MiniKit/Kit Config", fileName = "KitConfig")]
    public sealed class KitConfig : ScriptableObject
    {
        [Tooltip("Unique to the game: games on one web address share the browser's storage. Never change it after release.")]
        [SerializeField] private string _saveName;
        [SerializeField, Min(0f)] private float _fadeOutSeconds = 0.18f;
        [SerializeField, Min(0f)] private float _fadeInSeconds = 0.25f;

        [Tooltip("Phones run at a lower rate when nothing is asked for. Browsers and the Editor choose their own.")]
        [SerializeField, Min(1)] private int _phoneFramesPerSecond = 60;

        public string SaveName => _saveName;
        public float FadeOutSeconds => _fadeOutSeconds;
        public float FadeInSeconds => _fadeInSeconds;
        public int PhoneFramesPerSecond => _phoneFramesPerSecond;
    }
}
