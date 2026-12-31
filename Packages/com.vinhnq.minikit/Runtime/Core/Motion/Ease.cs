namespace MiniKit.Core
{
    /// <summary>How a movement spreads over its time.</summary>
    public enum Ease
    {
        Linear,
        InQuad,
        OutQuad,
        InOutQuad,
        OutCubic,

        /// <summary>Goes a little past the end and comes back, for things that pop in.</summary>
        OutBack
    }
}
