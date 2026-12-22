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

        /// <summary>Starts a new round. Returns false, changing nothing, if one is already being played.</summary>
        public bool StartRound(int seed)
        {
            if (_model.Phase == RoundPhase.Playing)
            {
                return false;
            }

            IRandom random = new SeededRandom(seed);

            _model.Seed = seed;
            _model.Chests = CreateChests(random);
            _model.AttemptsLeft = _config.AttemptCount;
            _model.OpeningChestIndex = null;
            _model.Phase = RoundPhase.Playing;
            return true;
        }

        public bool CanBeginOpening(int chestIndex)
        {
            return _model.Phase == RoundPhase.Playing && _model.Chests[chestIndex].State == ChestState.Closed;
        }

        /// <summary>
        /// Starts opening a closed chest. If another chest is opening, it closes again without using an attempt.
        /// </summary>
        public BeginOpeningResult BeginOpening(int chestIndex, double now)
        {
            if (!CanBeginOpening(chestIndex))
            {
                return new BeginOpeningResult(false, null);
            }

            int? cancelledChestIndex = _model.OpeningChestIndex;
            if (cancelledChestIndex.HasValue)
            {
                _model.Chests[cancelledChestIndex.Value].State = ChestState.Closed;
            }

            _model.Chests[chestIndex].State = ChestState.Opening;
            _model.OpeningChestIndex = chestIndex;
            _model.OpeningStartedAt = now;
            return new BeginOpeningResult(true, cancelledChestIndex);
        }

        /// <summary>
        /// Completes the current opening once its duration has passed. This uses an attempt, win or not,
        /// and ends the round on a win or when no attempts are left.
        /// </summary>
        public CompleteOpeningResult CompleteOpening(double now)
        {
            if (!_model.OpeningChestIndex.HasValue)
            {
                return CompleteOpeningResult.NothingOpening;
            }

            if (now < _model.OpeningStartedAt + _config.OpeningDurationSeconds)
            {
                return CompleteOpeningResult.TooEarly;
            }

            ChestModel chest = _model.Chests[_model.OpeningChestIndex.Value];
            chest.State = ChestState.Opened;
            _model.OpeningChestIndex = null;
            _model.AttemptsLeft--;

            if (chest.HasReward)
            {
                _model.Phase = RoundPhase.Won;
                return CompleteOpeningResult.OpenedWin;
            }

            if (_model.AttemptsLeft == 0)
            {
                _model.Phase = RoundPhase.Lost;
            }

            return CompleteOpeningResult.OpenedEmpty;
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
