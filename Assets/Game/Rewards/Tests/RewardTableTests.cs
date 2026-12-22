using System.Linq;
using Game.Core;
using Game.Economy;
using NUnit.Framework;

namespace Game.Rewards.Tests
{
    /// <summary>Covers rolling rewards and rejecting tables that could give a broken one.</summary>
    public sealed class RewardTableTests
    {
        private const string Coins = "coins";
        private const string Gems = "gems";

        private readonly ResourceCatalog _catalog = new ResourceCatalog(new[]
        {
            new ResourceDefinition(Coins, "Coins"),
            new ResourceDefinition(Gems, "Gems")
        });

        /// <summary>Rolls give every resource and every amount in its range, both ends included, and nothing else.</summary>
        [Test]
        public void Roll_CanGiveEveryEntryAndAmountInRange()
        {
            var table = new RewardTable(new[] { new RewardTableEntry(Coins, 1, 3), new RewardTableEntry(Gems, 5, 5) });
            var random = new SeededRandom(1234);

            var rewards = Enumerable.Range(0, 200).Select(_ => ((ResourceReward)table.Roll(random)).Resource).Distinct();

            Assert.That(rewards, Is.EquivalentTo(new[]
            {
                new Resource(Coins, 1), new Resource(Coins, 2), new Resource(Coins, 3), new Resource(Gems, 5)
            }));
        }

        /// <summary>The amounts must be positive and in order, and the resource must exist.</summary>
        [TestCase(Coins, 1, 1, true)]
        [TestCase(Coins, 2, 1, false)]
        [TestCase(Coins, 0, 1, false)]
        [TestCase("wood", 1, 2, false)]
        public void IsValid_ChecksEveryEntry(string resourceId, int minAmount, int maxAmount, bool isValid)
        {
            var table = new RewardTable(new[]
            {
                new RewardTableEntry(Gems, 1, 2), new RewardTableEntry(resourceId, minAmount, maxAmount)
            });

            Assert.That(table.IsValid(_catalog, out string errorMessage), Is.EqualTo(isValid));
            Assert.That(errorMessage, isValid ? Is.Null : Is.Not.Empty);
        }

        /// <summary>A roll always needs something to pick.</summary>
        [Test]
        public void IsValid_EmptyTable_IsRejected()
        {
            Assert.That(new RewardTable(new RewardTableEntry[0]).IsValid(_catalog, out _), Is.False);
        }
    }
}
