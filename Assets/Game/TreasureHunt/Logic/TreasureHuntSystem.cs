using Game.Core;

namespace Game.TreasureHunt
{
    /// <summary>
    /// The rules of the minigame. Synchronous and deterministic: the seed and the current time are passed in.
    /// </summary>
    public sealed class TreasureHuntSystem
    {
        private readonly TreasureHuntModel _model;
        private readonly TreasureHuntConfig _config;

        public TreasureHuntSystem(TreasureHuntModel model, TreasureHuntConfig config)
        {
            _model = model;
            _config = config;
        }

        /// <summary>Starts a new round. Fails if one is already being played.</summary>
        public LogicOperationResult StartRound(int seed)
        {
            if (_model.Phase == RoundPhase.Playing)
            {
                return LogicOperationResult.Fail("A round is already being played.");
            }

            IRandom random = new SeededRandom(seed);

            _model.Seed = seed;
            _model.Chests = CreateChests(random);
            _model.AttemptsLeft = _config.AttemptCount;
            _model.OpeningChestIndex = null;
            _model.Phase = RoundPhase.Playing;
            return LogicOperationResult.Success();
        }

        /// <summary>Checks whether <see cref="BeginOpening"/> would succeed, without changing anything.</summary>
        public LogicOperationResult CanBeginOpening(int chestIndex)
        {
            if (_model.Phase != RoundPhase.Playing)
            {
                return LogicOperationResult.Fail("No round is being played.");
            }

            if (_model.Chests[chestIndex].State != ChestState.Closed)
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

            if (_model.OpeningChestIndex.HasValue)
            {
                _model.Chests[_model.OpeningChestIndex.Value].State = ChestState.Closed;
            }

            _model.Chests[chestIndex].State = ChestState.Opening;
            _model.OpeningChestIndex = chestIndex;
            _model.OpeningStartedAt = now;
            return LogicOperationResult.Success();
        }

        /// <summary>
        /// Completes the current opening once its duration has passed. This uses an attempt, win or not,
        /// and ends the round on a win or when no attempts are left.
        /// </summary>
        public LogicOperationResult CompleteOpening(double now)
        {
            if (!_model.OpeningChestIndex.HasValue)
            {
                return LogicOperationResult.Fail("No chest is being opened.");
            }

            if (now < _model.OpeningStartedAt + _config.OpeningDurationSeconds)
            {
                return LogicOperationResult.Fail("The opening duration has not passed yet.");
            }

            ChestModel chest = _model.Chests[_model.OpeningChestIndex.Value];
            chest.State = ChestState.Opened;
            _model.OpeningChestIndex = null;
            _model.AttemptsLeft--;

            if (chest.HasReward)
            {
                _model.Phase = RoundPhase.Won;
            }
            else if (_model.AttemptsLeft == 0)
            {
                _model.Phase = RoundPhase.Lost;
            }

            return LogicOperationResult.Success();
        }

        private ChestModel[] CreateChests(IRandom random)
        {
            var chests = new ChestModel[_config.ChestCount];
            for (int i = 0; i < chests.Length; i++)
            {
                chests[i] = new ChestModel();
            }

            chests[random.Range(0, chests.Length)].HasReward = true;
            return chests;
        }
    }
}
