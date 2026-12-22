using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Game.Core;
using Game.Economy;
using Game.Rewards;
using NUnit.Framework;

namespace Game.TreasureHunt.Tests
{
    /// <summary>Covers the async side of opening chests, with a fake view and a clock the tests move themselves.</summary>
    public sealed class TreasureHuntControllerTests
    {
        private const string Coins = "coins";
        private const int RewardAmount = 10;
        private const int Attempts = 3;

        private FakeTime _time;
        private WalletSystem _wallet;
        private TreasureHuntSystem _system;
        private FakeView _view;
        private TreasureHuntController _controller;

        /// <summary>Starts a round of 5 chests that take 2 seconds to open.</summary>
        [SetUp]
        public void SetUp()
        {
            var rewardTable = new RewardTable(new[] { new RewardTableEntry(Coins, RewardAmount, RewardAmount) });
            var config = new TreasureHuntConfig(5, Attempts, TimeSpan.FromSeconds(2), rewardTable);

            _time = new FakeTime();
            _wallet = new WalletSystem(new ResourceCatalog(new[] { new ResourceDefinition(Coins, "Coins") }));
            _system = new TreasureHuntSystem(config);
            _view = new FakeView();
            _controller = new TreasureHuntController(
                _system, config, new RewardSystem(_wallet), _view, _time, new UnityLogger());

            _view.ClickStart();
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }

        /// <summary>The first chest closes and stays closed after its time has passed. Only the second uses an attempt.</summary>
        [Test]
        public async Task ClickAnotherChest_CancelsTheFirstOpening()
        {
            _view.ClickChest(0);
            await AdvanceTime(1);
            _view.ClickChest(1);

            // 2.5s: the first chest's time has passed, the second's hasn't.
            await AdvanceTime(1.5);
            Assert.That(_view.Chests[0], Is.EqualTo(ChestState.Closed));
            Assert.That(_view.Chests[1], Is.EqualTo(ChestState.Opening));
            Assert.That(_system.Model.AttemptsLeft, Is.EqualTo(Attempts));

            await AdvanceTime(0.5);
            Assert.That(_view.Chests[0], Is.EqualTo(ChestState.Closed));
            Assert.That(_view.Chests[1], Is.EqualTo(ChestState.Opened));
            Assert.That(_system.Model.AttemptsLeft, Is.EqualTo(Attempts - 1));
        }

        /// <summary>An ignored click must not cancel the wait, or the chest would never open.</summary>
        [Test]
        public async Task ClickTheOpeningChest_DoesNotInterruptIt()
        {
            _view.ClickChest(0);
            await AdvanceTime(1);
            _view.ClickChest(0);
            await AdvanceTime(1);

            Assert.That(_view.Chests[0], Is.EqualTo(ChestState.Opened));
        }

        /// <summary>The reward is given once, even if the player keeps clicking after the round has ended.</summary>
        [Test]
        public async Task OpenTheRewardChest_GivesTheRewardOnce()
        {
            int rewardChest = FindRewardChest();
            _view.ClickChest(rewardChest);
            await AdvanceTime(2);

            _view.ClickChest(rewardChest);
            _view.ClickChest((rewardChest + 1) % _system.Model.Chests.Count);
            await AdvanceTime(2);

            Assert.That(_wallet.Model.Amounts[Coins], Is.EqualTo(RewardAmount));
        }

        /// <summary>Nothing may happen after the controller is gone, such as when leaving the game mid-opening.</summary>
        [Test]
        public async Task Dispose_WhileOpening_StopsIt()
        {
            _view.ClickChest(0);
            _controller.Dispose();
            await AdvanceTime(2);

            Assert.That(_view.Chests[0], Is.EqualTo(ChestState.Opening));
        }

        /// <summary>Moves the clock, then gives the controller's wait a frame to see the new time.</summary>
        private async UniTask AdvanceTime(double seconds)
        {
            _time.UtcNow += TimeSpan.FromSeconds(seconds);
            await UniTask.DelayFrame(2);
        }

        private int FindRewardChest()
        {
            int index = 0;
            while (!_system.Model.Chests[index].HasReward)
            {
                index++;
            }

            return index;
        }

        /// <summary>Remembers only what each chest is showing, and lets the tests click.</summary>
        private sealed class FakeView : ITreasureHuntView
        {
            public event Action StartClicked;
            public event Action<int> ChestClicked;

            public ChestState[] Chests { get; private set; }

            public void ClickStart() => StartClicked?.Invoke();
            public void ClickChest(int chestIndex) => ChestClicked?.Invoke(chestIndex);

            public void ShowRound(int chestCount) => Chests = new ChestState[chestCount];
            public void ShowChestClosed(int chestIndex) => Chests[chestIndex] = ChestState.Closed;
            public void ShowChestOpening(int chestIndex) => Chests[chestIndex] = ChestState.Opening;
            public void ShowChestOpened(int chestIndex, bool hasReward) => Chests[chestIndex] = ChestState.Opened;

            public void SetStartVisible(bool isVisible) { }
            public void ShowReady() { }
            public void ShowPlaying() { }
            public void ShowWon() { }
            public void ShowLost() { }
            public void ShowAttempts(int attemptsLeft, int attemptCount) { }
            public void SetChestOpeningProgress(int chestIndex, float progress) { }
        }

        private sealed class FakeTime : ITime
        {
            public DateTime UtcNow { get; set; } = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}
