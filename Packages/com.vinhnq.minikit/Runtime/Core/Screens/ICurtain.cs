namespace MiniKit.Core
{
    /// <summary>What hides the game while screens change.</summary>
    public interface ICurtain
    {
        /// <param name="amount">0 is fully open, 1 hides everything. Touches are blocked at anything above 0.</param>
        void Cover(float amount);
    }
}
