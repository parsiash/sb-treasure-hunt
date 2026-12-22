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

        /// <summary>The amounts must be positive and in order. A range of a single amount is fine.</summary>
        [TestCase(1, 1, true)]
        [TestCase(2, 1, false)]
        [TestCase(0, 1, false)]
        public void NewEntry_ChecksItsAmountRange(int minAmount, int maxAmount, bool isValid)
        {
            Assert.That(
                () => new RewardTableEntry(Coins, minAmount, maxAmount),
                isValid ? Throws.Nothing : Throws.ArgumentException);
        }

        /// <summary>A roll always needs something to pick.</summary>
        [Test]
        public void NewTable_WithoutEntries_IsRejected()
        {
            Assert.That(() => new RewardTable(new RewardTableEntry[0]), Throws.ArgumentException);
        }

        /// <summary>One unknown resource is enough to reject the table, wherever it is.</summary>
        [TestCase(Coins, true)]
        [TestCase("wood", false)]
        public void EnsureResourcesExist_ChecksEveryEntry(string resourceId, bool isValid)
        {
            var catalog = new ResourceCatalog(new[]
            {
                new ResourceDefinition(Coins, "Coins"), new ResourceDefinition(Gems, "Gems")
            });
            var table = new RewardTable(new[] { new RewardTableEntry(Gems, 1, 2), new RewardTableEntry(resourceId, 1, 2) });

            Assert.That(() => table.EnsureResourcesExist(catalog), isValid ? Throws.Nothing : Throws.ArgumentException);
        }
    }
}
