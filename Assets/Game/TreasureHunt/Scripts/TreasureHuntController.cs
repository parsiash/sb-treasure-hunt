using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.TreasureHunt
{
    /// <summary>
    /// Runs the minigame: turns clicks into logic operations, times the openings and keeps the view up to date.
    /// </summary>
    public sealed class TreasureHuntController : IDisposable
    {
        private readonly TreasureHuntSystem _system;
        private readonly TreasureHuntConfig _config;
        private readonly TreasureHuntMinigameView _view;

        private CancellationTokenSource _openingCancellation;

        public TreasureHuntController(
            TreasureHuntSystem system,
            TreasureHuntConfig config,
            TreasureHuntMinigameView view)
        {
            _system = system;
            _config = config;
            _view = view;

            _view.StartClicked += OnStartClicked;
            _view.Round.ChestClicked += OnChestClicked;

            _view.ShowReady();
            _view.SetStartVisible(true);
        }

        /// <summary>Stops listening to the view and cancels any opening in progress.</summary>
        public void Dispose()
        {
            _view.StartClicked -= OnStartClicked;
            _view.Round.ChestClicked -= OnChestClicked;
            CancelOpening();
        }

        private void OnStartClicked()
        {
            int seed = Guid.NewGuid().GetHashCode();
            if (!_system.StartRound(seed).IsSuccess)
            {
                return;
            }

            _view.Round.ShowRound(_system.Model.Chests.Count);
            RefreshView();
        }

        private void OnChestClicked(int chestIndex)
        {
            // Checked before cancelling, so an ignored click never interrupts the current opening.
            if (!_system.CanBeginOpening(chestIndex))
            {
                return;
            }

            CancelOpening();
            _system.BeginOpening(chestIndex, DateTime.UtcNow);
            RefreshView();

            _openingCancellation = new CancellationTokenSource();
            CompleteOpeningAsync(chestIndex, _openingCancellation.Token).Forget();
        }

        private async UniTaskVoid CompleteOpeningAsync(int chestIndex, CancellationToken cancellationToken)
        {
            ChestModel chest = _system.Model.Chests[chestIndex];
            while (DateTime.UtcNow < chest.OpeningEndsAt)
            {
                RefreshChest(chestIndex);

                // Cancelling is a normal outcome here, so it ends the wait instead of throwing.
                bool isCancelled = await UniTask.Yield(cancellationToken).SuppressCancellationThrow();
                if (isCancelled)
                {
                    return;
                }
            }

            _system.CompleteOpening(chestIndex, DateTime.UtcNow);
            RefreshView();
        }

        private void CancelOpening()
        {
            _openingCancellation?.Cancel();
            _openingCancellation?.Dispose();
            _openingCancellation = null;
        }

        private void RefreshView()
        {
            TreasureHuntModel model = _system.Model;
            for (int i = 0; i < model.Chests.Count; i++)
            {
                RefreshChest(i);
            }

            _view.Round.ShowAttempts(model.AttemptsLeft, _config.AttemptCount);
            _view.SetStartVisible(model.Phase != RoundPhase.Playing);
            ShowPhase(model.Phase);
        }

        private void RefreshChest(int chestIndex)
        {
            ChestModel chest = _system.Model.Chests[chestIndex];
            ChestView chestView = _view.Round.Chests[chestIndex];

            switch (chest.State)
            {
                case ChestState.Closed:
                    chestView.ShowClosed();
                    break;
                case ChestState.Opening:
                    chestView.ShowOpening(GetOpeningProgress(chest));
                    break;
                case ChestState.Opened:
                    chestView.ShowOpened(chest.HasReward);
                    break;
            }
        }

        private void ShowPhase(RoundPhase phase)
        {
            switch (phase)
            {
                case RoundPhase.Playing:
                    _view.ShowPlaying();
                    break;
                case RoundPhase.Won:
                    _view.ShowWon();
                    break;
                case RoundPhase.Lost:
                    _view.ShowLost();
                    break;
            }
        }

        private static float GetOpeningProgress(ChestModel chest)
        {
            // Without a duration the opening is already done, and dividing by it would give NaN.
            if (chest.OpeningDuration <= TimeSpan.Zero)
            {
                return 1f;
            }

            return (float)((DateTime.UtcNow - chest.OpeningStartedAt) / chest.OpeningDuration);
        }
    }
}
