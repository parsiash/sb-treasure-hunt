using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Game.Core;
using Game.Economy;
using Game.Rewards;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Game.TreasureHunt.Tests
{
    /// <summary>Covers the async side of opening chests, with the real view and a clock the tests move themselves.</summary>
    public sealed class TreasureHuntControllerTests
    {
        private const string ViewPrefabPath = "Assets/Game/TreasureHunt/Prefabs/TreasureHuntMinigameView.prefab";
        private const string Coins = "coins";
        private const int RewardAmount = 10;
        private const int Attempts = 3;

        private FakeTime _time;
        private WalletSystem _wallet;
        private TreasureHuntSystem _system;
        private TreasureHuntMinigameView _view;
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
            _view = Object.Instantiate(AssetDatabase.LoadAssetAtPath<TreasureHuntMinigameView>(ViewPrefabPath));
            _controller = new TreasureHuntController(
                _system, config, new RewardSystem(_wallet), _view, _time, new UnityLogger());

            // The only visible button before the first round is Start.
            _view.GetComponentInChildren<Button>().onClick.Invoke();
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            Object.Destroy(_view.gameObject);
        }

        /// <summary>The first chest closes and stays closed after its time has passed. Only the second uses an attempt.</summary>
        [Test]
        public async Task ClickAnotherChest_CancelsTheFirstOpening()
        {
            Click(0);
            await AdvanceTime(1);
            Click(1);

            // 2.5s: the first chest's time has passed, the second's hasn't.
            await AdvanceTime(1.5);
            Assert.That(LabelOf(0), Is.EqualTo("Closed"));
            Assert.That(LabelOf(1), Is.EqualTo("Opening..."));
            Assert.That(_system.Model.AttemptsLeft, Is.EqualTo(Attempts));

            await AdvanceTime(0.5);
            Assert.That(LabelOf(0), Is.EqualTo("Closed"));
            Assert.That(_system.Model.Chests[1].State, Is.EqualTo(ChestState.Opened));
            Assert.That(_system.Model.AttemptsLeft, Is.EqualTo(Attempts - 1));
        }

        /// <summary>An ignored click must not cancel the wait, or the chest would never open.</summary>
        [Test]
        public async Task ClickTheOpeningChest_DoesNotInterruptIt()
        {
            Click(0);
            await AdvanceTime(1);
            Click(0);
            await AdvanceTime(1);

            Assert.That(_system.Model.Chests[0].State, Is.EqualTo(ChestState.Opened));
        }

        /// <summary>The reward is given once, even if the player keeps clicking after the round has ended.</summary>
        [Test]
        public async Task OpenTheRewardChest_GivesTheRewardOnce()
        {
            int rewardChest = FindRewardChest();
            Click(rewardChest);
            await AdvanceTime(2);

            Click(rewardChest);
            Click((rewardChest + 1) % _system.Model.Chests.Count);
            await AdvanceTime(2);

            Assert.That(_wallet.Model.Amounts[Coins], Is.EqualTo(RewardAmount));
        }

        /// <summary>Nothing may happen after the controller is gone, such as when leaving the game mid-opening.</summary>
        [Test]
        public async Task Dispose_WhileOpening_StopsIt()
        {
            Click(0);
            _controller.Dispose();
            await AdvanceTime(2);

            Assert.That(_system.Model.Chests[0].State, Is.EqualTo(ChestState.Opening));
        }

        private void Click(int chestIndex)
        {
            _view.Round.Chests[chestIndex].GetComponentInChildren<Button>().onClick.Invoke();
        }

        private string LabelOf(int chestIndex)
        {
            return _view.Round.Chests[chestIndex].GetComponentInChildren<TMP_Text>().text;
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

        private sealed class FakeTime : ITime
        {
            public DateTime UtcNow { get; set; } = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        }
    }
}
