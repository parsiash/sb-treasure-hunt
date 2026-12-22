using System.Collections.Generic;
using System.Linq;
using Game.TreasureHunt;
using NUnit.Framework;

namespace Game.Tests.TreasureHunt
{
    public sealed class TreasureHuntSystemTests
    {
        private const int ChestCount = 5;
        private const int Seed = 1234;
        private const double Duration = 2.0;

        private TreasureHuntModel _model;
        private TreasureHuntSystem _system;

        [Test]
        public void StartRound_SameSeed_PicksSameRewardChest()
        {
            for (int seed = 0; seed < 20; seed++)
            {
                StartRound(attempts: 3, seed: seed);
                int firstRewardChest = RewardChest();

                StartRound(attempts: 3, seed: seed);

                Assert.That(RewardChest(), Is.EqualTo(firstRewardChest));
            }
        }

        [Test]
        public void StartRound_DifferentSeeds_CanPickEveryChest()
        {
            var rewardChests = Enumerable.Range(0, 200).Select(seed =>
            {
                StartRound(attempts: 3, seed: seed);
                return RewardChest();
            });

            Assert.That(rewardChests.Distinct(), Is.EquivalentTo(Enumerable.Range(0, ChestCount)));
        }

        [Test]
        public void StartRound_WhilePlaying_IsRejectedAndKeepsRound()
        {
            StartRound(attempts: 3);
            Open(EmptyChest(0), 0);

            Assert.That(_system.StartRound(Seed + 1), Is.False);

            Assert.That(_model.Seed, Is.EqualTo(Seed));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(2));
            Assert.That(_model.Chests[EmptyChest(0)].State, Is.EqualTo(ChestState.Opened));
        }

        [Test]
        public void StartRound_AfterRoundEnded_ResetsRound()
        {
            StartRound(attempts: 1);
            Open(EmptyChest(0), 0);

            Assert.That(_system.StartRound(Seed), Is.True);

            Assert.That(_model.Phase, Is.EqualTo(RoundPhase.Playing));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(1));
            Assert.That(_model.Chests.Select(chest => chest.State), Is.All.EqualTo(ChestState.Closed));
        }

        [Test]
        public void CompleteOpening_BeforeDuration_IsRejected_ThenSucceedsExactlyAtDuration()
        {
            StartRound(attempts: 3);
            int chest = EmptyChest(0);
            _system.BeginOpening(chest, 10);

            Assert.That(_system.CompleteOpening(10 + Duration - 0.01), Is.EqualTo(CompleteOpeningResult.TooEarly));
            Assert.That(_model.Chests[chest].State, Is.EqualTo(ChestState.Opening));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(3));

            Assert.That(_system.CompleteOpening(10 + Duration), Is.EqualTo(CompleteOpeningResult.OpenedEmpty));
            Assert.That(_model.Chests[chest].State, Is.EqualTo(ChestState.Opened));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(2));
            Assert.That(_model.Phase, Is.EqualTo(RoundPhase.Playing));
        }

        [Test]
        public void CompleteOpening_CalledAgain_UsesNoFurtherAttempt()
        {
            StartRound(attempts: 3);
            Open(EmptyChest(0), 0);

            Assert.That(_system.CompleteOpening(100), Is.EqualTo(CompleteOpeningResult.NothingOpening));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(2));
        }

        [Test]
        public void BeginOpening_AnotherChest_CancelsCurrentAndRestartsTimer()
        {
            StartRound(attempts: 3);
            int first = EmptyChest(0);
            int second = EmptyChest(1);
            _system.BeginOpening(first, 0);

            // The first chest's time is already up, but it was never completed, so switching still cancels it.
            BeginOpeningResult result = _system.BeginOpening(second, Duration);

            Assert.That(result.Started, Is.True);
            Assert.That(result.CancelledChestIndex, Is.EqualTo(first));
            Assert.That(_model.Chests[first].State, Is.EqualTo(ChestState.Closed));
            Assert.That(_model.Chests[second].State, Is.EqualTo(ChestState.Opening));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(3));
            Assert.That(_system.CompleteOpening(Duration + 0.01), Is.EqualTo(CompleteOpeningResult.TooEarly));
        }

        [Test]
        public void BeginOpening_CancelledChest_CanBeOpenedAgain()
        {
            StartRound(attempts: 3);
            _system.BeginOpening(EmptyChest(0), 0);
            _system.BeginOpening(EmptyChest(1), 1);

            Assert.That(Open(EmptyChest(0), 2), Is.EqualTo(CompleteOpeningResult.OpenedEmpty));
            Assert.That(_model.Chests[EmptyChest(1)].State, Is.EqualTo(ChestState.Closed));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(2));
        }

        [Test]
        public void BeginOpening_OnOpeningOrOpenedChest_DoesNotDisturbCurrentOpening()
        {
            StartRound(attempts: 3);
            int opened = EmptyChest(0);
            int opening = EmptyChest(1);
            Open(opened, 0);
            _system.BeginOpening(opening, 10);

            Assert.That(_system.BeginOpening(opening, 11).Started, Is.False);
            Assert.That(_system.BeginOpening(opened, 11).Started, Is.False);

            Assert.That(_model.Chests[opened].State, Is.EqualTo(ChestState.Opened));
            Assert.That(_system.CompleteOpening(10 + Duration), Is.EqualTo(CompleteOpeningResult.OpenedEmpty));
        }

        [Test]
        public void RewardChest_OnLastAttempt_WinsAndUsesAttempt()
        {
            StartRound(attempts: 1);

            Assert.That(Open(RewardChest(), 0), Is.EqualTo(CompleteOpeningResult.OpenedWin));

            Assert.That(_model.Phase, Is.EqualTo(RoundPhase.Won));
            Assert.That(_model.AttemptsLeft, Is.EqualTo(0));
            Assert.That(_model.Chests[RewardChest()].State, Is.EqualTo(ChestState.Opened));
            Assert.That(_model.Chests.Count(chest => chest.State == ChestState.Closed), Is.EqualTo(ChestCount - 1));
        }

        [Test]
        public void EmptyChest_OnLastAttempt_LosesAndBlocksFurtherOpening()
        {
            StartRound(attempts: 2);
            Open(EmptyChest(0), 0);
            Open(EmptyChest(1), 10);

            Assert.That(_model.Phase, Is.EqualTo(RoundPhase.Lost));
            Assert.That(_system.BeginOpening(RewardChest(), 20).Started, Is.False);
            Assert.That(_model.Chests[RewardChest()].State, Is.EqualTo(ChestState.Closed));
        }

        private void StartRound(int attempts, int seed = Seed)
        {
            _model = new TreasureHuntModel();
            _system = new TreasureHuntSystem(_model, new TreasureHuntConfig(ChestCount, attempts, Duration));
            _system.StartRound(seed);
        }

        private CompleteOpeningResult Open(int chestIndex, double startedAt)
        {
            _system.BeginOpening(chestIndex, startedAt);
            return _system.CompleteOpening(startedAt + Duration);
        }

        private int RewardChest()
        {
            return ChestIndices(hasReward: true).Single();
        }

        /// <summary>Returns the n-th chest without a reward.</summary>
        private int EmptyChest(int n)
        {
            return ChestIndices(hasReward: false).ElementAt(n);
        }

        private IEnumerable<int> ChestIndices(bool hasReward)
        {
            return Enumerable.Range(0, _model.Chests.Count).Where(i => _model.Chests[i].HasReward == hasReward);
        }
    }
}
