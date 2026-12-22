using Game.Economy;
using NUnit.Framework;

namespace Game.Rewards.Tests
{
    /// <summary>Covers giving each type of reward, and refusing the ones that can't be given.</summary>
    public sealed class RewardSystemTests
    {
        private const string Coins = "coins";

        private WalletSystem _wallet;
        private RewardSystem _rewards;

        [SetUp]
        public void SetUp()
        {
            _wallet = new WalletSystem(new ResourceCatalog(new[] { new ResourceDefinition(Coins, "Coins") }));
            _rewards = new RewardSystem(_wallet);
        }

        /// <summary>A resource reward ends up in the wallet.</summary>
        [Test]
        public void Grant_ResourceReward_AddsItToWallet()
        {
            Assert.That(_rewards.Grant(new ResourceReward(new Resource(Coins, 50))).IsSuccess, Is.True);

            Assert.That(_wallet.Model.Amounts[Coins], Is.EqualTo(50));
        }

        /// <summary>A reward the wallet rejects is reported as failed, not silently lost.</summary>
        [Test]
        public void Grant_UnknownResource_Fails()
        {
            Assert.That(_rewards.Grant(new ResourceReward(new Resource("wood", 50))).IsSuccess, Is.False);
        }

        /// <summary>A new reward type fails clearly until the system supports it.</summary>
        [Test]
        public void Grant_UnsupportedType_Fails()
        {
            Assert.That(_rewards.Grant(new UnsupportedReward()).IsSuccess, Is.False);
        }

        private sealed class UnsupportedReward : IReward
        {
        }
    }
}
