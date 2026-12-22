using System;
using Game.Rewards;
using NUnit.Framework;

namespace Game.TreasureHunt.Tests
{
    /// <summary>Covers rejecting values that can't make a playable round.</summary>
    public sealed class TreasureHuntConfigTests
    {
        /// <summary>A round needs a chest and an attempt. Opening instantly, and more attempts than chests, are fine.</summary>
        [TestCase(1, 1, 0, true)]
        [TestCase(1, 2, 0, true)]
        [TestCase(0, 1, 0, false)]
        [TestCase(1, 0, 0, false)]
        [TestCase(1, 1, -1, false)]
        public void NewConfig_ChecksItsValues(int chestCount, int attemptCount, int openingSeconds, bool isValid)
        {
            var rewardTable = new RewardTable(new[] { new RewardTableEntry("coins", 1, 1) });

            Assert.That(
                () => new TreasureHuntConfig(chestCount, attemptCount, TimeSpan.FromSeconds(openingSeconds), rewardTable),
                isValid ? Throws.Nothing : Throws.ArgumentException);
        }
    }
}
