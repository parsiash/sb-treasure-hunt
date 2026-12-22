using System;
using Game.Core;
using Game.Economy;

namespace Game.TreasureHunt
{
    /// <summary>
    /// The rules of the minigame. Synchronous and deterministic: the seed and the current UTC time are passed in.
    /// </summary>
    public sealed class TreasureHuntSystem
    {
        private readonly TreasureHuntConfig _config;

        /// <summary>The current or last round, or null before the first one. Each new round replaces it.</summary>
        public TreasureHuntModel Model { get; private set; }

        public TreasureHuntSystem(TreasureHuntConfig config)
        {
            _config = config;
        }

        /// <summary>Starts a new round. The same seed and config always give the same round. Fails while one is being played.</summary>
        public LogicOperationResult StartRound(int seed)
        {
            if (Model?.Phase == RoundPhase.Playing)
            {
                return LogicOperationResult.Fail("A round is already being played.");
            }

            var random = new SeededRandom(seed);
            ChestModel[] chests = CreateChests(random);
            Resource reward = _config.RewardTable.Roll(random);
            Model = new TreasureHuntModel(seed, chests, reward, _config.AttemptCount);
            return LogicOperationResult.Success();
        }

        /// <summary>Checks whether <see cref="BeginOpening"/> would succeed, without changing anything.</summary>
        public bool CanBeginOpening(int chestIndex)
        {
            return Model?.Phase == RoundPhase.Playing && Model.Chests[chestIndex].State == ChestState.Closed;
        }

        /// <summary>
        /// Starts opening a closed chest. Only one chest can be opening at a time, so any other opening chest
        /// closes again without using an attempt.
        /// </summary>
        public LogicOperationResult BeginOpening(int chestIndex, DateTime now)
        {
            if (!CanBeginOpening(chestIndex))
            {
                return LogicOperationResult.Fail($"Chest {chestIndex} is not closed, or no round is being played.");
            }

            // Cancelled here rather than by the caller, so two chests can never be opening at once.
            CancelOpening();

            ChestModel chest = Model.Chests[chestIndex];
            chest.State = ChestState.Opening;
            chest.OpeningStartedAt = now;
            Model.OpeningChestIndex = chestIndex;
            return LogicOperationResult.Success();
        }

        /// <summary>
        /// Completes a chest's opening once its duration has passed. This uses an attempt, win or not,
        /// and ends the round on a win or when no attempts are left.
        /// </summary>
        public LogicOperationResult CompleteOpening(int chestIndex, DateTime now)
        {
            if (Model?.Phase != RoundPhase.Playing)
            {
                return LogicOperationResult.Fail("No round is being played.");
            }

            ChestModel chest = Model.Chests[chestIndex];
            if (chest.State != ChestState.Opening)
            {
                return LogicOperationResult.Fail($"Chest {chestIndex} is not being opened.");
            }

            if (now < chest.OpeningEndsAt)
            {
                return LogicOperationResult.Fail("The opening duration has not passed yet.");
            }

            chest.State = ChestState.Opened;
            Model.OpeningChestIndex = null;
            Model.AttemptsLeft--;

            // Checked before the attempts, so finding the reward on the last attempt still wins.
            if (chest.HasReward)
            {
                Model.Phase = RoundPhase.Won;
            }
            else if (Model.AttemptsLeft == 0)
            {
                Model.Phase = RoundPhase.Lost;
            }

            return LogicOperationResult.Success();
        }

        private void CancelOpening()
        {
            if (Model.OpeningChestIndex is int openingChestIndex)
            {
                Model.Chests[openingChestIndex].State = ChestState.Closed;
                Model.OpeningChestIndex = null;
            }
        }

        private ChestModel[] CreateChests(IRandom random)
        {
            int rewardChestIndex = random.Range(0, _config.ChestCount);
            var chests = new ChestModel[_config.ChestCount];
            for (int i = 0; i < chests.Length; i++)
            {
                chests[i] = new ChestModel(i == rewardChestIndex, _config.OpeningDuration);
            }

            return chests;
        }
    }
}
