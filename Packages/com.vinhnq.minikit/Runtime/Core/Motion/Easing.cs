namespace MiniKit.Core
{
    public static class Easing
    {
        // The usual amount: about 10% past the end.
        private const float Overshoot = 1.70158f;

        /// <param name="t">Part of the time that has passed. Outside 0..1 it is clamped.</param>
        /// <returns>Part of the way covered: 0 at the start and 1 at the end, exactly.</returns>
        public static float Evaluate(Ease ease, float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;

            float left = 1f - t;
            switch (ease)
            {
                case Ease.InQuad: return t * t;
                case Ease.OutQuad: return 1f - left * left;
                case Ease.InOutQuad: return t < 0.5f ? 2f * t * t : 1f - 2f * left * left;
                case Ease.OutCubic: return 1f - left * left * left;
                case Ease.OutBack: return 1f - left * left * ((Overshoot + 1f) * left - Overshoot);
                default: return t;
            }
        }
    }
}
