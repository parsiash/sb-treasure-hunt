using System;

namespace Game.TreasureHunt
{
    /// <summary>
    /// Everything the controller needs from the minigame screen. Chests are addressed by index, so the controller
    /// doesn't depend on how the screen is built.
    /// </summary>
    public interface ITreasureHuntView
    {
        event Action StartClicked;

        /// <summary>Raised with the chest's index on every click, whatever the chest is showing.</summary>
        event Action<int> ChestClicked;

        void SetStartVisible(bool isVisible);
        void ShowReady();
        void ShowPlaying();
        void ShowWon();
        void ShowLost();

        /// <summary>Replaces any chests from the previous round with new, closed ones.</summary>
        void ShowRound(int chestCount);
        void ShowAttempts(int attemptsLeft, int attemptCount);

        void ShowChestClosed(int chestIndex);
        void ShowChestOpening(int chestIndex);

        /// <summary>Moves the progress bar of an opening chest. Progress goes from 0 to 1.</summary>
        void SetChestOpeningProgress(int chestIndex, float progress);
        void ShowChestOpened(int chestIndex, bool hasReward);
    }
}
