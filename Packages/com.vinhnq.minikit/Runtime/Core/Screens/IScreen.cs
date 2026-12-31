namespace MiniKit.Core
{
    /// <summary>One full screen of the game. Give it its data through a method of its own before going to it.</summary>
    public interface IScreen
    {
        /// <summary>Runs while the player cannot see anything, so slow work belongs here.</summary>
        void Enter();

        void Exit();
    }
}
