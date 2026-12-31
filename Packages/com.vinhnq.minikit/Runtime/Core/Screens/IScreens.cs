namespace MiniKit.Core
{
    public interface IScreens
    {
        IScreen Current { get; }

        /// <summary>True from <see cref="Go"/> until the new screen is fully visible.</summary>
        bool IsBusy { get; }

        /// <summary>
        /// Leaves the current screen for another one, or restarts it when given the same one.
        /// False, and nothing happens, while a change is still running, so a double tap opens one screen.
        /// </summary>
        bool Go(IScreen next);
    }
}
