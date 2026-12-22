using Game.Core;

namespace Game.TreasureHunt
{
    /// <summary>
    /// The rules of the minigame. Synchronous and deterministic: the seed and the current time are passed in.
    /// </summary>
    public sealed class TreasureHuntSystem
    {
        private readonly TreasureHuntConfig _config;

        /// <summary>The current round. Each new round replaces it, so don't hold on to it across rounds.</summary>
        public TreasureHuntModel Model { get; private set; }

        public TreasureHuntSystem(TreasureHuntConfig config)
        {
            _config = config;
            Model = new TreasureHuntModel();
        }

        /// <summary>Starts a new round. Fails if one is already being played.</summary>
        public LogicOperationResult StartRound(int seed)
        {
            if (Model.Phase == RoundPhase.Playing)
            {
                return LogicOperationResult.Fail("A round is already being played.");
            }

            Model = new TreasureHuntModel(seed, CreateChests(new SeededRandom(seed)), _config.AttemptCount);
            return LogicOperationResult.Success();
        }

        /// <summary>Checks whether <see cref="BeginOpening"/> would succeed, without changing anything.</summary>
        public LogicOperationResult CanBeginOpening(int chestIndex)
        {
            if (Model.Phase != RoundPhase.Playing)
            {
                return LogicOperationResult.Fail("No round is being played.");
            }

            if (Model.Chests[chestIndex].State != ChestState.Closed)
            {
                return LogicOperationResult.Fail($"Chest {chestIndex} is not closed.");
            }

            return LogicOperationResult.Success();
        }

        /// <summary>
        /// Starts opening a closed chest. If another chest is opening, it closes again without using an attempt.
        /// </summary>
        public LogicOperationResult BeginOpening(int chestIndex, double now)
        {
            LogicOperationResult canBegin = CanBeginOpening(chestIndex);
            if (!canBegin.IsSuccess)
            {
                return canBegin;
            }

            if (Model.OpeningChestIndex.HasValue)
            {
                Model.Chests[Model.OpeningChestIndex.Value].State = ChestState.Closed;
            }

            Model.Chests[chestIndex].State = ChestState.Opening;
            Model.OpeningChestIndex = chestIndex;
            Model.OpeningStartedAt = now;
            return LogicOperationResult.Success();
        }

        /// <summary>
        /// Completes the current opening once its duration has passed. This uses an attempt, win or not,
        /// and ends the round on a win or when no attempts are left.
        /// </summary>
        public LogicOperationResult CompleteOpening(double now)
        {
            if (!Model.OpeningChestIndex.HasValue)
            {
                return LogicOperationResult.Fail("No chest is being opened.");
            }

            if (now < Model.OpeningStartedAt + _config.OpeningDurationSeconds)
            {
                return LogicOperationResult.Fail("The opening duration has not passed yet.");
            }

            ChestModel chest = Model.Chests[Model.OpeningChestIndex.Value];
            chest.State = ChestState.Opened;
            Model.OpeningChestIndex = null;
            Model.AttemptsLeft--;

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

        private ChestModel[] CreateChests(IRandom random)
        {
            int rewardChestIndex = random.Range(0, _config.ChestCount);
            var chests = new ChestModel[_config.ChestCount];
            for (int i = 0; i < chests.Length; i++)
            {
                chests[i] = new ChestModel(hasReward: i == rewardChestIndex);
            }

            return chests;
        }
    }
}
