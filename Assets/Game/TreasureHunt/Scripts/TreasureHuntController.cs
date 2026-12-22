using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Core;
using Game.Rewards;

namespace Game.TreasureHunt
{
    /// <summary>
    /// Runs the minigame: turns clicks into logic operations, times the openings and shows what each one changed.
    /// </summary>
    public sealed class TreasureHuntController : IDisposable
    {
        private readonly TreasureHuntSystem _system;
        private readonly TreasureHuntConfig _config;
        private readonly RewardSystem _rewardSystem;
        private readonly ITreasureHuntView _view;
        private readonly ITime _time;
        private readonly ILogger _logger;

        private CancellationTokenSource _openingCancellation;

        public TreasureHuntController(
            TreasureHuntSystem system,
            TreasureHuntConfig config,
            RewardSystem rewardSystem,
            ITreasureHuntView view,
            ITime time,
            ILogger logger)
        {
            _system = system;
            _config = config;
            _rewardSystem = rewardSystem;
            _view = view;
            _time = time;
            _logger = logger;

            _view.StartClicked += OnStartClicked;
            _view.ChestClicked += OnChestClicked;

            _view.ShowStatus(TreasureHuntViewStatus.Ready);
            _view.SetStartVisible(true);
        }

        /// <summary>Stops listening to the view and cancels any opening in progress.</summary>
        public void Dispose()
        {
            _view.StartClicked -= OnStartClicked;
            _view.ChestClicked -= OnChestClicked;
            CancelOpening();
        }

        private void OnStartClicked()
        {
            int seed = Guid.NewGuid().GetHashCode();
            if (!_system.StartRound(seed).IsSuccess)
            {
                return;
            }

            _view.ShowRound(_system.Model.Chests.Count);
            ShowAttempts();
            ShowPhase();
        }

        private void OnChestClicked(int chestIndex)
        {
            // Checked before cancelling, so an ignored click never interrupts the current opening.
            if (!_system.CanBeginOpening(chestIndex))
            {
                return;
            }

            // Read before BeginOpening, which closes this chest and replaces the index.
            int? cancelledChestIndex = _system.Model.OpeningChestIndex;

            CancelOpening();
            _system.BeginOpening(chestIndex, _time.UtcNow);

            if (cancelledChestIndex.HasValue)
            {
                _view.ShowChestStatus(cancelledChestIndex.Value, ChestViewStatus.Closed);
            }

            _view.ShowChestStatus(chestIndex, ChestViewStatus.Opening);

            _openingCancellation = new CancellationTokenSource();

            // Forget marks this as deliberately not awaited: the click handler returns now, and the token ends the opening.
            CompleteOpeningAsync(chestIndex, _openingCancellation.Token).Forget();
        }

        private async UniTaskVoid CompleteOpeningAsync(int chestIndex, CancellationToken cancellationToken)
        {
            ChestModel chest = _system.Model.Chests[chestIndex];

            DateTime now = _time.UtcNow;
            while (now < chest.OpeningEndsAt)
            {
                _view.SetChestOpeningProgress(chestIndex, GetOpeningProgress(chest, now));

                // Cancelling is a normal outcome here, so it ends the wait instead of throwing.
                bool isCancelled = await UniTask.Yield(cancellationToken).SuppressCancellationThrow();
                if (isCancelled)
                {
                    return;
                }

                now = _time.UtcNow;
            }

            _system.CompleteOpening(chestIndex, now);
            _view.ShowChestStatus(chestIndex, chest.HasReward ? ChestViewStatus.OpenedWithReward : ChestViewStatus.OpenedEmpty);
            ShowAttempts();

            // This opening ended the round, so the win is seen, and the reward given, only once.
            if (_system.Model.Phase == RoundPhase.Won)
            {
                GrantReward();
            }

            if (_system.Model.Phase != RoundPhase.Playing)
            {
                ShowPhase();
            }
        }

        private void GrantReward()
        {
            LogicOperationResult result = _rewardSystem.Grant(_system.Model.Reward);
            if (!result.IsSuccess)
            {
                _logger.Error($"The round's reward was not given: {result.ErrorMessage}");
            }
        }

        private void CancelOpening()
        {
            _openingCancellation?.Cancel();
            _openingCancellation?.Dispose();
            _openingCancellation = null;
        }

        private void ShowAttempts()
        {
            _view.ShowAttempts(_system.Model.AttemptsLeft, _config.AttemptCount);
        }

        private void ShowPhase()
        {
            RoundPhase phase = _system.Model.Phase;
            _view.SetStartVisible(phase != RoundPhase.Playing);
            _view.ShowStatus(GetViewStatus(phase));
        }

        private static TreasureHuntViewStatus GetViewStatus(RoundPhase phase)
        {
            return phase switch
            {
                RoundPhase.Playing => TreasureHuntViewStatus.Playing,
                RoundPhase.Won => TreasureHuntViewStatus.Won,
                RoundPhase.Lost => TreasureHuntViewStatus.Lost,
                _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, null)
            };
        }

        private static float GetOpeningProgress(ChestModel chest, DateTime now)
        {
            return (float)((now - chest.OpeningStartedAt) / chest.OpeningDuration);
        }
    }
}
