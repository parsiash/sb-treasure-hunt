using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Economy;
using Game.Rewards;
using NUnit.Framework;

namespace Game.TreasureHunt.Tests
{
    /// <summary>Covers the round rules: seeding, opening and cancelling chests, winning and losing.</summary>
    public sealed class TreasureHuntSystemTests
    {
        private const int ChestCount = 5;
        private const int Seed = 1234;

        private static readonly TimeSpan Duration = TimeSpan.FromSeconds(2);
        private static readonly TimeSpan Tick = TimeSpan.FromTicks(1);
        private static readonly DateTime Start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private readonly RewardTable _rewards = new RewardTable(new[]
        {
            new RewardTableEntry("coins", 1, 100),
            new RewardTableEntry("gems", 1, 100)
        });

        private TreasureHuntSystem _system;

        private TreasureHuntModel Model => _system.Model;

        /// <summary>The same seed always hides the same reward in the same chest.</summary>
        [Test]
        public void StartRound_SameSeed_PicksSameRewardAndChest()
        {
            for (int seed = 0; seed < 20; seed++)
            {
                StartRound(attempts: 3, seed: seed);
                int firstRewardChest = RewardChest();
                Resource firstReward = RewardResource();

                StartRound(attempts: 3, seed: seed);

                Assert.That(RewardChest(), Is.EqualTo(firstRewardChest));
                Assert.That(RewardResource(), Is.EqualTo(firstReward));
            }
        }

        /// <summary>Every chest can hold the reward, including the first and last.</summary>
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

        /// <summary>A new round can't replace one that is still being played.</summary>
        [Test]
        public void StartRound_WhilePlaying_IsRejectedAndKeepsRound()
        {
            StartRound(attempts: 3);
            TreasureHuntModel round = Model;

            Assert.That(_system.StartRound(Seed + 1).IsSuccess, Is.False);
            Assert.That(Model, Is.SameAs(round));
        }

        /// <summary>A new round can start once the previous one is lost.</summary>
        [Test]
        public void StartRound_AfterRoundEnded_Succeeds()
        {
            StartRound(attempts: 1);
            Open(EmptyChest(0), Start);

            Assert.That(_system.StartRound(Seed).IsSuccess, Is.True);
        }

        /// <summary>A chest can't open even one tick early, and uses an attempt only once it opens.</summary>
        [Test]
        public void CompleteOpening_BeforeDuration_IsRejected_ThenSucceedsExactlyAtDuration()
        {
            StartRound(attempts: 3);
            int chest = EmptyChest(0);
            _system.BeginOpening(chest, At(10));

            Assert.That(_system.CompleteOpening(chest, At(10) + Duration - Tick).IsSuccess, Is.False);
            Assert.That(Model.Chests[chest].State, Is.EqualTo(ChestState.Opening));
            Assert.That(Model.AttemptsLeft, Is.EqualTo(3));

            Assert.That(_system.CompleteOpening(chest, At(10) + Duration).IsSuccess, Is.True);
            Assert.That(Model.Chests[chest].State, Is.EqualTo(ChestState.Opened));
            Assert.That(Model.OpeningChestIndex, Is.Null);
            Assert.That(Model.AttemptsLeft, Is.EqualTo(2));
            Assert.That(Model.Phase, Is.EqualTo(RoundPhase.Playing));
        }

        /// <summary>Completing the same opening twice uses only one attempt.</summary>
        [Test]
        public void CompleteOpening_CalledAgain_UsesNoFurtherAttempt()
        {
            StartRound(attempts: 3);
            Open(EmptyChest(0), Start);

            Assert.That(_system.CompleteOpening(EmptyChest(0), At(100)).IsSuccess, Is.False);
            Assert.That(Model.AttemptsLeft, Is.EqualTo(2));
        }

        /// <summary>Switching chests closes the first, uses no attempt and gives the second its full opening time.</summary>
        [Test]
        public void BeginOpening_AnotherChest_CancelsCurrentAndRestartsTimer()
        {
            StartRound(attempts: 3);
            int first = EmptyChest(0);
            int second = EmptyChest(1);
            _system.BeginOpening(first, Start);

            // The first chest's time is already up, but it was never completed, so switching still cancels it.
            LogicOperationResult result = _system.BeginOpening(second, Start + Duration);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(Model.Chests[first].State, Is.EqualTo(ChestState.Closed));
            Assert.That(Model.Chests[second].State, Is.EqualTo(ChestState.Opening));
            Assert.That(Model.OpeningChestIndex, Is.EqualTo(second));
            Assert.That(Model.AttemptsLeft, Is.EqualTo(3));
            Assert.That(_system.CompleteOpening(first, Start + Duration + Tick).IsSuccess, Is.False);
            Assert.That(_system.CompleteOpening(second, Start + Duration + Tick).IsSuccess, Is.False);
        }

        /// <summary>Selecting a chest that is opening or already open doesn't cancel or restart the current opening.</summary>
        [Test]
        public void BeginOpening_OnOpeningOrOpenedChest_DoesNotDisturbCurrentOpening()
        {
            StartRound(attempts: 3);
            int opened = EmptyChest(0);
            int opening = EmptyChest(1);
            Open(opened, Start);
            _system.BeginOpening(opening, At(10));

            Assert.That(_system.BeginOpening(opening, At(11)).IsSuccess, Is.False);
            Assert.That(_system.BeginOpening(opened, At(11)).IsSuccess, Is.False);

            Assert.That(_system.CompleteOpening(opening, At(10) + Duration).IsSuccess, Is.True);
        }

        /// <summary>Finding the reward on the last attempt wins, even though no attempts are left.</summary>
        [Test]
        public void RewardChest_OnLastAttempt_WinsAndUsesAttempt()
        {
            StartRound(attempts: 1);

            Assert.That(Open(RewardChest(), Start).IsSuccess, Is.True);

            Assert.That(Model.Phase, Is.EqualTo(RoundPhase.Won));
            Assert.That(Model.AttemptsLeft, Is.EqualTo(0));
        }

        /// <summary>Using the last attempt on an empty chest loses, and no more chests can be opened.</summary>
        [Test]
        public void EmptyChest_OnLastAttempt_LosesAndBlocksFurtherOpening()
        {
            StartRound(attempts: 2);
            Open(EmptyChest(0), Start);
            Open(EmptyChest(1), At(10));

            Assert.That(Model.Phase, Is.EqualTo(RoundPhase.Lost));
            Assert.That(_system.BeginOpening(RewardChest(), At(20)).IsSuccess, Is.False);
        }

        private void StartRound(int attempts, int seed = Seed)
        {
            _system = new TreasureHuntSystem(new TreasureHuntConfig(ChestCount, attempts, Duration, _rewards));
            _system.StartRound(seed);
        }

        private LogicOperationResult Open(int chestIndex, DateTime startedAt)
        {
            _system.BeginOpening(chestIndex, startedAt);
            return _system.CompleteOpening(chestIndex, startedAt + Duration);
        }

        private static DateTime At(int seconds)
        {
            return Start + TimeSpan.FromSeconds(seconds);
        }

        private Resource RewardResource()
        {
            return ((ResourceReward)Model.Reward).Resource;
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
            return Enumerable.Range(0, Model.Chests.Count).Where(i => Model.Chests[i].HasReward == hasReward);
        }
    }
}
