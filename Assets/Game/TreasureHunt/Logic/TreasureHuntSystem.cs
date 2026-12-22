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
            _model.ChestStates = new ChestState[_config.ChestCount];
            _model.WinningChestIndex = random.Range(0, _config.ChestCount);
            _model.AttemptsLeft = _config.AttemptCount;
            _model.OpeningChestIndex = null;
            _model.Phase = RoundPhase.Playing;
            return true;
        }

        public bool CanBeginOpening(int chestIndex)
        {
            return _model.Phase == RoundPhase.Playing && _model.ChestStates[chestIndex] == ChestState.Closed;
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
                _model.ChestStates[cancelledChestIndex.Value] = ChestState.Closed;
            }

            _model.ChestStates[chestIndex] = ChestState.Opening;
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

            int chestIndex = _model.OpeningChestIndex.Value;
            _model.OpeningChestIndex = null;
            _model.AttemptsLeft--;

            if (chestIndex == _model.WinningChestIndex)
            {
                _model.ChestStates[chestIndex] = ChestState.OpenedWin;
                _model.Phase = RoundPhase.Won;
                return CompleteOpeningResult.OpenedWin;
            }

            _model.ChestStates[chestIndex] = ChestState.OpenedEmpty;
            if (_model.AttemptsLeft == 0)
            {
                _model.Phase = RoundPhase.Lost;
            }

            return CompleteOpeningResult.OpenedEmpty;
        }
    }
}
